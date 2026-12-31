namespace FrameGen.Native

open System
open System.Globalization
open System.Text.Json

module Releases =
    let private property (name: string) (element: JsonElement) =
        element.GetProperty(name)

    let private optionalString (name: string) (element: JsonElement) =
        let mutable value = Unchecked.defaultof<JsonElement>

        if element.TryGetProperty(name, &value) && value.ValueKind <> JsonValueKind.Null then
            Some(value.GetString())
        else
            None

    let private sha256 (asset: JsonElement) =
        optionalString "digest" asset
        |> Option.bind (fun (digest: string) ->
            if digest.StartsWith("sha256:", StringComparison.Ordinal) && digest.Length = 71 then
                Some(digest.Substring(7))
            else
                None)

    let private validDownloadUrl (repo: string) (tag: string) (name: string) (url: string) =
        let expected = $"https://github.com/{repo}/releases/download/{tag}/{name}"
        String.Equals(url, expected, StringComparison.Ordinal)
        && not (tag.Contains('/') || name.Contains('/'))

    let parseGitHubRelease (json: string) (repo: string) =
        try
            use document = JsonDocument.Parse(json)
            let root = document.RootElement
            let tag = (property "tag_name" root).GetString()

            if String.IsNullOrWhiteSpace(tag) || Versions.parse tag |> Option.isNone then
                Error "release tag is not a supported version"
            else
                let htmlUrl = (property "html_url" root).GetString()
                let expectedReleasePage = $"https://github.com/{repo}/releases/tag/{tag}"

                if not (String.Equals(htmlUrl, expectedReleasePage, StringComparison.Ordinal)) then
                    Error "release page does not belong to the requested repository"
                else
                    let assets =
                        (property "assets" root).EnumerateArray()
                        |> Seq.choose (fun raw ->
                            let name = (property "name" raw).GetString()
                            let url = (property "browser_download_url" raw).GetString()

                            if validDownloadUrl repo tag name url then
                                Some
                                    { Name = name
                                      Size = (property "size" raw).GetInt64()
                                      Url = url
                                      Sha256 = sha256 raw }
                            else
                                None)
                        |> Seq.toList

                    let publishedAt =
                        optionalString "published_at" root
                        |> Option.bind (fun (value: string) ->
                            match DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal) with
                            | true, parsed -> Some parsed
                            | _ -> None)

                    Ok
                        { Tag = tag
                          Version = Versions.parse tag
                          Name = (property "name" root).GetString()
                          PublishedAt = publishedAt
                          HtmlUrl = htmlUrl
                          Notes = optionalString "body" root |> Option.defaultValue ""
                          PreRelease = (property "prerelease" root).GetBoolean()
                          Assets = assets }
        with :? JsonException as error ->
            Error $"unreadable answer from GitHub: {error.Message}"
