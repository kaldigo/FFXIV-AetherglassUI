# Wardrobe preview

This Windows preview renders Aetherloom’s WardrobeLayout with AetherglassUI controls. Clone FFXIVAetherloom alongside this repository under the folder name Aetherloom, and configure DALAMUD_HOME or use the default XIVLauncher development installation. To capture a scene from the repository root, run

    dotnet run --project WardrobePreview -c Release -- dye dye.png

Scenes are gear, accessories, appearance, items, dye, hair, paint, and assignments. Omit the output path to explore the window. The layout, popups and shell are real ImGui controls. The desktop fixture supplies sample inventory and static character and item art from the approved mockups. The game supplies character rendering, game icons, item availability and catalog data.

The renders folder contains captures at 1250 × 760. Original design references live under docs/wardrobe in Aetherloom.
Set WARDROBE_PREVIEW_WIDTH to change the capture width. The gear-wide capture uses 1500 pixels for comparison with the default 1250 pixels.

The dye and dye-neutral scenes use a snapshot of the game stain sheet. The second opens an undyed channel with no favourites. The colors scene uses a sample character hair palette. The live plugin reads these colours from the installed game.

The folder-menu scene right-clicks a folder. The folder-drag scene drags its child onto Wardrobe root and verifies that it became a top-level folder.

## Next-feature scenes

Additional scenes: `appearance-mode`, `outfit-details`, `gear-browser`, `browser-cancel` and `browser-switch`. The cancellation and design-switch scenes assert that candidate browsing does not commit equipment. `global-mode` checks the persistent global switch; `scroll-gear` uses the actual visible tile geometry and verifies selection beyond the first 24 items in the unchanged quick picker.

Examples:

    dotnet run --project WardrobePreview -c Release -- appearance-mode renders/appearance-mode.png
    dotnet run --project WardrobePreview -c Release -- gear-browser renders/gear-browser.png

Set WARDROBE_PREVIEW_WIDTH=1000 or 1500 to review constrained and wide layouts. The centre tab contents scroll independently while its title, tabs, actions, library controls and preview remain anchored. These are actual ImGui controls with sample data and static art, not in-game renderer captures.


### Appearance workspace comparison

Use `appearance-mode`, `appearance-colour`, `outfit-details`, and `gear-browser` to capture the new workspace controls. Set `WARDROBE_PREVIEW_WIDTH=1568` and `WARDROBE_PREVIEW_HEIGHT=1000` for the approved concept canvas (outfit concept: 1586 × 992). Use 1000 × 760 for the constrained layout. The optional output argument must be quoted when its path contains spaces.

`appearance-colour` clicks the real fingernail swatch and asserts that its popup opens before capture. Other focused regression scenes include `scroll-gear`, `global-mode`, `browser-cancel` and `browser-switch`. `items` retains the original quick picker. Character artwork is an imagegen illustration with alpha, not a live actor; all controls are rendered from the Aetherloom layout source. See the consumer's `docs/wardrobe/next-features/implemented/README.md` for the reviewed comparisons and artwork prompt.


### Complete small-control review

`gallery-scenes.json` covers 38 current and existing pages/pickers/menus. Capture a build with `CaptureGallery.ps1 -PreviewExe <absolute-exe-path> -OutputDirectory <absolute-output-path>`. Keep previous and current builds in separate directories, capture to sibling `before` / `after` directories, then run `python WardrobePreview/BuildGallery.py <review-directory>` to create the searchable HTML and Markdown indexes. Each pair uses the same illustrative fixture data at 1568 × 1000. The baseline for this pass is Aetherloom e569fdc / Aetherglass d444043; only gallery stimulus/data hooks were added to its isolated archive.

Separate geometry-based checks use `global-mode`, `scroll-gear`, `browser-cancel` and `browser-switch`. `gear-browser` now asserts that its actual native window bounds fit the viewport, including at 1000 × 760. Narrow level filters wrap their ranges instead of losing an input. Narrow settings fields retain space for their controls. These checks do not establish native refit rendering.
