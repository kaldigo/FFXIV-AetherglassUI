using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

public sealed record ChoiceOption(string Id,string Label,bool Enabled=true);
public sealed record CheckOption(string Id,string Label,bool Checked,bool Enabled=true);
public static class ChoiceControls
{
    /// <summary>Keep checkbox labels together and wrap before the next item would be clipped.</summary>
    public static void Checks(string id,IReadOnlyList<CheckOption> options,Action<string,bool> change)
    {
        ImGui.PushID(id);
        try
        {
            float right=ImGui.GetCursorScreenPos().X+ImGui.GetContentRegionAvail().X;
            for(int i=0;i<options.Count;i++)
            {
                var option=options[i];float width=ImGui.GetFrameHeight()+ImGui.GetStyle().ItemInnerSpacing.X+ImGui.CalcTextSize(option.Label).X;
                if(i>0&&ImGui.GetItemRectMax().X+ImGui.GetStyle().ItemSpacing.X+width<=right)ImGui.SameLine();
                ImGui.BeginDisabled(!option.Enabled);
                try{bool value=option.Checked;if(ImGui.Checkbox(option.Label+"###"+option.Id,ref value))change(option.Id,value);}
                finally{ImGui.EndDisabled();}
            }
        }
        finally{ImGui.PopID();}
    }
    public static bool BeginSelect(string id,string preview)
    {
        var at=ImGui.GetCursorScreenPos();float width=ImGui.CalcItemWidth(),height=ImGui.GetFrameHeight(),s=WorkspaceControls.Scale;
        var draw=ImGui.GetWindowDrawList();
        if(WorkspacePanels.Styled){
            string full=preview;float available=Math.Max(1,width-40*s);
            while(preview.Length>0 && ImGui.CalcTextSize(preview).X>available)preview=preview[..^1];
            if(preview!=full)preview=preview.Length>3?preview[..^3]+"...":"...";
        }
        bool open=ImGui.BeginCombo(id,preview,WorkspacePanels.Styled?ImGuiComboFlags.NoArrowButton:ImGuiComboFlags.None);
        if(WorkspacePanels.Styled){
            var c=at+new Vector2(width-16*s,height/2);uint ink=ImGui.GetColorU32(ImGuiCol.Text);
            draw.AddLine(c+new Vector2(-4,-2)*s,c+new Vector2(0,2)*s,ink,1.3f*s);
            draw.AddLine(c+new Vector2(0,2)*s,c+new Vector2(4,-2)*s,ink,1.3f*s);
        }
        return open;
    }
    public static string Select(string id,string selected,IReadOnlyList<ChoiceOption> options,string placeholder="Choose")
    {
        if(!BeginSelect(id,options.FirstOrDefault(o=>o.Id==selected)?.Label??placeholder))return selected;
        try
        {
            foreach(var option in options)
            {
                ImGui.BeginDisabled(!option.Enabled);
                try{if(ImGui.Selectable(option.Label+"###"+option.Id,selected==option.Id))selected=option.Id;}
                finally{ImGui.EndDisabled();}
            }
        }
        finally{ImGui.EndCombo();}
        return selected;
    }
    public static (string Choice,bool Checked) SelectAndCheck(string id,string selected,IReadOnlyList<ChoiceOption> options,string checkLabel,bool value,bool checkEnabled=true)
    {
        ImGui.PushID(id);
        try
        {
            float checkWidth=ImGui.CalcTextSize(checkLabel).X+ImGui.GetFrameHeight()+ImGui.GetStyle().ItemSpacing.X;
            float width=ImGui.GetContentRegionAvail().X;
            bool inline=width>=checkWidth+85*WorkspaceControls.Scale;
            ImGui.SetNextItemWidth(inline?Math.Max(1,width-checkWidth-ImGui.GetStyle().ItemSpacing.X):-1);
            selected=Select("##choice",selected,options);
            if(inline)ImGui.SameLine();
            ImGui.BeginDisabled(!checkEnabled);
            try{ImGui.Checkbox(checkLabel,ref value);}finally{ImGui.EndDisabled();}
            return(selected,value);
        }
        finally{ImGui.PopID();}
    }
    public static (Vector3 First,Vector3 Second) ColorPair(string id,Vector3 first,Vector3 second,string firstLabel="Color 1",string secondLabel="Color 2")
    {
        ImGui.PushID(id);
        try
        {
            bool shown=ImGui.BeginTable("colors",2,ImGuiTableFlags.SizingStretchSame);
            if(shown)
            {
                try
                {
                    ImGui.TableNextRow();ImGui.TableNextColumn();ImGui.SetNextItemWidth(-1);ImGui.ColorEdit3(firstLabel,ref first,ImGuiColorEditFlags.NoInputs);
                    ImGui.TableNextColumn();ImGui.SetNextItemWidth(-1);ImGui.ColorEdit3(secondLabel,ref second,ImGuiColorEditFlags.NoInputs);
                }
                finally{ImGui.EndTable();}
            }
            return(first,second);
        }
        finally{ImGui.PopID();}
    }
}

public sealed record PresetFooterState(string Selected,IReadOnlyList<ChoiceOption> Options,int Changes,Action<string> Select,Action Apply,Action Discard)
{
    public bool Busy{get;init;}
}
public static class PresetFooter
{
    public static bool Wraps(float logicalWidth)=>logicalWidth<560;
    public static float Height(float logicalWidth)=>Wraps(logicalWidth)?78:44;
    public static void Draw(PresetFooterState state)
    {
        float scale=WorkspaceControls.Scale;bool wrap=Wraps(ImGui.GetContentRegionAvail().X/scale);
        ImGui.BeginDisabled(state.Busy);
        try
        {
            if(wrap)
            {
                ImGui.AlignTextToFramePadding();ImGui.TextUnformatted("Preset");ImGui.SameLine();ImGui.SetNextItemWidth(-1);
                string choice=ChoiceControls.Select("##preset",state.Selected,state.Options);if(choice!=state.Selected)state.Select(choice);
                Row(state,true);
            }
            else
            {
                bool table=ImGui.BeginTable("preset-actions",3,ImGuiTableFlags.SizingStretchProp);
                if(table)try
                {
                    ImGui.TableSetupColumn("Preset",ImGuiTableColumnFlags.WidthStretch,1);
                    ImGui.TableSetupColumn("Changes",ImGuiTableColumnFlags.WidthFixed,150*scale);
                    ImGui.TableSetupColumn("Actions",ImGuiTableColumnFlags.WidthFixed,160*scale);
                    ImGui.TableNextRow();ImGui.TableNextColumn();ImGui.AlignTextToFramePadding();ImGui.TextUnformatted("Preset");ImGui.SameLine();ImGui.SetNextItemWidth(-1);
                    string choice=ChoiceControls.Select("##preset",state.Selected,state.Options);if(choice!=state.Selected)state.Select(choice);
                    ImGui.TableNextColumn();ImGui.AlignTextToFramePadding();ImGui.TextUnformatted(Summary(state));
                    ImGui.TableNextColumn();Buttons(state);
                }
                finally{ImGui.EndTable();}
            }
        }
        finally{ImGui.EndDisabled();}
    }
    private static string Summary(PresetFooterState state)=>state.Changes==0?"No unapplied changes":$"{state.Changes} unapplied changes";
    private static void Row(PresetFooterState state,bool compact)
    {
        ImGui.AlignTextToFramePadding();ImGui.TextUnformatted(Summary(state));ImGui.SameLine();
        float width=ImGui.CalcTextSize("Apply").X+ImGui.CalcTextSize("Discard").X+55*WorkspaceControls.Scale;
        ImGui.SetCursorPosX(Math.Max(ImGui.GetCursorPosX(),ImGui.GetWindowWidth()-width));Buttons(state);
    }
    private static void Buttons(PresetFooterState state)
    {
        ImGui.BeginDisabled(state.Changes==0);
        try{if(Controls.ActionButton("Apply"))state.Apply();ImGui.SameLine();if(Controls.ActionButton("Discard"))state.Discard();}
        finally{ImGui.EndDisabled();}
    }
}
