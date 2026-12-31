# FrameGen Launcher app icon

The app icon is the **FrameGen "A" mark in blue** (getframegen.com's favicon), exactly as supplied in
[`docs/brand/framegen-mark.svg`](../../docs/brand/framegen-mark.svg). Every file in this
directory is rendered from it by `packaging/icons.sh`.

**These files are an FrameGen trademark. They are not open source and not covered by FrameGen
Launcher's MIT or Apache-2.0 license.** Their terms are in
[`docs/brand/LICENSE-brand.txt`](../../docs/brand/LICENSE-brand.txt): use them only as part of
FrameGen Launcher, never redraw, recolor or crop them, and remove them from forks and modified
versions.

## Files

- `framegen-launcher.svg`: a copy of `docs/brand/framegen-mark.svg`; also the hicolor scalable icon.
- `framegen-launcher-1024.png`: 1024 px render, with extra transparent margin for Apple's icon grid.
- `framegen-launcher.icns`: macOS bundle icon (`CFBundleIconFile`), with legacy RGB and masks
  for 16 and 32 px non-Retina slots. The artwork and the other slots' PNGs are unchanged.
- `framegen-launcher.ico`: Windows icon, 16–256 px, embedded in the `.exe` by
  `apps/framegen-launcher/build.rs` and used by the MSI.
- `hicolor/<size>/apps/ai.storyteller.framegen-launcher.png` (16–512) and
  `hicolor/scalable/apps/ai.storyteller.framegen-launcher.svg`: Linux icon theme.
- The tray / menu-bar icon is the same mark, rendered into `docs/brand/framegen-mark-black-44.png`
  (macOS template, 22 pt @2x) and `docs/brand/framegen-mark-64.png` (blue; Windows, Linux, FreeBSD).

## Regenerate

Run `packaging/icons.sh` on any OS. It needs `resvg`; the `.ico` and `.icns` are packed by
`cargo xtask ico` and `cargo xtask icns`. Never edit these files by hand: change the source only if the FrameGen Team
supplies a new mark in `docs/brand/`.
