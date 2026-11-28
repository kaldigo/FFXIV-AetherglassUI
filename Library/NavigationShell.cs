using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

/// <summary>Opt-in two-level navigation built on the existing window chrome.</summary>
public sealed class NavigationShell
{
    private readonly WindowShell chrome=new(){ShowIconRail=false,ShowPageHeading=false,EdgeToEdgeBody=true,DockVerticalPadding=0};
    public NavigationState State { get; } = new();
    public float SidebarWidth { get; set; } = 190;
    public float ContentMinimum { get; set; } = 500;
    public bool Compact { get; private set; }
    public Action? Close { get; set; }
    public Action? Dock { get; set; }
    public float DockHeight { get; set; } = 43;
    public ChangeSummary? Changes { get; set; }
    public Action? ContextToolbar { get; set; }
    public Action? CompactContextToolbar { get; set; }
    public Action? HeaderToolbar { get; set; }
    public Action? SearchTrailing { get; set; }
    private string rendered="";
    private bool restore;
    private bool compactSearch;
    private float dockContentHeight=23;
    public void Navigate(string id,IReadOnlyList<NavigationPage> pages,string? setting=null)
    {
        State.Navigate(id,pages,setting);restore=true;
    }
    public void Draw(string title,string context,IReadOnlyList<NavigationPage> pages,Action<Vector2,float> mark,IReadOnlyList<SettingLink>? links=null)
    {
        NavigationState.Validate(pages);
        if(!pages.Any(p=>p.Id==State.Current))State.Navigate(pages[0].Id,pages);
        float scale=WorkspaceControls.Scale,width=ImGui.GetWindowWidth()/scale;
        Compact=width<SidebarWidth+ContentMinimum;
        chrome.Close=Close;
        chrome.HeaderContent=HeaderToolbar;
        chrome.HeaderContentMinimumWidth=SidebarWidth+ContentMinimum;
        bool pending=Changes?.Visible??false;
        float changeHeight=pending?PageControls.ChangeBarHeight(width-28,Changes!):0;
        chrome.DockHeight=(Dock==null?0:DockHeight)+changeHeight;
        chrome.Dock=Dock==null&&!pending?null:()=>{
            var dockOrigin=ImGui.GetCursorScreenPos();
            if(pending)
            {
                bool show=ImGui.BeginChild("changes",new Vector2(0,changeHeight*scale),false,ImGuiWindowFlags.NoScrollbar|ImGuiWindowFlags.NoScrollWithMouse);
                try{if(show){ImGui.SetCursorPosY(4*scale);PageControls.ChangeBar(Changes!);}}finally{ImGui.EndChild();}
            }
            if(Dock!=null)
            {
                var rowOrigin=dockOrigin+new Vector2(0,changeHeight*scale);
                if(pending)ImGui.GetWindowDrawList().AddLine(rowOrigin,rowOrigin+new Vector2(ImGui.GetWindowWidth(),0),0x21e8d3c9);
                float inset=Math.Max(0,(DockHeight-dockContentHeight)/2)*scale;
                ImGui.SetCursorScreenPos(rowOrigin+new Vector2(0,inset));
                ImGui.BeginGroup();
                try{Dock();}finally{ImGui.EndGroup();}
                dockContentHeight=ImGui.GetItemRectSize().Y/scale;
            }
        };
        chrome.Draw(title,context,[new Destination("navigation","","",()=>DrawBody(pages,links??[]))],mark);
    }
    private void DrawBody(IReadOnlyList<NavigationPage> pages,IReadOnlyList<SettingLink> links)
    {
        float scale=WorkspaceControls.Scale,rail=(Compact?49:SidebarWidth)*scale;
        var size=ImGui.GetContentRegionAvail();
        bool show=ImGui.BeginChild("navigation",new Vector2(rail,size.Y),false);
        try {if(show)Sidebar(pages);}finally{ImGui.EndChild();}
        ImGui.SameLine(0,0);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding,new Vector2(Compact?10:18,10)*scale);
        bool content=ImGui.BeginChild("navigation-content",new Vector2(Math.Max(1,size.X-rail),size.Y),false,ImGuiWindowFlags.AlwaysUseWindowPadding|ImGuiWindowFlags.NoScrollbar|ImGuiWindowFlags.NoScrollWithMouse);
        ImGui.PopStyleVar();
        try
        {
            if(!content)return;
            var current=pages.First(p=>p.Id==State.Current);
            var parent=current.ParentId==null?current:pages.First(p=>p.Id==current.ParentId);
            if(Compact)
            {
                if(State.CanBack){if(Controls.ActionButton("<###compact-back")){State.Back(pages);restore=true;}ImGui.SameLine();}
                ImGui.SetNextItemWidth(-50*scale);
                if(ImGui.BeginCombo("##page",parent.Label+" / "+current.Label))
                {
                    try{foreach(var child in pages.Where(p=>p.ParentId==parent.Id&&p.ShowInNavigation))if(ImGui.Selectable(child.Label,child.Id==current.Id))Navigate(child.Id,pages);}
                    finally{ImGui.EndCombo();}
                }
                ImGui.SameLine();if(Controls.ActionButton("?###find"))compactSearch=!compactSearch;
                if(Controls.HintRequested())ImGui.SetTooltip("Search all settings");
            }
            string search=State.Search;
            if(!Compact||compactSearch||search.Length>0)
                if(Controls.Search("##global-search","Search all settings...",ref search)){State.Search=search;State.SearchScroll=0;restore=true;}
            if(!Compact&&State.CanBack&&Controls.ActionButton("< Back")){State.Back(pages);restore=true;}
            SearchTrailing?.Invoke();
            if(State.Search.Length==0)
            {
                if(Compact&&CompactContextToolbar!=null){if(ImGui.GetWindowHeight()>=500*scale)CompactContextToolbar();}
                else if(HeaderToolbar==null)ContextToolbar?.Invoke();
            }
            ImGui.Separator();
            string key=State.Search.Length>0?"search":State.Current;
            bool changed=rendered!=key;
            bool body=ImGui.BeginChild("page###"+key,Vector2.Zero,false);
            try
            {
                if(changed||restore){ImGui.SetScrollY(key=="search"?State.SearchScroll:State.Page(State.Current).Scroll);rendered=key;restore=false;}
                if(key=="search")State.SearchScroll=ImGui.GetScrollY();else State.Page(State.Current).Scroll=ImGui.GetScrollY();
                if(!body)return;
                if(key=="search")SearchResults(pages,links);
                else
                {
                    current=pages.First(p=>p.Id==State.Current);
                    ImGui.PushID(current.Id);
                    try{current.Draw();}finally{ImGui.PopID();}
                }
            }
            finally { ImGui.EndChild(); }
        }
        finally { ImGui.EndChild(); }
    }
    private void Sidebar(IReadOnlyList<NavigationPage> pages)
    {
        var current=pages.First(p=>p.Id==State.Current);
        string root=current.ParentId??current.Id;
        string? group=null;
        foreach(var page in pages.Where(p=>p.ParentId==null&&p.ShowInNavigation))
        {
            if(!Compact&&page.Group!=group&&page.Group!=null){ImGui.Separator();ImGui.TextDisabled(page.Group);group=page.Group;}
            if(NavButton(page,page.Id==root,false))Navigate(page.Id,pages);
            if(!Compact&&page.Id==root)
                foreach(var child in pages.Where(p=>p.ParentId==page.Id&&p.ShowInNavigation))if(NavButton(child,child.Id==State.Current,true))Navigate(child.Id,pages);
        }
        if(Compact&&ContextToolbar!=null)
        {
            if(Controls.ActionButton("...###context-menu"))ImGui.OpenPopup("navigation-context");
            if(Controls.HintRequested())ImGui.SetTooltip("Inspect job, mode and engine");
            if(ImGui.BeginPopup("navigation-context"))
            {
                try{ContextToolbar();}finally{ImGui.EndPopup();}
            }
        }
    }
    private bool NavButton(NavigationPage page,bool selected,bool child)
    {
        float scale=WorkspaceControls.Scale;
        var pos=ImGui.GetCursorScreenPos();
        ImGui.PushStyleColor(ImGuiCol.Button,selected?new Vector4(.42f,.87f,.83f,.12f):Vector4.Zero);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);
        ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign,new Vector2(0,.5f));
        string label=Compact&&page.DrawIcon==null?page.Icon:"";
        bool clicked;
        try{clicked=ImGui.Button(label+"###nav-"+page.Id,new Vector2(Math.Max(1,ImGui.GetContentRegionAvail().X), (child?32:42)*scale));}
        finally{ImGui.PopStyleVar(2);ImGui.PopStyleColor();}
        var draw=ImGui.GetWindowDrawList();
        if(!Compact)
        {
            var text=pos+new Vector2(child?20:42,child?7:12)*scale;
            draw.PushClipRect(pos,pos+ImGui.GetItemRectSize(),true);draw.AddText(text,0xffeeebe8,page.Label);draw.PopClipRect();
        }
        if(selected)draw.AddRectFilled(pos,pos+new Vector2(3,(child?32:42))*scale,0xffced462);
        if(!child)page.DrawIcon?.Invoke(pos+new Vector2(12,12)*scale,18*scale,selected?0xffa5d868:0xffc7c7c7);
        if(Controls.HintRequested())ImGui.SetTooltip(page.Label);
        return clicked;
    }
    private void SearchResults(IReadOnlyList<NavigationPage> pages,IReadOnlyList<SettingLink> links)
    {
        var matches=NavigationState.Find(State.Search,links,pages).ToArray();
        ImGui.TextDisabled($"{matches.Length} matching setting(s)");
        foreach(var entry in matches)
        {
            var page=pages.First(p=>p.Id==entry.PageId);
            if(PageControls.Link(entry.PageId+"/"+entry.Id,entry.Label,page.Label+(entry.Context.Length==0?"":" · "+entry.Context)))Navigate(entry.PageId,pages,entry.Id);
        }
        if(matches.Length==0)ImGui.TextWrapped("Try a different term or clear search to browse pages.");
    }
}
