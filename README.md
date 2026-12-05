# FFXIV AetherglassUI

AetherglassUI is a shared .NET library for Dalamud plugin settings windows. It supplies the window shell, sidebar, searchable settings rows, expandable category editors and draft controls. Plugins supply their own pages, state and change handlers.

## Build

From the repository root on Windows with the .NET 10 SDK and Dalamud development assemblies installed:

```powershell
dotnet build Library/AetherglassUI.csproj -c Release
```

Set `DALAMUD_HOME` or the MSBuild property `DalamudLibPath` to override the default Dalamud development directory.

## Use in a plugin

Reference `Library/AetherglassUI.csproj` from the plugin project and include the resulting `AetherglassUI.dll` in the plugin release. Rebuild consumers against the updated library source to pick up changes to shared rendering. Release builds can pin the shared checkout to a commit.

Use the `AetherglassUI` namespace. Keep a `WindowShell` and one `SettingsPage` per workspace on the window instance. Give each row a stable ID and bind it to the plugin’s existing settings and handlers. Row search filters applicable controls across collapsed groups and restores the browsing state when cleared.

For labelled navigation with child pages, use the opt-in `NavigationShell`.
`PageControls` supplies headings, wrapping context fields, scope information,
sections, status badges, segmented choices and shared change bars.
`SplitWorkspace`, `Editors.ResponsiveTable` and `SlotGrid` support constrained
editor/preview layouts. Existing `WindowShell` consumers retain their icon rail.
See [navigation and layout](Navigation-and-layout.md) for ownership and API usage.

`ChoiceControls` provides stable-ID selections, a responsive selection plus
checkbox, wrapping checkbox groups, and paired color pickers. `PresetFooter`
combines preset selection and staged Apply/Discard actions in `WindowShell.Dock`;
reserve `PresetFooter.Height(logicalWidth)` to support narrow windows. `PageIcons`
supplies distinct body, detail, physics, refit and integration icons. These controls
use the existing Aetherglass styling and leave state ownership with the consumer.

## Library workspaces

`WorkspacePanels` supplies an opt-in two-mode selector, outlined sections, primary actions and content regions with fixed action footers. Plugins retain ownership of navigation state, filters, data and application policy. These controls do not change existing consumers' defaults.

The WardrobePreview host includes the actual Aetherloom appearance library, appearance overrides, quick gear picker and expanded gear browser. Its static fixture character art is distinct from the native in-game renderer; use it to review layout, spacing and interactions.
