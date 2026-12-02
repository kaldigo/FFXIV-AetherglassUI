using AetherglassUI;

int checks=0,draws=0;
void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
void Rejected(NavigationPage[] routes,string reason)
{
    bool rejected=false;
    try{NavigationState.Validate(routes);}catch(ArgumentException){rejected=true;}
    Check(rejected,reason);
}
NavigationPage[] routes=[
    new("play","Play",()=>draws++),
    new("combat","Combat",()=>draws++),
    new("healing","Healing & allies",()=>draws++){ParentId="combat"},
    new("targeting","Targeting",()=>draws++){ParentId="combat"},
    new("hotbars","Hotbars",()=>draws++),
    new("mapping","Layout",()=>draws++){ParentId="hotbars"}
];
NavigationState.Validate(routes);
Rejected([],"An empty navigation registry was accepted");
Rejected([new("same","One",()=>{}),new("same","Two",()=>{})],"Duplicate IDs were accepted");
Rejected([new("","Empty",()=>{})],"An empty ID was accepted");
Rejected([new("child","Child",()=>{}){ParentId="missing"}],"An orphan page was accepted");
Rejected([new("root","Root",()=>{}),new("child","Child",()=>{}){ParentId="root"},new("grandchild","Grandchild",()=>{}){ParentId="child"}],"A third navigation level was accepted");
var nav=new NavigationState();
nav.Navigate("combat",routes);
Check(nav.Current=="healing","A workspace did not open its first child");
nav.Navigate("targeting",routes);
var state=nav.Page("targeting");state.Query="enemy focus";state.Scroll=160;state.SelectedRecord="focus";
nav.Navigate("hotbars",routes);nav.Navigate("combat",routes);
Check(nav.Current=="targeting","A workspace lost its selected child");
Check(state.Query=="enemy focus"&&state.Scroll==160&&state.SelectedRecord=="focus","Navigation overwrote page context");
nav.Search="raise resurrection";nav.SearchScroll=90;nav.Navigate("healing",routes,"raise");
Check(nav.Search==""&&nav.Page("healing").RevealSetting=="raise","A search result did not reveal the exact setting");
Check(nav.Back(routes)&&nav.Search=="raise resurrection"&&nav.SearchScroll==90,"Back did not restore search and position");
SettingLink[] entries=[
    new("raise","healing","Resurrect party members","raise resurrection","Wrath"),
    new("aoe","targeting","AoE threshold","enemy count"),
    new("hidden","healing","Hidden resurrection","raise"){Visible=()=>false},
    new("gone","missing","Removed destination","raise")
];
Check(NavigationState.Find("raise resurrection",entries,routes).Select(e=>e.Id).SequenceEqual(["raise"]),"Multiword search or visibility failed");
Check(!NavigationState.Find("unmatched term",entries,routes).Any(),"An unmatched query returned settings");
Check(draws==0,"Navigation/search executed page or mutation callbacks");
var split=new SplitWorkspace{PrimaryMinimum=380,SecondaryMinimum=300};
Check(split.Fits(692)&&!split.Fits(691),"Pane minimum widths were not respected");
var page=new SettingsPage{Query="old query"};page.RevealSetting("exact-id");
Check(page.Query=="","Revealing a row left a conflicting filter active");
var draft=new ScopeDraft<int>(v=>v,(a,b)=>a==b);
draft.LoadWithParent("White Mage",1,true,80,40);
draft.Override(false,40);draft.LoadWithParent("White Mage",1,true,80,55);
Check(draft.Dirty&&!draft.Overridden&&draft.Value==55,"Removing an override lost its current inherited value");
draft.LoadWithParent("White Mage",1,true,80,55,true);
Check(draft.Overridden&&draft.Value==80&&!draft.Dirty,"Discard did not restore the saved override");
draft.Value=90;draft.LoadWithParent("White Mage",2,true,95,55);
Check(draft.Stale&&draft.Value==90,"A concurrent revision replaced a dirty draft");
Check(!draft.Apply((_,_,_,_)=>throw new Exception("Unexpected save")),"A stale draft was applied");

Check(PresetFooter.Height(700)==44&&PresetFooter.Height(400)==78,"Preset footer did not reserve its wrapped controls");
Check(Enum.GetValues<PageIcon>().Distinct().Count()==5,"Page icons are not distinct");

Console.WriteLine($"Passed {checks} Aetherglass navigation, search, layout and draft regression checks.");
