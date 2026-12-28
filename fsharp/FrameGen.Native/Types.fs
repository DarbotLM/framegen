namespace FrameGen.Native

type Os =
    | Windows
    | MacOs
    | Linux
    | FreeBsd

type Arch =
    | X64
    | X86
    | Arm64
    | Riscv64

type PackageKind =
    | Msi
    | PortableZip
    | Dmg
    | AppImage
    | Deb
    | Rpm
    | ArchPkg
    | FreeBsdPkg
    | Flatpak
    | TarGz

[<StructuralEquality; NoComparison>]
type Platform =
    { Os: Os
      Arch: Arch }

[<StructuralEquality; StructuralComparison>]
type SemanticVersion =
    { Major: int
      Minor: int
      Patch: int
      PreRelease: string
      Build: string }

    override this.ToString() =
        let prerelease = if this.PreRelease = "" then "" else $"-{this.PreRelease}"
        let build = if this.Build = "" then "" else $"+{this.Build}"
        $"{this.Major}.{this.Minor}.{this.Patch}{prerelease}{build}"

type AssetName =
    { Stem: string
      Version: string
      Token: string
      Kind: PackageKind }

type Asset =
    { Name: string
      Size: int64
      Url: string
      Sha256: string option }

type Release =
    { Tag: string
      Version: SemanticVersion option
      Name: string
      PublishedAt: System.DateTimeOffset option
      HtmlUrl: string
      Notes: string
      PreRelease: bool
      Assets: Asset list }
