using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

public enum CompactPaneLayout { Stack, Tabs }

/// <summary>A constrained, resizable editor/preview pair. Widths and heights are logical units.</summary>
public sealed class SplitWorkspace
{
    public float PrimaryMinimum { get; set; } = 360;
    public float SecondaryMinimum { get; set; } = 300;
    public float PreferredPrimaryFraction { get; set; } = .55f;
    public float Height { get; set; } = 420;
    public CompactPaneLayout CompactLayout { get; set; } = CompactPaneLayout.Stack;
    public string SelectedPane { get; set; } = "Editor";
    public bool IsStacked { get; private set; }
    private float? primaryWidth;
    private readonly Dictionary<string,float> paneScroll=[];
    public bool Fits(float width) => width>=PrimaryMinimum+SecondaryMinimum+12;
    public void Draw(string id,string primaryLabel,Action primary,string secondaryLabel,Action secondary)
    {
        ImGui.PushID(id);
        try
        {
            float scale=WorkspaceControls.Scale,width=ImGui.GetContentRegionAvail().X;
            IsStacked=!Fits(width/scale);
            if(IsStacked)
            {
                if(CompactLayout==CompactPaneLayout.Tabs)
                {
                    if(SelectedPane!=primaryLabel&&SelectedPane!=secondaryLabel)SelectedPane=primaryLabel;
                    string previous=SelectedPane;
                    paneScroll[previous]=ImGui.GetScrollY();
                    SelectedPane=PageControls.Segmented("pane",SelectedPane,primaryLabel,secondaryLabel);
                    if(SelectedPane!=previous)ImGui.SetScrollY(paneScroll.GetValueOrDefault(SelectedPane));
                    if(SelectedPane==primaryLabel)primary();else secondary();
                }
                else {primary();ImGui.Dummy(new Vector2(0,12*scale));secondary();}
                return;
            }
            float left=Math.Clamp(primaryWidth??width/scale*PreferredPrimaryFraction,PrimaryMinimum,width/scale-SecondaryMinimum-12)*scale;
            float height=Math.Max(80,Height)*scale;
            var origin=ImGui.GetCursorScreenPos();
            Pane("primary",new Vector2(left,height),primary);
            ImGui.SameLine(0,0);
            ImGui.InvisibleButton("divider",new Vector2(12*scale,height));
            var a=ImGui.GetItemRectMin();
            if(ImGui.IsItemActive())primaryWidth=Math.Clamp((left+ImGui.GetIO().MouseDelta.X)/scale,PrimaryMinimum,width/scale-SecondaryMinimum-12);
            if(ImGui.IsItemHovered()||ImGui.IsItemActive())ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeEw);
            ImGui.GetWindowDrawList().AddLine(a+new Vector2(6,0)*scale,a+new Vector2(6*scale,height),0x405a5550);
            ImGui.SameLine(0,0);Pane("secondary",new Vector2(Math.Max(1,width-left-12*scale),height),secondary);
            ImGui.SetCursorScreenPos(origin+new Vector2(0,height));ImGui.Dummy(Vector2.Zero);
        }
        finally { ImGui.PopID(); }
    }
    private static void Pane(string id,Vector2 size,Action draw)
    {
        bool visible=ImGui.BeginChild(id,size,false);
        try{if(visible)draw();}finally{ImGui.EndChild();}
    }
}
