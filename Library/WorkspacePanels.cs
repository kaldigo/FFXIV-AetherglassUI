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
    public const uint Accent=0xffb8df6b;
    private static int styleDepth;
    internal static bool Styled=>styleDepth>0;
    public static void PushStyle()
    {
        float s=WorkspaceControls.Scale;styleDepth++;
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,6*s);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1*s);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(10,6)*s);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding,8*s);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize,6*s);
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(90/255f,105/255f,115/255f,.60f));
        ImGui.PushStyleColor(ImGuiCol.FrameBg,new Vector4(20/255f,27/255f,39/255f,1));
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(22/255f,29/255f,40/255f,.90f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered,new Vector4(.12f,.23f,.25f,1));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive,new Vector4(.13f,.32f,.32f,1));
        ImGui.PushStyleColor(ImGuiCol.CheckMark,new Vector4(.42f,.87f,.72f,1));
        ImGui.PushStyleColor(ImGuiCol.FrameBgHovered,new Vector4(.12f,.23f,.25f,1));
        ImGui.PushStyleColor(ImGuiCol.FrameBgActive,new Vector4(.13f,.32f,.32f,1));
        ImGui.PushStyleColor(ImGuiCol.Header,new Vector4(.10f,.30f,.30f,.8f));
        ImGui.PushStyleColor(ImGuiCol.HeaderHovered,new Vector4(.13f,.35f,.35f,.9f));
        ImGui.PushStyleColor(ImGuiCol.HeaderActive,new Vector4(.13f,.35f,.35f,1));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrab,new Vector4(.30f,.37f,.43f,.65f));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabHovered,new Vector4(.40f,.50f,.55f,.85f));
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabActive,new Vector4(.42f,.70f,.66f,1));
    }
    public static void PopStyle(){ImGui.PopStyleColor(14);ImGui.PopStyleVar(5);styleDepth--;}

    public static bool ModeSwitch(string id,bool second,string firstLabel,string secondLabel)
        =>JoinedSwitch(id,second,firstLabel,secondLabel,new Vector2(ImGui.GetContentRegionAvail().X,36*WorkspaceControls.Scale));

    /// <summary>A joined control. Hover, selection and keyboard focus remain distinct.</summary>
    public static bool JoinedSwitch(string id,bool second,string firstLabel,string secondLabel,Vector2 size)
        =>Segmented(id,second?secondLabel:firstLabel,[firstLabel,secondLabel],size)==secondLabel;

    private static string Segmented(string id,string current,IReadOnlyList<string> labels,Vector2 size)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();
        float part=size.X/labels.Count;int focused=-1,hovered=-1;
        ImGui.PushID(id);ImGui.BeginGroup();
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing,Vector2.Zero);
        ImGui.PushStyleColor(ImGuiCol.Button,Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered,Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.ButtonActive,Vector4.Zero);
        for(int i=0;i<labels.Count;i++)
        {
            if(i>0)ImGui.SameLine(0,0);
            if(ImGui.Button("##part-"+i,new Vector2(part,size.Y)))current=labels[i];
            if(ImGui.IsItemHovered())hovered=i;
            if(ImGui.IsItemFocused())focused=i;
        }
        ImGui.PopStyleColor(3);ImGui.PopStyleVar(2);ImGui.EndGroup();
        var dl=ImGui.GetWindowDrawList();float radius=6*s;
        dl.AddRectFilled(p,p+size,0x601c1711,radius);
        dl.AddRect(p,p+size,0x9973695a,radius,ImDrawFlags.None,1*s);
        for(int i=1;i<labels.Count;i++)dl.AddLine(p+new Vector2(part*i,1*s),p+new Vector2(part*i,size.Y-1*s),0x5573695a,1*s);
        if(hovered>=0){var at=p+new Vector2(hovered*part,0);dl.AddRectFilled(at,at+new Vector2(part,size.Y),0x1258b4b0,radius);}
        for(int i=0;i<labels.Count;i++)if(labels[i]==current){
            var selected=p+new Vector2(i*part,0);
            dl.AddRectFilled(selected,selected+new Vector2(part,size.Y),0xdd50501e,radius);
            dl.AddRect(selected,selected+new Vector2(part,size.Y),0xffb8df6b,radius,ImDrawFlags.None,1.2f*s);
        }
        if(focused>=0 && ImGui.GetIO().NavVisible){var at=p+new Vector2(focused*part+3*s,3*s);dl.AddRect(at,at+new Vector2(part-6*s,size.Y-6*s),0x99b8df6b,Math.Max(0,radius-3*s));}
        for(int i=0;i<labels.Count;i++)
        {
            var text=ImGui.CalcTextSize(labels[i]);float fit=Math.Min(1,Math.Max(1,part-12*s)/Math.Max(1,text.X));text*=fit;
            dl.AddText(ImGui.GetFont(),ImGui.GetFontSize()*fit,p+new Vector2(i*part+(part-text.X)/2,(size.Y-text.Y)/2),0xfff3efea,labels[i]);
        }
        ImGui.PopID();return current;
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
            ImGui.TableSetupColumn("label",ImGuiTableColumnFlags.WidthFixed,Math.Min(Math.Max(150*s,width*labelFraction),width*.55f));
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
        =>Segmented(id,current,options,new Vector2(ImGui.GetContentRegionAvail().X,32*WorkspaceControls.Scale));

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

    public static bool SelectButton(string id,string label,Vector2 size=default,bool open=false)
    {
        float s=WorkspaceControls.Scale;
        if(size.X<=0)size.X=ImGui.GetContentRegionAvail().X;
        if(size.Y<=0)size.Y=ImGui.GetFrameHeight();
        ImGui.PushStyleColor(ImGuiCol.Button,ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);
        bool clicked=ImGui.Button("###"+id,size);ImGui.PopStyleColor();
        var min=ImGui.GetItemRectMin();var max=ImGui.GetItemRectMax();var dl=ImGui.GetWindowDrawList();uint ink=ImGui.GetColorU32(ImGuiCol.Text);
        dl.PushClipRect(min+new Vector2(8*s,0),max-new Vector2(30*s,0),true);
        dl.AddText(new Vector2(min.X+10*s,(min.Y+max.Y-ImGui.GetTextLineHeight())/2),ink,label);dl.PopClipRect();
        var c=new Vector2(max.X-16*s,(min.Y+max.Y)/2);float y=open?-2:2;
        dl.AddLine(c+new Vector2(-4,-y)*s,c+new Vector2(0,y)*s,ink,1.3f*s);
        dl.AddLine(c+new Vector2(0,y)*s,c+new Vector2(4,-y)*s,ink,1.3f*s);
        if(open)dl.AddRect(min,max,Accent,6*s);
        if(ImGui.IsItemHovered() && ImGui.CalcTextSize(label).X>size.X-40*s)ImGui.SetTooltip(label);
        return clicked;
    }

    public static void Chip(string label,float maxWidth=0)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();var text=ImGui.CalcTextSize(label);
        var size=new Vector2(Math.Min(text.X+14*s,Math.Max(1,maxWidth>0?maxWidth:ImGui.GetContentRegionAvail().X)),text.Y+6*s);
        var dl=ImGui.GetWindowDrawList();
        dl.AddRectFilled(p,p+size,0x553d4631,5*s);dl.AddRect(p,p+size,0x706d8a78,5*s);
        dl.PushClipRect(p,p+size,true);dl.AddText(p+new Vector2(7,3)*s,0xffd4e1d9,label);dl.PopClipRect();ImGui.Dummy(size);
        if(ImGui.IsItemHovered() && text.X+14*s>size.X)ImGui.SetTooltip(label);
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
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.12f,.31f,.31f,1));
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(.42f,.87f,.72f,1));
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
