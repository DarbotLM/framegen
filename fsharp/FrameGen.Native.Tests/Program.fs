module FrameGen.Native.Tests.Program

open System
open System.IO
open FrameGen.Native

let private check condition message =
    if not condition then
        raise (InvalidOperationException(message))

[<EntryPoint>]
let main args =
    try
        let fixture =
            match args with
            | [| path |] -> File.ReadAllText(path)
            | _ -> raise (ArgumentException("usage: FrameGen.Native.Tests <release.json>"))

        let parsed = Versions.parse "framegen-v0.41.1-rc.2+bench"
        check (parsed |> Option.map string = Some "0.41.1-rc.2+bench") "version tags did not parse"
        check (Versions.parse "0.41" |> Option.map string = Some "0.41.0") "two-part versions did not parse"

        match Releases.parseGitHubRelease fixture "DarbotLM/framegen" with
        | Error message -> raise (InvalidOperationException(message))
        | Ok release ->
            check (release.Assets.Length > 1) "release had too few assets"

            let select platform =
                Platforms.defaultKinds platform
                |> List.tryPick (fun kind -> Platforms.chooseAsset "framegen" platform kind release.Assets)
                |> Option.bind (fun asset -> Platforms.parseAssetName "framegen" asset.Name)

            check
                (select { Os = Linux; Arch = X64 } |> Option.map (fun asset -> asset.Kind) = Some AppImage)
                "Linux x64 did not prefer the AppImage"
            check
                (select { Os = MacOs; Arch = Arm64 } |> Option.map (fun asset -> asset.Kind) = Some Dmg)
                "macOS ARM64 did not select a disk image"
            check
                (select { Os = Windows; Arch = X64 } |> Option.map (fun asset -> asset.Kind) = Some Msi)
                "Windows x64 did not prefer the installer"

        Console.WriteLine("FrameGen.Native parity tests passed")
        0
    with error ->
        Console.Error.WriteLine(error.Message)
        1
