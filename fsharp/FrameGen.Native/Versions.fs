namespace FrameGen.Native

open System
open System.Text.RegularExpressions

module Versions =
    let private versionPattern =
        Regex(
            @"^(?<major>0|[1-9]\d*)\.(?<minor>0|[1-9]\d*)(?:\.(?<patch>0|[1-9]\d*))?(?:-(?<pre>[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?(?:\+(?<build>[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*))?$",
            RegexOptions.CultureInvariant
        )

    let parse (text: string) =
        let mutable normalized = text.Trim()

        if normalized.StartsWith("framegen-v", StringComparison.Ordinal) then
            normalized <- normalized.Substring("framegen-v".Length)
        elif normalized.StartsWith("v", StringComparison.OrdinalIgnoreCase) then
            normalized <- normalized.Substring(1)

        if normalized.Length = 0 || normalized.Length > 64 then
            None
        else
            let withoutPackageRevision =
                match normalized.IndexOf('~') with
                | index when index >= 0 ->
                    let revision = normalized.IndexOf('-', index)
                    (if revision < 0 then normalized else normalized.Substring(0, revision)).Replace('~', '-')
                | _ -> normalized

            let matched = versionPattern.Match(withoutPackageRevision)

            if not matched.Success then
                None
            else
                let group (name: string) = matched.Groups[name].Value
                let major = Int32.TryParse(group "major")
                let minor = Int32.TryParse(group "minor")
                let patch = if group "patch" = "" then (true, 0) else Int32.TryParse(group "patch")

                match major, minor, patch with
                | (true, major), (true, minor), (true, patch) ->
                    Some
                        { Major = major
                          Minor = minor
                          Patch = patch
                          PreRelease = group "pre"
                          Build = group "build" }
                | _ -> None

    let isStable (version: SemanticVersion) = version.PreRelease = ""

    let isNewer (latest: SemanticVersion) (installed: SemanticVersion) =
        let a = latest.Major, latest.Minor, latest.Patch
        let b = installed.Major, installed.Minor, installed.Patch

        if a <> b then
            a > b
        elif latest.PreRelease = installed.PreRelease then
            false
        elif installed.PreRelease = "" then
            false
        elif latest.PreRelease = "" then
            true
        else
            let parts text = (text: string).Split('.')
            let left = parts latest.PreRelease
            let right = parts installed.PreRelease

            seq {
                for i in 0 .. max left.Length right.Length - 1 ->
                    (Array.tryItem i left, Array.tryItem i right)
            }
            |> Seq.tryFind (fun (leftPart, rightPart) -> leftPart <> rightPart)
            |> function
                | None -> left.Length > right.Length
                | Some (None, _) -> false
                | Some (_, None) -> true
                | Some (Some leftPart, Some rightPart) ->
                    match Int32.TryParse(leftPart), Int32.TryParse(rightPart) with
                    | (true, leftNumber), (true, rightNumber) -> leftNumber > rightNumber
                    | (true, _), _ -> false
                    | _, (true, _) -> true
                    | _ -> String.CompareOrdinal(leftPart, rightPart) > 0
