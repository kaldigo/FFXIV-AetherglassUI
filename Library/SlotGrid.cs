using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

public sealed record SlotCell(string Id,string Label,int Number,string Source="")
{
    public bool Emphasized { get; init; }
    public bool Overridden { get; init; }
    public Picture? Image { get; init; }
}

/// <summary>A source-aware selectable slot surface. Consumers supply resolution and action identity.</summary>
public static class SlotGrid
{
    public static string? Draw(string id,IReadOnlyList<SlotCell> slots,string? selected,int preferredColumns=12,float minimumCell=32)
    {
        if(preferredColumns<1||minimumCell<=0)throw new ArgumentOutOfRangeException(nameof(preferredColumns));
        ImGui.PushID(id);
        try
        {
            float scale=WorkspaceControls.Scale,width=ImGui.GetContentRegionAvail().X,gap=4*scale;
            int columns=Math.Clamp((int)((width+gap)/(minimumCell*scale+gap)),1,preferredColumns);
            while(columns>1&&preferredColumns%columns!=0)columns--;
            float cell=Math.Max(1,(width-gap*(columns-1))/columns);
            for(int i=0;i<slots.Count;i++)
            {
                var slot=slots[i];if(i%columns!=0)ImGui.SameLine(0,gap);
                var pos=ImGui.GetCursorScreenPos();
                if(slot.Emphasized)ImGui.PushStyleColor(ImGuiCol.Button,0x40a4aa48);
                if(slot.Id==selected)ImGui.PushStyleColor(ImGuiCol.Border,WorkspaceControls.Accent);
                bool clicked;
                try{clicked=ImGui.Button("###"+slot.Id,new Vector2(cell,40*scale));}
                finally{ImGui.PopStyleColor((slot.Emphasized?1:0)+(slot.Id==selected?1:0));}
                if(clicked)selected=slot.Id;
                var draw=ImGui.GetWindowDrawList();
                if(slot.Image is {} picture)picture.Paint(pos+new Vector2(2*scale),pos+new Vector2(cell-2*scale,38*scale));
                else
                {
                    string label=slot.Label.Length==0?slot.Number.ToString():slot.Label;
                    float fit=Math.Min(1,(cell-6*scale)/Math.Max(1,ImGui.CalcTextSize(label).X));
                    if(fit<.7f)
                    {
                        fit=.7f;
                        while(label.Length>1&&ImGui.CalcTextSize(label).X*fit>cell-6*scale)label=label[..^1];
                    }
                    draw.AddText(ImGui.GetFont(),ImGui.GetFontSize()*fit,pos+new Vector2((cell-ImGui.CalcTextSize(label).X*fit)/2,12*scale),0xffefefef,label);
                }
                if(slot.Overridden)draw.AddCircleFilled(pos+new Vector2(cell-5*scale,5*scale),3*scale,0xffe397c1);
                if(Controls.HintRequested())ImGui.SetTooltip($"Slot {slot.Number} · {(slot.Label.Length==0?"Empty":slot.Label)}\n{slot.Source}");
            }
            return selected;
        }
        finally { ImGui.PopID(); }
    }
}
