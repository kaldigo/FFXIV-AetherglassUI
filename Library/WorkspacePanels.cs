using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace AetherglassUI;

/// <summary>Opt-in library/workspace controls. State and application policy belong to the consumer.</summary>
public static partial class WorkspacePanels
{
    public static bool Checkbox(string label,ref bool value)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(3,0)*WorkspaceControls.Scale);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,2*WorkspaceControls.Scale);
        try{return ImGui.Checkbox(label,ref value);}
        finally{ImGui.PopStyleVar(2);}
    }
    public const uint Accent=0xffc9e843;
    internal static float LayoutScale {get;private set;}=1;
    public static Vector2 OwnerOrigin {get;private set;}
    public static Vector2 OwnerSize {get;private set;}
    private static int styleDepth;
    internal static bool Styled=>styleDepth>0;
    public static void PushStyle()
    {
        if(styleDepth==0){LayoutScale=ImGui.GetTextLineHeight()/16f;OwnerOrigin=ImGui.GetWindowPos();OwnerSize=ImGui.GetWindowSize();}
        float s=LayoutScale;styleDepth++;
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding,6*s);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1*s);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(8,4)*s);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding,8*s);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize,6*s);
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(90/255f,105/255f,115/255f,.60f));
        ImGui.PushStyleColor(ImGuiCol.FrameBg,new Vector4(.085f,.108f,.153f,.84f));
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.10f,.125f,.175f,.75f));
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered,new Vector4(.12f,.23f,.25f,1));
        ImGui.PushStyleColor(ImGuiCol.ButtonActive,new Vector4(.13f,.32f,.32f,1));
        ImGui.PushStyleColor(ImGuiCol.CheckMark,new Vector4(.27f,.91f,.79f,1));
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
    public static bool JoinedSwitch(string id,bool second,string firstLabel,string secondLabel,Vector2 size,bool icons=false)
        =>Segmented(id,second?secondLabel:firstLabel,[firstLabel,secondLabel],size,icons)==secondLabel;

    private static string Segmented(string id,string current,IReadOnlyList<string> labels,Vector2 size,bool icons=false)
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
            dl.AddRect(selected,selected+new Vector2(part,size.Y),Accent,radius,ImDrawFlags.None,1.2f*s);
        }
        if(focused>=0 && ImGui.GetIO().NavVisible){var at=p+new Vector2(focused*part+3*s,3*s);dl.AddRect(at,at+new Vector2(part-6*s,size.Y-6*s),0x99b8df6b,Math.Max(0,radius-3*s));}
        for(int i=0;i<labels.Count;i++)
        {
            var text=ImGui.CalcTextSize(labels[i]);float extra=icons?28*s:0;float fit=Math.Min(1,Math.Max(1,part-12*s)/Math.Max(1,text.X+extra));text*=fit;extra*=fit;var at=p+new Vector2(i*part+(part-text.X-extra)/2,(size.Y-text.Y)/2);
            if(icons)Glyph(dl,at+new Vector2(10*s,text.Y/2),21*s*fit,i==0?"hanger":"sliders",0xfff3efea);
            dl.AddText(ImGui.GetFont(),ImGui.GetFontSize()*fit,at+new Vector2(extra,0),0xfff3efea,labels[i]);
        }
        ImGui.PopID();return current;
    }

    public static Vector3 BackdropColor(Vector2 uv)=>new Vector3(23,31,46)+new Vector3(7,3,5)*uv.X+new Vector3(5,5,7)*uv.Y;

    /// <summary>A restrained outline with the heading set into its top edge.</summary>
    public static void Section(string id,string label,Action content,float footer=6,float gap=6)
    {
        float s=WorkspaceControls.Scale;
        ImGui.PushID(id);ImGui.BeginGroup();
        var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.Dummy(new Vector2(0,(label.Length==0?6:18)*s));ImGui.Indent(12*s);
        try{content();}
        finally
        {
            ImGui.Unindent(12*s);ImGui.Dummy(new Vector2(0,footer*s));ImGui.EndGroup();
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
            ImGui.PopID();ImGui.Dummy(new Vector2(0,gap*s));
        }
    }

    /// <summary>Flat form row. An optional apply control precedes the label, never the field.</summary>
    public static void Row(string id,string label,Action drawField,Action? apply=null,float labelFraction=.30f,float fieldWidth=0,bool right=false,float height=30)
    {
        float s=WorkspaceControls.Scale;ImGui.PushID(id);
        try
        {
            if(ImGui.BeginTable("row",2,ImGuiTableFlags.SizingFixedFit))
            {
                try
                {
                    float width=ImGui.GetContentRegionAvail().X;
                    ImGui.TableSetupColumn("label",ImGuiTableColumnFlags.WidthFixed,Math.Min(Math.Max(150*s,width*labelFraction),width*(labelFraction>.5f?.85f:.55f)));
                    ImGui.TableSetupColumn("field",ImGuiTableColumnFlags.WidthStretch);
                    ImGui.TableNextRow(ImGuiTableRowFlags.None,height*s);ImGui.TableNextColumn();
                    ImGui.AlignTextToFramePadding();
                    if(apply!=null){apply();ImGui.SameLine();}
                    ImGui.TextUnformatted(label);ImGui.TableNextColumn();
                    float available=ImGui.GetContentRegionAvail().X-12*s;
                    float field=Math.Max(1,Math.Min((fieldWidth>0?fieldWidth:272)*s,available));
                    if(right)ImGui.SetCursorPosX(ImGui.GetCursorPosX()+Math.Max(0,available-field));
                    ImGui.SetNextItemWidth(field);drawField();
                }
                finally { ImGui.EndTable(); }
                var end=ImGui.GetCursorScreenPos();float rowWidth=ImGui.GetContentRegionAvail().X;
                ImGui.GetWindowDrawList().AddLine(end+new Vector2(0,-3*s),end+new Vector2(Math.Max(0,rowWidth-12*s),-3*s),0x226e6255);
            }
        }
        finally { ImGui.PopID(); }
    }

    public static string Segments(string id,string current,IReadOnlyList<string> options)
        =>Segmented(id,current,options,new Vector2(ImGui.GetContentRegionAvail().X,24*WorkspaceControls.Scale));

    public static string Tabs(string id,string selected,IReadOnlyList<string> labels,float afterSpace=10)
    {
        float s=WorkspaceControls.Scale;var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.PushID(id);ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);ImGui.PushStyleColor(ImGuiCol.Button,Vector4.Zero);
        float part=Math.Min(width/labels.Count,130*s),height=30*s;
        for(int i=0;i<labels.Count;i++){
            if(i>0)ImGui.SameLine(0,0);
            if(ImGui.Button("##tab-"+i,new Vector2(part,height)))selected=labels[i];
            var min=ImGui.GetItemRectMin();var text=ImGui.CalcTextSize(labels[i]);float font=16*s,ratio=font/ImGui.GetFontSize();
            ImGui.GetWindowDrawList().AddText(ImGui.GetFont(),font,min+new Vector2((part-text.X*ratio)/2,(height-text.Y*ratio)/2),labels[i]==selected?0xfff4f3ed:0xffd2ccc5,labels[i]);
            if(labels[i]==selected)ImGui.GetWindowDrawList().AddLine(min+new Vector2(0,height-1*s),min+new Vector2(part,height-1*s),Accent,3*s);
        }
        ImGui.GetWindowDrawList().AddLine(start+new Vector2(0,height),start+new Vector2(width,height),0x65756a5c);
        ImGui.PopStyleColor();ImGui.PopStyleVar();ImGui.PopID();ImGui.Dummy(new Vector2(0,afterSpace*s));return selected;
    }

    public static bool Disclosure(string id,string label,string detail="")
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(8,5)*s);
        ImGui.PushStyleColor(ImGuiCol.Text,Vector4.Zero);
        bool open=ImGui.TreeNodeEx("###"+id,ImGuiTreeNodeFlags.NoTreePushOnOpen|ImGuiTreeNodeFlags.SpanAvailWidth|ImGuiTreeNodeFlags.FramePadding);
        ImGui.PopStyleColor();ImGui.PopStyleVar();var dl=ImGui.GetWindowDrawList();
        var end=new Vector2(p.X+width,ImGui.GetItemRectMax().Y);dl.AddRectFilled(p,end,0x244e443b,6*s);dl.AddRect(p,end,0x756e6255,6*s);
        var c=new Vector2(p.X+20*s,(p.Y+end.Y)/2);
        dl.AddLine(c+(open?new Vector2(-5,-2):new Vector2(-3,-5))*s,c+(open?new Vector2(0,3):new Vector2(2,0))*s,0xffe8e3dc,1.3f*s);dl.AddLine(c+(open?new Vector2(0,3):new Vector2(2,0))*s,c+(open?new Vector2(5,-2):new Vector2(-3,5))*s,0xffe8e3dc,1.3f*s);
        dl.AddText(new Vector2(p.X+40*s,(p.Y+end.Y-ImGui.GetTextLineHeight())/2),0xffeee8df,label);
        if(width>470*s && detail.Length>0){dl.AddText(p+new Vector2(210,8)*s,0xffb5aea5,detail);var at=new Vector2(end.X-20*s,c.Y);dl.AddLine(at+new Vector2(-5,-2)*s,at+new Vector2(0,3)*s,0xffe8e3dc,1.3f*s);dl.AddLine(at+new Vector2(0,3)*s,at+new Vector2(5,-2)*s,0xffe8e3dc,1.3f*s);}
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

    public static bool ItemCard(string id,string name,string source,string metadata,string status,Picture? icon,bool selected,bool configurable=false)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        bool clicked=ImGui.InvisibleButton(id,new Vector2(width,66*s));var dl=ImGui.GetWindowDrawList();
        dl.AddRectFilled(p,p+new Vector2(width,66*s),selected?0xa6535420u:0x303f3833u,6*s);
        dl.AddRect(p,p+new Vector2(width,66*s),selected?Accent:0x756c6053u,6*s,ImDrawFlags.None,selected?1.3f*s:1*s);
        icon?.Paint(p+new Vector2(8,6)*s,p+new Vector2(62,60)*s);
        float badge=ImGui.CalcTextSize(status).X+32*s,metaX=Math.Max(100*s,width*.64f);
        float nameRight=width>470*s?metaX-8*s:width-badge-8*s;
        dl.PushClipRect(p+new Vector2(72*s,0),p+new Vector2(Math.Max(100*s,nameRight),66*s),true);
        dl.AddText(ImGui.GetFont(),17*s,p+new Vector2(76,9)*s,0xfff4f0ea,name);
        dl.AddText(ImGui.GetFont(),13*s,p+new Vector2(76,36)*s,0xffc4bbb1,source);dl.PopClipRect();
        var parts=metadata.Split("   ",StringSplitOptions.None);
        if(width>470*s){
            if(configurable)Glyph(dl,p+new Vector2(metaX+8*s,17*s),14*s,"settings",0xffddd8cf);
            string level=parts.Skip(1).FirstOrDefault()??"";
            dl.AddText(ImGui.GetFont(),11*s,p+new Vector2(metaX+23*s,10*s),0xffd0ccc1,level);
            float x=p.X+metaX;dl.PushClipRect(new(x,p.Y),new(p.X+width-badge-10*s,p.Y+66*s),true);
            foreach(var job in (parts.FirstOrDefault()??"").Split(" / ",StringSplitOptions.RemoveEmptyEntries)){
                float font=10*s,w=ImGui.CalcTextSize(job).X*font/ImGui.GetFontSize()+8*s;
                var at=new Vector2(x,p.Y+36*s);dl.AddRectFilled(at,at+new Vector2(w,17*s),0x554b4034,3*s);dl.AddRect(at,at+new Vector2(w,17*s),0x656e6255,3*s);
                dl.AddText(ImGui.GetFont(),font,at+new Vector2(4,1)*s,0xffe3ddd5,job);x+=w+4*s;
            }dl.PopClipRect();
        }
        var badgePos=p+new Vector2(width-badge-10*s,20*s);uint ink=status=="Missing"?0xff8c8defu:status=="Owned"?0xffc5dca6u:0xff8bcce4u;
        dl.AddRectFilled(badgePos,badgePos+new Vector2(badge,25*s),0x28302c20,4*s);dl.AddRect(badgePos,badgePos+new Vector2(badge,25*s),ink&0x88ffffff,4*s);
        if(status=="Owned")Check(dl,badgePos+new Vector2(12,12)*s,ink,s);
        dl.AddText(badgePos+new Vector2(status=="Owned"?24:10,4)*s,ink,status);
        if(ImGui.IsItemHovered())ImGui.SetTooltip(name+"\n"+source+"\n"+metadata+"\n"+status);
        return clicked;
    }

    public static void CameraToolbar(string id,Action<float,float> adjust,Action reset)
    {
        float s=WorkspaceControls.Scale,width=188*s,height=32*s;var p=ImGui.GetCursorScreenPos();
        p.X+=Math.Max(0,(ImGui.GetContentRegionAvail().X-width)/2);ImGui.SetCursorScreenPos(p);
        ImGui.PushID(id);ImGui.BeginGroup();var dl=ImGui.GetWindowDrawList();dl.AddRectFilled(p,p+new Vector2(width,height),0xb0211b16,height/2);dl.AddRect(p,p+new Vector2(width,height),0x75756a5c,height/2);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);ImGui.PushStyleColor(ImGuiCol.Button,Vector4.Zero);
        for(int i=0;i<4;i++){
            if(i>0)ImGui.SameLine(0,0);
            bool clicked=ImGui.Button("##camera-"+i,new Vector2(width/4,height));var centre=(ImGui.GetItemRectMin()+ImGui.GetItemRectMax())/2;
            Glyph(dl,centre,18*s,new[]{"rotate-left","rotate-right","zoom-out","zoom-in"}[i],0xffe6e1da);
            if(clicked)adjust(i<2?(i==0?-30:30):0,i>=2?(i==2?1:-1):0);
            if(ImGui.IsItemHovered())ImGui.SetTooltip(new[]{"Rotate left","Rotate right","Zoom out","Zoom in"}[i]+". Right-click for camera reset.");
        }
        dl.AddLine(p+new Vector2(width/2,7*s),p+new Vector2(width/2,height-7*s),0x75756a5c);
        ImGui.PopStyleColor();ImGui.PopStyleVar();ImGui.EndGroup();
        if(ImGui.BeginPopupContextItem("camera-actions")){if(ImGui.MenuItem("Reset camera"))reset();ImGui.EndPopup();}ImGui.PopID();
    }

    public static bool PrimaryButton(string label,Vector2 size=default)
    {
        ImGui.PushStyleColor(ImGuiCol.Button,new Vector4(.12f,.31f,.31f,1));
        ImGui.PushStyleColor(ImGuiCol.Border,new Vector4(.27f,.91f,.79f,1));
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,1);
        try{return ImGui.Button(label,size);}
        finally{ImGui.PopStyleVar();ImGui.PopStyleColor(2);}
    }

    public static void Footer(string id,float height,Action content,Action actions,float fontScale=1)
    {
        ImGui.PushID(id);
        try
        {
            bool visible=ImGui.BeginChild("content",new Vector2(0,Math.Max(1,ImGui.GetContentRegionAvail().Y-height*WorkspaceControls.Scale)),false);
            try { if(visible){ImGui.SetWindowFontScale(fontScale);content();} }
            finally { ImGui.EndChild(); }
            ImGui.Separator();ImGui.Spacing();actions();
        }
        finally{ImGui.PopID();}
    }
}
