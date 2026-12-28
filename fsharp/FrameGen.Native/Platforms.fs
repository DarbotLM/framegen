namespace FrameGen.Native

open System
open System.Runtime.InteropServices

module Platforms =
    let private suffix kind =
        match kind with
        | Msi -> ".msi"
        | PortableZip -> "-portable.zip"
        | Dmg -> ".dmg"
        | AppImage -> ".AppImage"
        | Deb -> ".deb"
        | Rpm -> ".rpm"
        | ArchPkg -> ".pkg.tar.zst"
        | FreeBsdPkg -> ".pkg"
        | Flatpak -> ".flatpak"
        | TarGz -> ".tar.gz"

    let packageKinds =
        [ Msi; PortableZip; Dmg; AppImage; Deb; Rpm; ArchPkg; FreeBsdPkg; Flatpak; TarGz ]

    let current () =
        let os =
            if OperatingSystem.IsWindows() then Some Windows
            elif OperatingSystem.IsMacOS() then Some MacOs
            elif OperatingSystem.IsLinux() then Some Linux
            elif OperatingSystem.IsFreeBSD() then Some FreeBsd
            else None

        let arch =
            match RuntimeInformation.ProcessArchitecture with
            | Architecture.X64 -> Some X64
            | Architecture.X86 -> Some X86
            | Architecture.Arm64 -> Some Arm64
            | value when value.ToString() = "RiscV64" -> Some Riscv64
            | _ -> None

        match os, arch with
        | Some os, Some arch -> Some { Os = os; Arch = arch }
        | _ -> None

    let tokens platform =
        match platform.Os, platform.Arch with
        | Windows, X64 -> [ "windows-x64"; "windows-x86" ]
        | Windows, X86 -> [ "windows-x86" ]
        | Windows, Arm64 -> [ "windows-arm64"; "windows-x64"; "windows-x86" ]
        | MacOs, X64 -> [ "macos-x86_64"; "macos-universal" ]
        | MacOs, Arm64 -> [ "macos-aarch64"; "macos-arm64"; "macos-universal"; "macos-x86_64" ]
        | Linux, X64 -> [ "linux-x86_64" ]
        | Linux, Arm64 -> [ "linux-aarch64" ]
        | Linux, Riscv64 -> [ "linux-riscv64" ]
        | FreeBsd, X64 -> [ "freebsd-x86_64" ]
        | FreeBsd, Arm64 -> [ "freebsd-aarch64" ]
        | _ -> []

    let defaultKinds platform =
        match platform.Os with
        | Windows -> [ Msi; PortableZip ]
        | MacOs -> [ Dmg ]
        | Linux -> [ AppImage; TarGz ]
        | FreeBsd -> [ FreeBsdPkg; TarGz ]

    let parseAssetName stem (name: string) =
        packageKinds
        |> List.tryPick (fun kind ->
            let extension = suffix kind

            if not (name.EndsWith(extension, StringComparison.Ordinal)) then
                None
            else
                let baseName = name.Substring(0, name.Length - extension.Length)
                let separator, studioName =
                    if baseName.StartsWith(stem + "-", StringComparison.OrdinalIgnoreCase) then
                        stem.Length + 1, false
                    elif baseName.StartsWith(stem + "_", StringComparison.OrdinalIgnoreCase) then
                        stem.Length + 1, true
                    else
                        -1, false

                if separator < 0 then
                    None
                else
                    let remainder = baseName.Substring(separator)

                    let underscore = remainder.IndexOf('_')

                    if studioName && underscore > 0 && Versions.parse (remainder.Substring(0, underscore)) |> Option.isSome then
                        let version = remainder.Substring(0, underscore)
                        let suffix = remainder.Substring(underscore + 1)
                        let token =
                            match kind, suffix with
                            | Dmg, "universal" -> "macos-universal"
                            | Dmg, "x64" -> "macos-x86_64"
                            | Dmg, "aarch64" -> "macos-aarch64"
                            | Msi, "x64_en-US" -> "windows-x64"
                            | Msi, "x86_en-US" -> "windows-x86"
                            | Msi, "arm64_en-US" -> "windows-arm64"
                            | _ -> suffix

                        Some
                            { Stem = stem
                              Version = version
                              Token = token
                              Kind = kind }
                    else
                        let beforeArch = remainder.LastIndexOf('-')

                        if beforeArch <= 0 then
                            None
                        else
                            let beforeOs = remainder.LastIndexOf('-', beforeArch - 1)

                            if beforeOs <= 0 then
                                None
                            else
                                let version = remainder.Substring(0, beforeOs)

                                Versions.parse version
                                |> Option.map (fun _ ->
                                    { Stem = stem
                                      Version = version
                                      Token = remainder.Substring(beforeOs + 1)
                                      Kind = kind }))

    let chooseAsset stem platform kind (assets: Asset list) =
        tokens platform
        |> List.tryPick (fun token ->
            assets
            |> List.tryFind (fun asset ->
                parseAssetName stem asset.Name
                |> Option.exists (fun parsed -> parsed.Token = token && parsed.Kind = kind)))
