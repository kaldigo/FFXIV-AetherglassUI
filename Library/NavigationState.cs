namespace AetherglassUI;

/// <summary>Presentation state only. Never owns settings, drafts or persistence.</summary>
public sealed class PageState
{
    public string Query { get; set; } = "";
    public string? SelectedRecord { get; set; }
    public float Scroll { get; set; }
    public string? RevealSetting { get; set; }
}

public sealed record NavigationPage(string Id, string Label, Action Draw)
{
    public string Icon { get; init; } = "";
    public string Description { get; init; } = "";
    public string? ParentId { get; init; }
    public string? Group { get; init; }
    public bool ShowInNavigation { get; init; } = true;
    public Action<System.Numerics.Vector2,float,uint>? DrawIcon { get; init; }
}

public sealed record SettingLink(string Id, string PageId, string Label, string Keywords = "", string Context = "")
{
    public Func<bool>? Visible { get; init; }
}

public sealed class NavigationState
{
    private readonly Dictionary<string,PageState> pages = [];
    private readonly Dictionary<string,string> children = [];
    private readonly Stack<(string Page,string Search,float Scroll)> history = [];
    public string Current { get; private set; } = "";
    public string Search { get; set; } = "";
    public float SearchScroll { get; set; }
    public bool CanBack => history.Count > 0;
    public PageState Page(string id)
    {
        if(!pages.TryGetValue(id,out var state))pages.Add(id,state=new());
        return state;
    }
    public string Resolve(string id,IReadOnlyList<NavigationPage> routes)
    {
        var parent=routes.FirstOrDefault(p=>p.Id==id) ?? throw new ArgumentException("Unknown page: "+id);
        var first=routes.FirstOrDefault(p=>p.ParentId==parent.Id);
        if(first==null)return parent.Id;
        return children.TryGetValue(id,out var child)&&routes.Any(p=>p.Id==child&&p.ParentId==id)?child:first.Id;
    }
    public void Navigate(string id,IReadOnlyList<NavigationPage> routes,string? reveal=null)
    {
        string next=Resolve(id,routes);
        if(Current==next&&Search.Length==0){Page(next).RevealSetting=reveal;return;}
        if(Current.Length>0)history.Push((Current,Search,SearchScroll));
        Select(next,routes);Search="";Page(next).RevealSetting=reveal;
    }
    private void Select(string id,IReadOnlyList<NavigationPage> routes)
    {
        Current=id;
        var parent=routes.First(p=>p.Id==id).ParentId;
        if(parent!=null)children[parent]=id;
    }
    public bool Back(IReadOnlyList<NavigationPage> routes)
    {
        while(history.TryPop(out var previous))
        {
            if(!routes.Any(p=>p.Id==previous.Page))continue;
            Select(previous.Page,routes);Search=previous.Search;SearchScroll=previous.Scroll;return true;
        }
        return false;
    }
    public static void Validate(IReadOnlyList<NavigationPage> routes)
    {
        if(routes.Count==0)throw new ArgumentException("At least one page is required.");
        if(routes.Any(p=>string.IsNullOrWhiteSpace(p.Id))||routes.Select(p=>p.Id).Distinct().Count()!=routes.Count)
            throw new ArgumentException("Page IDs must be nonempty and unique.");
        foreach(var page in routes.Where(p=>p.ParentId!=null))
            if(!routes.Any(p=>p.Id==page.ParentId&&p.ParentId==null))
                throw new ArgumentException("Navigation supports a root and one level of child pages.");
    }
    public static IEnumerable<SettingLink> Find(string query,IEnumerable<SettingLink> entries,IReadOnlyList<NavigationPage> routes)
    {
        var words=query.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries);
        return entries.Where(e=>(e.Visible?.Invoke()??true)&&routes.Any(p=>p.Id==e.PageId)&&words.All(w=>
            $"{e.Label} {e.Keywords} {e.Context} {routes.First(p=>p.Id==e.PageId).Label}"
                .Contains(w,StringComparison.OrdinalIgnoreCase)));
    }
}
