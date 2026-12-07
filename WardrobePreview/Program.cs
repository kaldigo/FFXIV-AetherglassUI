using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using AetherglassUI;
using AetherglassUI.Preview;
using Aetherloom;
using Dalamud.Bindings.ImGui;

internal static class Program
{
    [STAThread] static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        using var form=new RenderForm(args.FirstOrDefault(),args.ElementAtOrDefault(1));
        Application.Run(form);
    }
}
internal sealed class RenderForm(string? scene,string? output):Form
{
    private GlSurface? surface;
    private WardrobeLayout? layout;
    private int frame;
    private WardrobeFixture? fixture;
    private readonly System.Windows.Forms.Timer timer=new(){Interval=25};
    protected override unsafe void OnLoad(EventArgs e)
    {
        base.OnLoad(e); Text="AetherglassUI · Aetherloom";ClientSize=new(int.TryParse(Environment.GetEnvironmentVariable("WARDROBE_PREVIEW_WIDTH"),out var width)?width:1250,int.TryParse(Environment.GetEnvironmentVariable("WARDROBE_PREVIEW_HEIGHT"),out var height)?height:760);
        SetStyle(ControlStyles.UserPaint|ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint,true);
        ImGui.CreateContext();var io=ImGui.GetIO();io.IniFilename=null;
        io.Fonts.AddFontFromFileTTF(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts),"segoeui.ttf"),int.TryParse(Environment.GetEnvironmentVariable("WARDROBE_PREVIEW_FONT_SIZE"),out var fontSize)?fontSize:16);
        surface=new GlSurface(Handle);
        fixture=new WardrobeFixture(LoadReference);
        if(scene=="scroll-library")fixture.FillLibrary();
        if(scene=="assignment-indicators")fixture.ShowAssignmentIndicators();
        if(scene=="job-pips")fixture.ShowJobPips();
        fixture.AppearanceMode=scene is "appearance-mode" or "appearance-colour" or "appearance-character" or "appearance-features" or "appearance-feature-select" or "appearance-dot-select" or "appearance-shape" or "appearance-assignments" or "view-body-hair";
        if(scene?.StartsWith("overlays-")==true){fixture.AppearanceMode=scene!="overlays-inherited";fixture.OverlayScene=scene;}
        fixture.CanCopyPlate=scene?.StartsWith("copy-plate-")==true;
        if(scene=="preset-favourite")fixture.AppearanceMode=true;
        fixture.LongGearCatalog=scene=="scroll-gear";
        fixture.ExpandedGearCatalog=scene is "gear-browser" or "browser-crest" or "browser-crest-unsupported";
        fixture.CrestSupported=scene!="browser-crest-unsupported";
        if(scene=="view-weapons")fixture.AddPairedWeapons();
        if(scene=="dye-neutral"){fixture.SetDye("Body",0,0);fixture.FavoriteDyes.Clear();}
        layout=new(fixture);fixture.Layout=layout;layout.ConfigureScene(scene);
        layout.RevealCharacterFeatures=scene is "appearance-features" or "appearance-feature-select";
        timer.Tick+=(_,_)=>Invalidate();timer.Start();
    }
    private ImTextureID LoadReference(string name)
    {
        using var stream=typeof(RenderForm).Assembly.GetManifestResourceStream(name+".png")!;
        using var bmp=new Bitmap(stream);var rect=new Rectangle(0,0,bmp.Width,bmp.Height);
        var bits=bmp.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
        try{var pixels=new byte[bmp.Width*bmp.Height*4];Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);return surface!.Upload(bmp.Width,bmp.Height,pixels,true);}
        finally{bmp.UnlockBits(bits);}
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        if(surface==null||layout==null)return;
        var io=ImGui.GetIO();io.DisplaySize=new(ClientSize.Width,ClientSize.Height);io.DeltaTime=.025f;
        if(scene=="browser-crest" && frame is 4 or 5 && layout.CrestTogglePoint is {} crestPoint)
        {io.AddMousePosEvent(crestPoint.X,crestPoint.Y);io.AddMouseButtonEvent(0,frame==4);}
        if(scene is "appearance-dot-select" or "appearance-feature-select" && frame is 4 or 5)
        {
            var point=scene=="appearance-dot-select"?layout.CharacterDotEnds["Eyebrows"]:layout.CharacterFeaturePoints["FacialFeature3"];
            io.AddMousePosEvent(point.X,point.Y);io.AddMouseButtonEvent(0,frame==4);
        }
        if((scene is "separate-trees" or "separate-trees-return") && frame is 3 or 4){
            var point=layout.LibraryModeAppearancePoint;io.AddMousePosEvent(point.X,point.Y);io.AddMouseButtonEvent(0,frame==3);
        }
        if(scene=="separate-trees-return" && frame is 9 or 10){var point=layout.LibraryModeWardrobePoint;io.AddMousePosEvent(point.X,point.Y);io.AddMouseButtonEvent(0,frame==9);}
        if((scene?.StartsWith("copy-plate-")==true || scene=="preset-favourite") && frame is 3 or 4){
            var action=scene=="preset-favourite"?layout.FavouriteActionPoint:layout.PlateActionPoint;
            io.AddMousePosEvent(action.X,action.Y);io.AddMouseButtonEvent(0,frame==3);
        }
        if(scene=="scroll-gear" && frame is >=3 and <=15)
        {
            io.AddMousePosEvent(layout!.GearListPoint.X,layout.GearListPoint.Y);
            if(frame<=11)io.AddMouseWheelEvent(0,-8);
            if(frame is 14 or 15)io.AddMouseButtonEvent(0,frame==14);
        }
        if(scene=="scroll-library" && frame is >=2 and <=8)
        {
            io.AddMousePosEvent(118,405);
            if(frame>=3)io.AddMouseWheelEvent(0,-3);
        }
        if(scene=="scroll-library" && frame is >=11 and <=13)
        {
            io.AddMousePosEvent(235,100);
            if(frame>=12)io.AddMouseButtonEvent(0,frame==12);
        }
        if(scene=="global-mode" && frame is >=3 and <=5)
        {
            io.AddMousePosEvent(layout!.ModeSwitchCenter.X,layout.ModeSwitchCenter.Y);
            if(frame is 4 or 5)io.AddMouseButtonEvent(0,frame==4);
        }
        if(scene=="global-mode"&&frame==7)fixture!.Select(fixture.Designs.First(d=>d.Name=="Moonlit Waltz").Id);
        if(scene is "rule-conflict" or "rule-cancel" or "rule-move")
        {
            if(frame is >=3 and <=5){io.AddMousePosEvent(330,348);if(frame>=4)io.AddMouseButtonEvent(0,frame==4);}
            if(scene!="rule-conflict" && frame is >=7 and <=9){io.AddMousePosEvent(scene=="rule-move"?302:360,467);if(frame>=8)io.AddMouseButtonEvent(0,frame==8);}
        }
        if(scene=="rule-tab" && frame==4)layout.Show("Gear");
        if(scene=="browser-cancel" && frame is 3 or 4)io.AddKeyEvent(ImGuiKey.Escape,frame==3);
        if(scene=="browser-switch" && frame==4)fixture!.Select(fixture.Designs.First(d=>d.Id!=fixture.Selected).Id);
        if(scene=="rule-add" && frame is >=3 and <=5)
        {
            io.AddMousePosEvent(315,315);
            if(frame>=4)io.AddMouseButtonEvent(0,frame==4);
        }
        if(scene=="rule-switch" && frame==4)
            fixture!.Select(fixture.Designs.First(d=>d.Id!=fixture.Selected).Id);
        if(scene=="job-select" && frame==4)foreach(char c in "brd")io.AddInputCharacter(c);
        if((scene is "gender-select" or "job-select") && frame is 5 or 6 or 7)
        {
            io.AddMousePosEvent(scene=="gender-select"?380:706,scene=="gender-select"?292:320);
            if(frame>=6)io.AddMouseButtonEvent(0,frame==6);
        }
        if(scene=="weapon-filter" && frame is 3 or 4 or 5)
        {
            io.AddMousePosEvent(510,272);
            if(frame>=4)io.AddMouseButtonEvent(0,frame==4);
        }
        if((scene is "filter-clear" or "tag-select") && frame is 3 or 4 or 5)
        {
            io.AddMousePosEvent(scene=="filter-clear"?277:480,scene=="filter-clear"?510:389);
            if(frame>=4)io.AddMouseButtonEvent(0,frame==4);
        }
        if((scene is "folder-menu" or "design-menu" or "design-clone") && frame is 2 or 3)
        {
            io.AddMousePosEvent(84,scene=="folder-menu"?212:278);
            io.AddMouseButtonEvent(1,frame==2);
        }
        if(scene=="design-clone" && frame is 5 or 6 or 7)
        {
            io.AddMousePosEvent(132,321);
            if(frame>=6)io.AddMouseButtonEvent(0,frame==6);
        }
        if(scene=="favourite-design" && frame is 2 or 3 or 4)
        {
            io.AddMousePosEvent(277,68);
            if(frame>=3)io.AddMouseButtonEvent(0,frame==3);
        }
        if(scene=="ownership-bypass" && frame is 2 or 3 or 4)
        {
            io.AddMousePosEvent(870,67);
            if(frame>=3)io.AddMouseButtonEvent(0,frame==3);
        }
        if(scene=="folder-drag")
        {
            if(frame is 1 or 2)io.AddMousePosEvent(85,245);
            if(frame==2)io.AddMouseButtonEvent(0,true);
            if(frame==3)io.AddMousePosEvent(105,244);
            if(frame is 4 or 5)io.AddMousePosEvent(80,179);
            if(frame==6)io.AddMouseButtonEvent(0,false);
        }
        if((scene is "clear-gear" or "clear-accessory") && frame is 5 or 6 or 7)
        {
            io.AddMousePosEvent(430,307);
            if(frame>=6)io.AddMouseButtonEvent(0,frame==6);
        }
        if(scene=="appearance-colour" && frame is 3 or 4 or 5){io.AddMousePosEvent(layout.NailColourPoint.X,layout.NailColourPoint.Y);if(frame>=4)io.AddMouseButtonEvent(0,frame==4);}
        if(scene is "view-base-picker" or "view-body-hair" && frame is 3 or 4 or 5){
            var point=scene=="view-base-picker"?layout.BasePickerPoint:layout.FormChoicePoint;
            io.AddMousePosEvent(point.X,point.Y);if(frame>=4)io.AddMouseButtonEvent(0,frame==4);
        }
        ImGui.NewFrame();ImGui.SetNextWindowPos(Vector2.Zero);ImGui.SetNextWindowSize(io.DisplaySize);
        WindowShell.PushHostStyle();ImGui.Begin("Aetherloom",WindowShell.HostFlags|ImGuiWindowFlags.NoResize|ImGuiWindowFlags.NoMove);WindowShell.PopHostStyle();
        if(frame is 1 or 2)layout.Show(scene switch{"overlays-editor" or "overlays-inherited" or "overlays-empty" or "overlays-picker"=>"Overlays","copy-plate-appearance" or "ui-scale"=>"Appearance","copy-plate-details"=>"Details","copy-plate-assignments"=>"Assignments","copy-plate-accessories"=>"Accessories","preset-favourite"=>"Body detail","gender-select" or "job-select" or "designed-for" or "intended-for" or "details" or "filters" or "tags" or "filter-clear" or "tag-select"=>"Details","view-base-picker" or "outfit-details" or "hair" or "paint" or "colors" or "lip-color" or "appearance"=>"Appearance","view-body-hair" or "appearance-mode" or "appearance-colour"=>"Body detail","appearance-character" or "appearance-features" or "appearance-feature-select" or "appearance-dot-select"=>"Character","appearance-shape"=>"Body shape","appearance-assignments"=>"Assignments","accessories" or "earrings" or "clear-accessory"=>"Accessories","rule-conflict" or "rule-cancel" or "rule-move" or "rule-switch" or "rule-tab" or "rule-add" or "assignments" or "jobs" or "zones"=>"Assignments",_=>"Gear"},
            scene switch{"overlays-picker"=>"overlay-add","gender-select" or "designed-for"=>WardrobeMetadata.Gender,"job-select" or "intended-for"=>WardrobeMetadata.Intended,"import"=>"import","new-design"=>"new-design","new-folder"=>"new-folder","view-design-menu" or "view-folder-menu" or "view-rename-design" or "view-delete-design" or "view-rename-folder" or "view-delete-folder"=>"library-menu","tags" or "tag-select"=>"tag-Style","filters" or "filter-clear" or "weapon-filter"=>"filters","jobs"=>"Jobs","zones"=>"Zones","dye" or "dye-neutral"=>"Body-dye0","colors"=>"HairColor","lip-color"=>"LipColor","view-mainhands"=>"MainHand","items" or "scroll-gear" or "clear-gear"=>"Body","earrings" or "clear-accessory"=>"Ears","hair"=>"Hairstyle","paint"=>"FacePaint",_=>null});
        float normalFontHeight=ImGui.GetTextLineHeight();
        layout.Draw(()=>BeginInvoke(Close));ImGui.End();ImGui.Render();surface.Paint(ClientSize.Width,ClientSize.Height);
        if(++frame==(scene=="scroll-gear"?18:scene=="scroll-library"?17:scene=="separate-trees-return"?12:scene=="separate-trees"?9:scene is "global-mode" or "rule-conflict" or "rule-move" or "rule-cancel"?12:scene is "view-base-picker" or "view-body-hair" or "appearance-colour" or "design-clone" or "folder-drag" or "clear-gear" or "clear-accessory" or "weapon-filter" or "gender-select" or "job-select" or "browser-crest"?9:6) && output!=null){
            var rootFont=layout.UiFontHeights["Root"];
            if(Math.Abs(rootFont-normalFontHeight)>.1f)throw new InvalidOperationException($"Workspace changed the normal font: {rootFont}, expected {normalFontHeight}");
            foreach(var observed in layout.UiFontHeights)if(Math.Abs(observed.Value-rootFont)>.1f)throw new InvalidOperationException($"Unexpected UI magnification: {observed.Key}={observed.Value}, normal={rootFont}");
            if(scene is "ui-scale" or "browser-scale")File.WriteAllText(output+".metrics.json",System.Text.Json.JsonSerializer.Serialize(new{font=rootFont,panels=layout.UiFontHeights,width=ClientSize.Width,height=ClientSize.Height}));
            if(scene is "separate-trees" or "separate-trees-return"){
                File.WriteAllText(output+".tree.json",System.Text.Json.JsonSerializer.Serialize(new{mode=fixture!.AppearanceMode,selected=fixture.Selected,designs=fixture.Designs.ToArray(),tree=layout.TreeMetrics}));
                bool appearance=scene=="separate-trees";
                if(fixture!.AppearanceMode!=appearance || !layout.RenderedDesigns.Contains(fixture.Selected) || layout.RenderedFolders.Count==0 || layout.RenderedFolders.Any(folder=>!folder.StartsWith(appearance?"[AL] Characters":"[AL] Adventuring")))throw new InvalidOperationException("Library mode displayed folders from the other tree.");
            }
            if(scene?.StartsWith("copy-plate-")==true && fixture!.PlateCopies!=1)throw new InvalidOperationException("Copy to glamour plate was not reachable from "+scene);
            if(scene=="preset-favourite" && !fixture!.IsFavourite(fixture.Selected))throw new InvalidOperationException("Appearance preset favourite action was not reachable.");
            if(scene=="appearance-dot-select" && fixture!.Style("Eyebrows")!=5)throw new InvalidOperationException("The last facial choice dot did not select its actual zero-based value.");
            if(scene=="appearance-feature-select" && (fixture!.Style("FacialFeature3")!=0||fixture.Style("FacialFeature1")!=1))throw new InvalidOperationException("The feature thumbnail changed unrelated facial feature bits.");
            if(scene=="browser-crest" && fixture!.PreviewCrest!=true){surface.Capture(output!,ClientSize.Width,ClientSize.Height);throw new InvalidOperationException("The native FC emblem control did not reach the pending gear preview. Point "+layout.CrestTogglePoint+", value "+fixture.PreviewCrest);}
            if(scene=="browser-crest-unsupported" && layout.CrestTogglePoint!=null)throw new InvalidOperationException("Unsupported gear exposed an emblem toggle.");
            if(scene=="gear-browser" && !layout.BrowserFitsViewport)throw new InvalidOperationException("Expanded browser extends beyond the viewport.");
            if(scene=="appearance-colour" && !layout.NailPickerOpen)throw new InvalidOperationException("Nail colour picker did not open.");
            if((scene is "rule-switch" or "rule-tab" or "rule-add" or "rule-move") && !layout.EmptyAssignmentDraft)
                throw new InvalidOperationException("The assignment editor kept a completed or abandoned draft.");
            surface.Capture(output,ClientSize.Width,ClientSize.Height);
            if(scene is "browser-cancel" or "browser-switch" && (layout.ExpandedBrowserOpen || fixture!.Slots(false).Single(s=>s.Key=="Body").Item.Id!=3))
                throw new InvalidOperationException("Cancelling or switching designs must discard the browser preview.");
            if(scene=="scroll-gear" && fixture!.Slots(false).Single(s=>s.Key=="Body").Item.Id<=1024)
                throw new InvalidOperationException("Wheel scrolling must reach and select gear past the first 24 items.");
            if(scene=="global-mode" && (fixture!.AssignmentMode || fixture.Title!="Moonlit Waltz"))
                throw new InvalidOperationException("Switching designs must preserve global Manual mode.");
            if(scene is "rule-conflict" or "rule-cancel" or "rule-move")
            {
                var owner=fixture!.RuleOwner("region:22|job:21");
                if(owner==null || (owner==fixture.Selected)!=(scene=="rule-move"))
                    throw new InvalidOperationException("Only an explicitly confirmed move may replace an assignment.");
            }
            if(scene=="gender-select" && !fixture!.Tags.Contains("gender:Male"))
                throw new InvalidOperationException("Selecting Male did not update the design.");
            if(scene=="job-select" && !fixture!.Tags.Contains("intended:Bard"))
                throw new InvalidOperationException("Searching BRD and choosing Bard did not update the design.");
            if(scene=="weapon-filter" && fixture!.WeaponTermRequests==0)
                throw new InvalidOperationException("The weapon job dropdown did not query configured weapons.");
            if(scene=="filter-clear" && !layout.FilterClearPassed)
                throw new InvalidOperationException("Clearing filters must preserve the search text.");
            if(scene=="tag-select" && !fixture!.Tags.Contains("style:Vintage"))
                throw new InvalidOperationException("Selecting a style suggestion must save its category.");
            if(scene=="favourite-design" && !fixture!.IsFavourite(fixture.Selected))
                throw new InvalidOperationException("The star must favourite the selected design.");
            if(scene=="ownership-bypass" && !fixture!.BypassOwnership)
                throw new InvalidOperationException("Design title switch did not enable the ownership bypass.");
            if(scene=="design-clone" && (fixture!.Title!="Highland Scout (copy)" ||
                !fixture.Designs.Any(d=>d.Name=="Highland Scout" && d.Id!=fixture.Selected) ||
                fixture.DesignRules.Any()))
                throw new InvalidOperationException("Cloning must select an independent, unassigned copy.");
            if(scene=="folder-drag" && !fixture!.Folders.Contains("[AL] Winter"))
                throw new InvalidOperationException("Dropping Winter onto the root did not promote it.");
            if(scene is "clear-gear" or "clear-accessory")
            {
                bool accessory=scene=="clear-accessory";
                var slot=fixture!.Slots(accessory).Single(s=>s.Key==(accessory?"Ears":"Body"));
                if(slot.Item.Id!=0 || slot.First!=0 || slot.Second!=0 || !slot.Apply)
                    throw new InvalidOperationException("Empty slot should clear the item and both dyes and enable application.");
            }
            surface.Capture(output,ClientSize.Width,ClientSize.Height);BeginInvoke(Close);}
    }
    protected override void OnMouseMove(MouseEventArgs e){if(surface!=null)ImGui.GetIO().AddMousePosEvent(e.X,e.Y);}
    protected override void OnMouseDown(MouseEventArgs e){if(surface!=null)ImGui.GetIO().AddMouseButtonEvent(e.Button==MouseButtons.Right?1:0,true);}
    protected override void OnMouseUp(MouseEventArgs e){if(surface!=null)ImGui.GetIO().AddMouseButtonEvent(e.Button==MouseButtons.Right?1:0,false);}
    protected override void OnMouseWheel(MouseEventArgs e){if(surface!=null)ImGui.GetIO().AddMouseWheelEvent(0,e.Delta/120f);}
    protected override void OnKeyPress(KeyPressEventArgs e){if(surface!=null&&!char.IsControl(e.KeyChar))ImGui.GetIO().AddInputCharacter(e.KeyChar);}
    protected override void OnFormClosed(FormClosedEventArgs e){timer.Dispose();surface?.Dispose();ImGui.DestroyContext();base.OnFormClosed(e);}
}

namespace Aetherloom
{
    internal sealed partial class WardrobeLayout
    {
        internal void ConfigureScene(string? scene)
        {
            if(scene=="new-design")newName="New outfit";
            if(scene=="new-folder")folderName="New collection";
            if(scene=="settings")ShowSettings();
            if(scene is "view-design-menu" or "view-folder-menu" or "view-rename-design" or "view-delete-design" or "view-rename-folder" or "view-delete-folder"){
                bool designMenu=scene.Contains("design");
                contextDesign=designMenu?wardrobe.Selected:Guid.Empty;contextFolder=wardrobe.Folders.First(f=>f.StartsWith("[AL]"));
                folderName=designMenu?wardrobe.Title:WardrobeLibrary.Label(contextFolder);contextPosition=new Vector2(140,300);
                libraryAction=scene.Contains("rename")?LibraryAction.Rename:scene.Contains("delete")?LibraryAction.Delete:LibraryAction.Menu;
            }

            if(scene is "gear-browser" or "browser-crest" or "browser-crest-unsupported" or "browser-scale" or "browser-cancel" or "browser-switch")OpenGearBrowser(wardrobe.Slots(false).First(s=>s.Key=="Body"));
            if(scene is "assignments" or "jobs" or "zones"){locationType="Hub";rulePlace="city:500";ruleJob="job:21";}
            if(scene is "rule-conflict" or "rule-move" or "rule-cancel" or "rule-switch" or "rule-tab" or "rule-add"){locationType="Region";rulePlace="region:22";ruleJob="job:21";}
            if(scene=="rule-add")ruleJob="job:23";
            if(scene is "tags" or "tag-select")newTag="Vi";
            if(scene=="filter-clear"){filter="Highland";onlyAvailable=true;}
            if(scene is not ("filters" or "filter-clear"))return;
            filters[WardrobeMetadata.Intended].Add("Ranged DPS");
            filters["Style"].Add("Casual");
        }
        internal object TreeMetrics=>new{folder,revealed,expanded=expanded.ToArray()};
        internal bool ExpandedBrowserOpen=>browserSlot!=null;
        internal bool EmptyAssignmentDraft=>rulePlace.Length==0 && locationType.Length==0 && extraJobs.Count==0 && extraPlaces.Count==0 && moveRequest==null;
        internal bool FilterClearPassed=>FilterCount==0 && filter=="Highland" && !onlyAvailable;
    }
}
