using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

public readonly record struct ToolbarField(string Id, float Width, Action Draw);
public sealed record ChangeSummary(string Owner, string Summary, bool Dirty, Action Save, Action Discard)
{
    public Action? Review { get; init; }
    public string? Error { get; init; }
    public bool Stale { get; init; }
    public string SaveLabel { get; init; } = "Save changes";
    public bool Visible => Dirty || Stale || !string.IsNullOrEmpty(Error);
}

/// <summary>Reusable page composition. All values and mutations are supplied by the consumer.</summary>
public static class PageControls
{
    public static float Scale => WorkspaceControls.Scale;
    public static void Heading(string title,string description="",string breadcrumb="")
    {
        if(breadcrumb.Length>0)ImGui.TextDisabled(breadcrumb);
        ImGui.SetWindowFontScale(1.2f);
        ImGui.TextWrapped(title);
        ImGui.SetWindowFontScale(1);
        if(description.Length>0)ImGui.TextWrapped(description);
        ImGui.Dummy(new Vector2(0,8*Scale));
    }

    /// <summary>Widths are logical units. Fields wrap as a unit and clamp to the owning surface.</summary>
    public static void Toolbar(params ToolbarField[] fields)
    {
        float left=ImGui.GetCursorScreenPos().X,right=left+ImGui.GetContentRegionAvail().X;
        for(int i=0;i<fields.Length;i++)
        {
            var field=fields[i];
            float width=Math.Min(field.Width*Scale,Math.Max(1,right-left));
            if(i>0&&ImGui.GetItemRectMax().X+10*Scale+width<=right)ImGui.SameLine(0,10*Scale);
            ImGui.PushID(field.Id);ImGui.BeginGroup();ImGui.PushItemWidth(width);
            try { field.Draw(); } finally { ImGui.PopItemWidth();ImGui.EndGroup();ImGui.PopID(); }
        }
    }

    public static void Scope(string id,string editing,string source,Action? choose=null,Action? editSource=null,Action? reset=null)
    {
        ImGui.PushID(id);
        try
        {
            Toolbar(new("scope",240,()=>{
                ImGui.TextDisabled("Editing");
                if(choose==null)ImGui.TextWrapped(editing);
                else if(Controls.ActionButton(editing+"###scope"))choose();
            }),new("source",250,()=>{
                ImGui.TextDisabled("Effective source");ImGui.TextWrapped(source);
            }));
            if(editSource!=null||reset!=null)Toolbar(
                new("source-action",120,()=>{if(editSource!=null&&Controls.ActionButton("Edit source"))editSource();}),
                new("reset",160,()=>{if(reset!=null&&Controls.ActionButton("Use inherited value"))reset();}));
            ImGui.Dummy(new Vector2(0,8*Scale));
        }
        finally { ImGui.PopID(); }
    }

    public static void Badge(string text,StateTone tone=StateTone.Ready)
    {
        uint ink=tone switch {StateTone.Pending=>0xff60bef4,StateTone.Error=>0xff8888ff,StateTone.Attention=>0xff60bef4,_=>0xffc6beb8};
        var p=ImGui.GetCursorScreenPos();var size=ImGui.CalcTextSize(text)+new Vector2(14,6)*Scale;
        ImGui.GetWindowDrawList().AddRectFilled(p,p+size,(ink&0x00ffffff)|0x24000000,4*Scale);
        ImGui.GetWindowDrawList().AddText(p+new Vector2(7,3)*Scale,ink,text);ImGui.Dummy(size);
    }

    public static void Section(string id,string title,Action draw,string description="",string status="",StateTone tone=StateTone.Ready)
    {
        ImGui.PushID(id);
        var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        var innerCellPadding=ImGui.GetStyle().CellPadding;
        ImGui.PushStyleVar(ImGuiStyleVar.CellPadding,new Vector2(12,10)*Scale);
        bool visible=ImGui.BeginTable("section",1,ImGuiTableFlags.SizingStretchProp|ImGuiTableFlags.NoSavedSettings|ImGuiTableFlags.PadOuterX);
        try
        {
            if(visible)
            {
                ImGui.TableNextRow();ImGui.TableNextColumn();
                ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0,0x85170f0c);
                ImGui.TextWrapped(title);
                if(status.Length>0){if(ImGui.GetContentRegionAvail().X>420*Scale)ImGui.SameLine();Badge(status,tone);}
                if(description.Length>0)ImGui.TextWrapped(description);
                ImGui.Dummy(new Vector2(0,5*Scale));
                ImGui.PushStyleVar(ImGuiStyleVar.CellPadding,innerCellPadding);
                try{draw();}finally{ImGui.PopStyleVar();}
            }
        }
        finally { if(visible)ImGui.EndTable();ImGui.PopStyleVar();ImGui.PopID(); }
        ImGui.GetWindowDrawList().AddRect(start,new Vector2(start.X+width,ImGui.GetItemRectMax().Y),0x21e8d3c9,5*Scale);
        ImGui.Dummy(new Vector2(0,10*Scale));
    }

    public static bool Link(string id,string label,string detail="")
    {
        bool clicked=false;
        Controls.Row(id,label,detail,()=>clicked=Controls.ActionButton("Open >###open"));
        return clicked;
    }

    public static string Segmented(string id,string selected,params string[] options)
    {
        ImGui.PushID(id);
        try
        {
            float left=ImGui.GetCursorScreenPos().X,right=left+ImGui.GetContentRegionAvail().X;
            for(int i=0;i<options.Length;i++)
            {
                float width=ImGui.CalcTextSize(options[i]).X+20*Scale;
                if(i>0&&ImGui.GetItemRectMax().X+4*Scale+width<=right)ImGui.SameLine(0,4*Scale);
                if(options[i]==selected)ImGui.PushStyleColor(ImGuiCol.Button,0x40a4aa48);
                bool clicked=Controls.ActionButton(options[i]+"###choice"+i);
                if(options[i]==selected)ImGui.PopStyleColor();
                if(clicked)selected=options[i];
            }
            return selected;
        }
        finally { ImGui.PopID(); }
    }

    public static float ChangeBarHeight(float logicalWidth,ChangeSummary change)
    {
        float width=Math.Max(1,logicalWidth)*Scale;
        bool inline=InlineChangeBar(width,change);
        float rows=inline||width<500*Scale?1:2;
        float error=string.IsNullOrEmpty(change.Error)&&!change.Stale?0:
            ImGui.CalcTextSize(change.Error??"Saved values changed. Review before saving.",false,width).Y/Scale+4;
        return rows*34+4+error;
    }
    private static float ChangeActionsWidth(ChangeSummary change)=>ImGui.CalcTextSize(change.SaveLabel).X+ImGui.CalcTextSize("Discard").X+
        (change.Review==null?0:ImGui.CalcTextSize("Review changes").X)+(change.Review==null?50:80)*Scale;
    private static bool InlineChangeBar(float width,ChangeSummary change)=>width>=500*Scale&&
        ImGui.CalcTextSize(change.Summary+" · "+change.Owner).X+20*Scale+ChangeActionsWidth(change)<=width;
    public static void ChangeBar(ChangeSummary change)
    {
        ImGui.PushID("pending-"+change.Owner);
        try
        {
            float width=ImGui.GetContentRegionAvail().X;
            bool compact=width<500*Scale,inline=InlineChangeBar(width,change);
            var start=ImGui.GetCursorScreenPos();
            ImGui.AlignTextToFramePadding();
            ImGui.TextUnformatted(compact||!inline?change.Summary:change.Summary+" · "+change.Owner);
            if(compact&&Controls.HintRequested())ImGui.SetTooltip(change.Owner);
            if(compact)
            {
                ImGui.SameLine();
                ImGui.SetCursorScreenPos(new Vector2(start.X+width-ImGui.CalcTextSize("Changes...").X-20*Scale,start.Y));
                Toolbar(new ToolbarField("actions",120,()=>{if(Controls.ActionButton("Changes..."))ImGui.OpenPopup("draft-actions");
                        if(ImGui.BeginPopup("draft-actions"))
                        {
                            try
                            {
                                ImGui.TextWrapped(change.Owner);
                                if(change.Review!=null&&Controls.ActionButton("Review changes")){change.Review();ImGui.CloseCurrentPopup();}
                                ImGui.BeginDisabled(!change.Dirty||change.Stale||!string.IsNullOrEmpty(change.Error));
                                try{if(Controls.ActionButton(change.SaveLabel)){change.Save();ImGui.CloseCurrentPopup();}}finally{ImGui.EndDisabled();}
                                ImGui.BeginDisabled(!change.Dirty&&!change.Stale);
                                try{if(Controls.ActionButton("Discard")){change.Discard();ImGui.CloseCurrentPopup();}}finally{ImGui.EndDisabled();}
                            }
                            finally{ImGui.EndPopup();}
                        }
                    }));
                if(change.Stale||!string.IsNullOrEmpty(change.Error))ImGui.TextWrapped(change.Error??"Saved values changed. Review before saving.");
                return;
            }
            if(inline){ImGui.SameLine();ImGui.SetCursorScreenPos(new Vector2(start.X+width-ChangeActionsWidth(change),start.Y));}
            Toolbar(
                new("save",ImGui.CalcTextSize(change.SaveLabel).X/Scale+20,()=>{
                    ImGui.BeginDisabled(!change.Dirty||change.Stale||!string.IsNullOrEmpty(change.Error));
                    try { if(Controls.ActionButton(change.SaveLabel))change.Save(); }finally{ImGui.EndDisabled();}
                }),
                new("discard",ImGui.CalcTextSize("Discard").X/Scale+20,()=>{
                    ImGui.BeginDisabled(!change.Dirty&&!change.Stale);try{if(Controls.ActionButton("Discard"))change.Discard();}finally{ImGui.EndDisabled();}
                }),
                new("review",ImGui.CalcTextSize("Review changes").X/Scale+20,()=>{if(change.Review!=null&&Controls.ActionButton("Review changes"))change.Review();}));
            if(change.Stale||!string.IsNullOrEmpty(change.Error))ImGui.TextWrapped(change.Error??"Saved values changed. Review before saving.");
        }
        finally { ImGui.PopID(); }
    }
}
