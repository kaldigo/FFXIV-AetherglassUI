using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

/// <summary>Opt-in library/workspace controls. State and application policy belong to the consumer.</summary>
public static class WorkspacePanels
{
    public static bool Checkbox(string label,ref bool value)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(3,0)*WorkspaceControls.Scale);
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

    public static Vector3 BackdropColor(Vector2 uv)=>Vector3.Lerp(new(25,32,46),new(31,37,52),uv.Y);

    /// <summary>A restrained outline with the heading set into its top edge.</summary>
    public static void Section(string id,string label,Action content)
    {
        float s=WorkspaceControls.Scale;
        ImGui.PushID(id);ImGui.BeginGroup();
        var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.Dummy(new Vector2(0,(label.Length==0?6:18)*s));ImGui.Indent(12*s);
        try{content();}
        finally
        {
            ImGui.Unindent(12*s);ImGui.Dummy(new Vector2(0,6*s));ImGui.EndGroup();
            var end=ImGui.GetItemRectMax();var dl=ImGui.GetWindowDrawList();
            float y=start.Y+(label.Length==0?0:7*s),caption=ImGui.CalcTextSize(label).X*1.12f;
            uint border=0x656e6255;
            dl.AddRect(new(start.X,y),new(start.X+width,end.Y),border,6*s);
            if(label.Length>0){
            var uv=Vector2.Clamp((start-ImGui.GetMainViewport().WorkPos)/ImGui.GetMainViewport().WorkSize,Vector2.Zero,Vector2.One);
            var bg=BackdropColor(uv);uint fill=0xff000000u|(uint)bg.X|((uint)bg.Y<<8)|((uint)bg.Z<<16);
            dl.AddRectFilled(start+new Vector2(10*s,-2*s),start+new Vector2(22*s+caption,18*s),fill);
            dl.AddText(ImGui.GetFont(),ImGui.GetFontSize()*1.12f,start+new Vector2(16*s,-2*s),0xffe8e3dc,label);
            }
            ImGui.PopID();ImGui.Dummy(new Vector2(0,6*s));
        }
    }

    /// <summary>Flat form row. An optional apply control precedes the label, never the field.</summary>
    public static void Row(string id,string label,Action field,Action? apply=null,float labelFraction=.32f)
    {
        float s=WorkspaceControls.Scale;ImGui.PushID(id);
        if(ImGui.BeginTable("row",2,ImGuiTableFlags.SizingFixedFit))
        {
            float width=ImGui.GetContentRegionAvail().X;
            ImGui.TableSetupColumn("label",ImGuiTableColumnFlags.WidthFixed,Math.Max(150*s,width*labelFraction));
            ImGui.TableSetupColumn("field",ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableNextRow(ImGuiTableRowFlags.None,42*s);ImGui.TableNextColumn();
            ImGui.AlignTextToFramePadding();
            if(apply!=null){apply();ImGui.SameLine();}
            ImGui.TextUnformatted(label);ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(Math.Max(1,Math.Min(320*s,ImGui.GetContentRegionAvail().X-12*s)));field();ImGui.EndTable();
            var end=ImGui.GetCursorScreenPos();float rowWidth=ImGui.GetContentRegionAvail().X;
            ImGui.GetWindowDrawList().AddLine(end+new Vector2(0,-3*s),end+new Vector2(Math.Max(0,rowWidth-12*s),-3*s),0x226e6255);
        }
        ImGui.PopID();
    }

    public static string Segments(string id,string current,IReadOnlyList<string> options)
    {
        ImGui.PushID(id);float s=WorkspaceControls.Scale;
        float width=ImGui.GetContentRegionAvail().X/options.Count;
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,new Vector2(0,4*s));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,3*s);
        foreach(var option in options)
        {
            if(option!=options[0])ImGui.SameLine();
            ImGui.PushStyleColor(ImGuiCol.Button,option==current?new Vector4(.13f,.35f,.36f,1):new Vector4(.08f,.11f,.16f,.65f));
            if(ImGui.Button(option,new Vector2(width,32*s)))current=option;
            ImGui.PopStyleColor();
        }
        ImGui.PopStyleVar(2);ImGui.PopID();return current;
    }

    public static string Tabs(string id,string selected,IReadOnlyList<string> labels)
    {
        ImGui.PushID(id);ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,0);float s=WorkspaceControls.Scale;var start=ImGui.GetCursorScreenPos();
        float width=ImGui.GetContentRegionAvail().X;
        float used=0;
        foreach(var label in labels)
        {
            float tabWidth=ImGui.CalcTextSize(label).X+20*s;
            if(used>0 && used+6*s+tabWidth<=width){ImGui.SameLine(0,6*s);used+=6*s;}else used=0;
            used+=tabWidth;
            ImGui.PushStyleColor(ImGuiCol.Button,Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.Text,label==selected?new Vector4(.45f,.91f,.84f,1):new Vector4(.74f,.77f,.81f,1));
            if(ImGui.Button(label,new Vector2(ImGui.CalcTextSize(label).X+20*s,37*s)))selected=label;
            if(label==selected)ImGui.GetWindowDrawList().AddLine(ImGui.GetItemRectMin()+new Vector2(0,36*s),ImGui.GetItemRectMax(),0xffb8df6b,2*s);
            ImGui.PopStyleColor(2);
        }
        ImGui.GetWindowDrawList().AddLine(start+new Vector2(0,37*s),start+new Vector2(width,37*s),0x506e6255);
        ImGui.PopStyleVar(2);ImGui.PopID();ImGui.Spacing();return selected;
    }

    public static bool Disclosure(string id,string label,string detail="")
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(10,6)*s);
        bool open=ImGui.TreeNodeEx(label+"###"+id,ImGuiTreeNodeFlags.NoTreePushOnOpen|ImGuiTreeNodeFlags.SpanAvailWidth|ImGuiTreeNodeFlags.FramePadding);
        ImGui.PopStyleVar();var dl=ImGui.GetWindowDrawList();
        dl.AddRect(p,new Vector2(p.X+width,ImGui.GetItemRectMax().Y),0x556e6255,5*s);
        if(width>470*s && detail.Length>0)dl.AddText(p+new Vector2(180,6)*s,0xffb5aea5,detail);
        return open;
    }

    public static void Chip(string label)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();var size=ImGui.CalcTextSize(label)+new Vector2(14,6)*s;
        ImGui.GetWindowDrawList().AddRectFilled(p,p+size,0x553d4631,3*s);
        ImGui.GetWindowDrawList().AddRect(p,p+size,0x706d8a78,3*s);
        ImGui.GetWindowDrawList().AddText(p+new Vector2(7,3)*s,0xffd4e1d9,label);ImGui.Dummy(size);
    }

    public static bool ItemCard(string id,string name,string source,string metadata,string status,Picture? icon,bool selected)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        bool clicked=ImGui.InvisibleButton(id,new Vector2(width,80*s));var dl=ImGui.GetWindowDrawList();
        dl.AddRectFilled(p,p+new Vector2(width,80*s),selected?0x753d4b36u:0x3814100du,5*s);
        dl.AddRect(p,p+new Vector2(width,80*s),selected?0xffabb95eu:0x655e5548u,5*s);
        icon?.Paint(p+new Vector2(10,12)*s,p+new Vector2(62,64)*s);
        float badge=ImGui.CalcTextSize(status).X+16*s;
        dl.PushClipRect(p+new Vector2(72,0)*s,p+new Vector2(Math.Max(80*s,width-badge-12*s),80*s),true);
        dl.AddText(p+new Vector2(74,8)*s,0xffefede8,name);
        dl.AddText(p+new Vector2(74,30)*s,0xffafa79d,source);
        float chipX=p.X+74*s;
        foreach(var part in metadata.Split("   ",StringSplitOptions.RemoveEmptyEntries).SelectMany(v=>v.Split(" / ",StringSplitOptions.RemoveEmptyEntries)))
        {
            var textSize=ImGui.CalcTextSize(part);var at=new Vector2(chipX,p.Y+53*s);
            dl.AddRectFilled(at,at+textSize+new Vector2(8,2)*s,0x554d4135,3*s);
            dl.AddRect(at,at+textSize+new Vector2(8,2)*s,0x505e6c69,3*s);
            dl.AddText(at+new Vector2(4,1)*s,0xffc4cbb7,part);chipX+=textSize.X+12*s;
        }
        dl.PopClipRect();
        var badgePos=p+new Vector2(width-badge-8*s,29*s);
        dl.AddRectFilled(badgePos,badgePos+new Vector2(badge,24*s),status=="Missing"?0x553333aau:0x554e7742u,4*s);
        dl.AddText(badgePos+new Vector2(8,3)*s,status=="Missing"?0xff9999efu:0xffc2d99bu,status);
        if(ImGui.IsItemHovered())ImGui.SetTooltip(name+"\n"+source+"\n"+metadata+"\n"+status);
        return clicked;
    }

    /// <summary>Camera actions only; consumers retain the renderer and its camera state.</summary>
    public static void CameraToolbar(string id,Action<float,float> adjust,Action reset)
    {
        float s=WorkspaceControls.Scale;ImGui.PushID(id);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.08f,.11f,.16f,.65f));
        for(int i=0;i<5;i++)
        {
            if(i>0)ImGui.SameLine(0,2*s);
            bool clicked=ImGui.Button("###camera-"+i,new Vector2(34,30)*s);
            var p=(ImGui.GetItemRectMin()+ImGui.GetItemRectMax())/2;var dl=ImGui.GetWindowDrawList();uint ink=0xffe6e1da;
            if(i is 2 or 3)
            {
                dl.AddCircle(p-new Vector2(2,2)*s,6*s,ink,20,1.4f*s);
                dl.AddLine(p+new Vector2(3,3)*s,p+new Vector2(8,8)*s,ink,1.4f*s);
                dl.AddLine(p-new Vector2(5,2)*s,p+new Vector2(1,-2)*s,ink,1.2f*s);
                if(i==3)dl.AddLine(p-new Vector2(2,5)*s,p+new Vector2(-2,1)*s,ink,1.2f*s);
            }
            else
            {
                float dir=i==1?1:-1;
                for(int j=0;j<16;j++){
                    float a=(.2f+j*.32f)*dir,b=(.2f+(j+1)*.32f)*dir;
                    dl.AddLine(p+new Vector2(MathF.Cos(a),MathF.Sin(a))*7*s,p+new Vector2(MathF.Cos(b),MathF.Sin(b))*7*s,ink,1.4f*s);
                }
                dl.AddLine(p+new Vector2(7,-2*dir)*s,p+new Vector2(7,4*dir)*s,ink,1.4f*s);
                dl.AddLine(p+new Vector2(7,4*dir)*s,p+new Vector2(2,2*dir)*s,ink,1.4f*s);
            }
            if(clicked){if(i==4)reset();else adjust(i<2?(i==0?-30:30):0,i>=2?(i==2?1:-1):0);}
            if(ImGui.IsItemHovered())ImGui.SetTooltip(new[]{"Rotate left","Rotate right","Zoom out","Zoom in","Reset camera"}[i]);
        }
        ImGui.PopStyleColor();ImGui.PopStyleVar();ImGui.PopID();
    }

    public static bool PrimaryButton(string label,Vector2 size=default)
    {
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.08f,.34f,.33f,1));
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(.25f,.80f,.73f,1));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1);
        try{return ImGui.Button(label,size);}
        finally{ImGui.PopStyleVar();ImGui.PopStyleColor(2);}
    }

    public static void Footer(string id,float height,Action content,Action actions,float fontScale=1)
    {
        ImGui.PushID(id);
        try
        {
            if(ImGui.BeginChild("content",new Vector2(0,Math.Max(1,ImGui.GetContentRegionAvail().Y-height*WorkspaceControls.Scale)),false)){ImGui.SetWindowFontScale(fontScale);content();}
            ImGui.EndChild();ImGui.Separator();ImGui.Spacing();actions();
        }
        finally{ImGui.PopID();}
    }
}
