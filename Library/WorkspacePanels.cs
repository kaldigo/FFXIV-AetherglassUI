using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

/// <summary>Opt-in library/workspace controls. State and application policy belong to the consumer.</summary>
public static class WorkspacePanels
{
    public static bool Checkbox(string label,ref bool value)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(4,2)*WorkspaceControls.Scale);
        try{return ImGui.Checkbox(label,ref value);}
        finally{ImGui.PopStyleVar();}
    }
    public static bool ModeSwitch(string id,bool second,string firstLabel,string secondLabel)
    {
        ImGui.PushID(id);
        try
        {
            float width=(ImGui.GetContentRegionAvail().X-ImGui.GetStyle().ItemSpacing.X)/2;
            foreach(var (label,value) in new[]{(firstLabel,false),(secondLabel,true)})
            {
                if(value)ImGui.SameLine();
                ImGui.PushStyleColor(ImGuiCol.Button,second==value?new Vector4(.12f,.40f,.39f,1):new Vector4(.10f,.14f,.20f,1));
                if(ImGui.Button(label,new Vector2(Math.Max(1,width),34*WorkspaceControls.Scale)))second=value;
                ImGui.PopStyleColor();
            }
            return second;
        }
        finally{ImGui.PopID();}
    }

    public static void Section(string id,string label,Action content)
    {
        float s=WorkspaceControls.Scale;
        ImGui.PushID(id);ImGui.BeginGroup();
        var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.Dummy(new Vector2(0,8*s));ImGui.Indent(12*s);
        ImGui.TextUnformatted(label);ImGui.Spacing();ImGui.Separator();ImGui.Spacing();
        try{content();}
        finally
        {
            ImGui.Unindent(12*s);ImGui.Dummy(new Vector2(0,8*s));ImGui.EndGroup();
            var end=ImGui.GetItemRectMax();
            ImGui.GetWindowDrawList().AddRect(start,new Vector2(start.X+width,end.Y),0x507b7165,6*s);
            ImGui.PopID();ImGui.Spacing();
        }
    }

    public static bool PrimaryButton(string label,Vector2 size=default)
    {
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.08f,.34f,.33f,1));
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(.25f,.80f,.73f,1));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1);
        try{return ImGui.Button(label,size);}
        finally{ImGui.PopStyleVar();ImGui.PopStyleColor(2);}
    }

    public static void Footer(string id,float height,Action content,Action actions)
    {
        ImGui.PushID(id);
        try
        {
            if(ImGui.BeginChild("content",new Vector2(0,Math.Max(1,ImGui.GetContentRegionAvail().Y-height*WorkspaceControls.Scale)),false))content();
            ImGui.EndChild();ImGui.Separator();ImGui.Spacing();actions();
        }
        finally{ImGui.PopID();}
    }
}
