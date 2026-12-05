# Game job icons used by the preview fixture

BRD, PLD and RDM are the unmodified unframed high-resolution game glyph textures `ui/icon/062000/062023_hr1.tex`, `062019_hr1.tex` and `062035_hr1.tex`, decoded to PNG for the desktop fixture. They are not custom-drawn approximations.

The plugin does not load these fixture assets: it resolves ClassJob rows and requests the matching `62000 + RowId` icon through Dalamud's game texture provider. The fixture includes only the jobs used by its sample designs.
