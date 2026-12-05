# Game job icons used by the preview fixture

BRD, PLD and RDM are the unmodified high-resolution game textures `ui/icon/062000/062123_hr1.tex`, `062119_hr1.tex` and `062135_hr1.tex`, decoded to PNG for the desktop fixture. They are not custom-drawn approximations.

The plugin does not load these fixture assets: it resolves ClassJob rows and requests the matching `62100 + RowId` icon through Dalamud's game texture provider. The fixture includes only the jobs used by its sample designs.
