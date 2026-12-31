module FrameGen.Native.Bench.Program

open System
open System.Diagnostics
open System.IO
open FrameGen.Native

let private fail (message: string) =
    Console.Error.WriteLine(message)
    2

[<EntryPoint>]
let main args =
    match args with
    | [| fixture; repo; stem; iterationsText |] ->
        match Int32.TryParse(iterationsText) with
        | false, _ -> fail "iterations must be a positive integer"
        | true, iterations when iterations <= 0 -> fail "iterations must be a positive integer"
        | true, iterations ->
            let json = File.ReadAllText(fixture)
            let watch = Stopwatch.StartNew()
            let mutable selected = None
            let mutable parseError = None

            for _ in 1..iterations do
                match Releases.parseGitHubRelease json repo with
                | Error message -> parseError <- Some message
                | Ok release ->
                    selected <-
                        Platforms.defaultKinds { Os = Linux; Arch = X64 }
                        |> List.tryPick (fun kind ->
                            Platforms.chooseAsset stem { Os = Linux; Arch = X64 } kind release.Assets)

            watch.Stop()

            match parseError, selected with
            | Some message, _ -> fail message
            | None, Some asset ->
                Console.WriteLine(
                    $"selected={asset.Name} iterations={iterations} elapsed_ms={watch.Elapsed.TotalMilliseconds:F3}"
                )

                0
            | None, None -> fail "no native Linux asset selected"
    | _ -> fail "usage: FrameGen.Native.Bench <release.json> <owner/repo> <asset-stem> <iterations>"
