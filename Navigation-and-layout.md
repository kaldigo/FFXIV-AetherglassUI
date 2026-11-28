# Navigation and page composition

These components are optional additions to the existing shell and settings
controls. Keep instances alive across frames. All sizes are logical units,
scaled using the current text height.

## Two-level navigation

```csharp
readonly NavigationShell shell = new();
readonly SettingsPage healing = new();

// Construct this registry once; IDs must be globally unique and stable.
NavigationPage[] pages = [
    new("play", "Play", DrawPlay) { Icon = "P" },
    new("combat", "Combat", () => {}) { Icon = "C" },
    new("healing", "Healing & allies", DrawHealing) { ParentId = "combat" },
];

void DrawHealing()
{
    var state = shell.State.Page("healing");
    if (state.RevealSetting is { } row) {
        healing.RevealSetting(row);
        state.RevealSetting = null;
    }
    healing.Draw("healing", BuildHealingGroups());
}

void DrawWindow()
{
    shell.Close = () => IsOpen = false;
    shell.Dock = DrawAutomationControl;
    shell.Draw("Accord", "White Mage / Wrath", pages, DrawMark, settingLinks);
}
```

Roots may contain one level of children. Selecting a root with children opens
the last visited child, or the first child initially. `ShowInNavigation = false`
allows a detail page to use the same registry without appearing in the sidebar.
`Group` introduces a labelled separator before a root. Supply `DrawIcon` for
custom icons or `Icon` for a textual glyph.

At widths below `SidebarWidth + ContentMinimum`, the labelled sidebar becomes
an icon rail. A labelled combo above the content exposes the active workspace's
children. The sidebar and body scroll independently. Buttons and combos use
native ImGui keyboard navigation. Keep a visible heading in each page.

`shell.Navigate(id, pages, settingId)` navigates without touching configuration.
`shell.State.Back(pages)` restores the previous route and global search state.
Each route has `PageState` for consumer-owned query, selection and reveal state;
the shell preserves its outer scroll. Editors with their own scroll regions
retain their own instances and scroll state, such as `SettingsPage`.

## Search and reveal

Register `SettingLink` records with stable row ID, page ID, label, legacy search
keywords and context. `Visible` excludes inapplicable results. Do not hide a
disabled-but-meaningful setting merely because it cannot currently be edited.
Search matches every word across the registered metadata. It does not inspect
draw callbacks or execute them to find controls. Opening a result sets the
destination's `RevealSetting`; its consumer must reveal the corresponding row.
Back restores the query and result scroll. Clearing search restores the page.
Page-local filtering remains available through `SettingsPage.Query`.

## Composition

`PageControls.Heading` supplies title, description and breadcrumb text.
`Toolbar` accepts fields with preferred widths and draw callbacks, wrapping
whole fields at the owning content edge. Use a `ContextToolbar` callback for
controls that should stay above the page scroll. Consumers identify what each
selector inspects or edits; changing inspected job must not implicitly change
editing scope.

`HeaderToolbar` puts a short selector group in the wide window's header.
`CompactContextToolbar` can expose a short context picker below compact
navigation; at short heights context remains reachable in the rail's `...`
menu through `ContextToolbar`. Keep header selectors short enough for the
available header region. The existing shell also accepts `HeaderContent`.
The new navigation retains Aetherglass's existing gradient, typography and
control colours; the image concepts guide layout rather than replacing the theme.

`Scope` displays the editing owner and effective source, with optional choose,
edit-source and reset callbacks. The plugin supplies source labels, effective
values and legal actions. `Section` groups custom controls with a heading,
description and status badge. `Link` opens another page; `Segmented` returns a
short selected choice. `Controls.StateSwitch` adds visible ON/OFF text, and
`FieldLayout.StateSwitch` reserves its row width.

`SplitWorkspace` lays out constrained primary and secondary panes, with a drag
divider and separate scroll regions. Below the combined minimum widths it
stacks content or uses selectable panes (`CompactLayout = Tabs`). In stacked
mode the owning page handles scrolling. Choose `Height` explicitly for desktop
panes; it must not include the shell's reserved controls.

`Editors.ResponsiveTable` keeps stable record IDs in desktop columns and compact
labelled records. `SlotGrid` accepts stable slot IDs, text, optional pictures,
source text and override indicators. It returns selection and wraps at its
minimum cell width. Resolve layouts, capacities and action IDs in the plugin.

## Shared pending work

Set `shell.Changes` to a `ChangeSummary` containing the actual draft owner,
summary, dirty/stale/error state and save/discard/review callbacks. The change
bar remains reachable while navigating or searching and reserves wrapping
height above the operational dock. Save is disabled when clean, stale or
invalid. Discard and Review remain separate actions. Supply `SaveLabel` that
names the real transaction; a shared rules/layout save must not look page-local.

The library never computes change counts, creates transactions, serializes
settings, merges revisions or applies game state. Existing `ScopeDraft<T>`
remains available for consumers whose persistence model matches it. A plugin
with an existing draft/controller should bind that directly.

`WindowShell.DockHeight` defaults to its previous 42 units. Its dock now has a
bounded child surface so overflowing content cannot draw over the body. New
shells can measure a custom action area before rendering. Preserve enough
content space at the plugin's supported minimum window height.

`NavigationShell` uses a separate 43-unit operational row and centers the
measured control group vertically. Its divider and lower edge therefore have
the same inset around the 23-unit switch. It disables the legacy shell's
additional vertical dock inset, keeping pending-change spacing independent of
the operational row. Existing `WindowShell` users retain five-unit vertical
padding unless they set `DockVerticalPadding` themselves.

## Validation

Run the standalone checks with .NET 10 and Dalamud development references:

```powershell
dotnet run --project Tests/AetherglassUI.Tests.csproj -c Release
```

The checks cover navigation hierarchy, remembered child pages, page context,
search and Back, setting reveals, pane minimum widths and revision-bound drafts.
The Build shared UI workflow repeats the build and checks on Windows.

Accord's native preview links the shared shell and production studio draw code
with offline service fixtures and the 30 shipped default mapping entries.
Use `preview/render.ps1` in the Accord repository for visual review. Those
renders check layout and density; live game callback and upgrade acceptance
remain consumer integration checks.
