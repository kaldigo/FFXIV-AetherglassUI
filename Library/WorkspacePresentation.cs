using System.Numerics;
using Dalamud.Bindings.ImGui;
namespace AetherglassUI;

public static partial class WorkspacePanels
{
    public static void Check(ImDrawListPtr dl,Vector2 c,uint ink,float s){dl.AddLine(c+new Vector2(-5,0)*s,c+new Vector2(-1,4)*s,ink,1.6f*s);dl.AddLine(c+new Vector2(-1,4)*s,c+new Vector2(6,-5)*s,ink,1.6f*s);}
    public static void Glyph(ImDrawListPtr dl,Vector2 c,float size,string kind,uint ink)
    {
        float s=size/20;void L(float x,float y,float a,float b)=>dl.AddLine(c+new Vector2(x,y)*s,c+new Vector2(a,b)*s,ink,1.3f*s);
        switch(kind){
            case "plus":L(-7,0,7,0);L(0,-7,0,7);break;
            case "folder":L(-9,-6,-3,-6);L(-3,-6,0,-3);L(0,-3,9,-3);L(9,-3,9,7);L(9,7,-9,7);L(-9,7,-9,-6);break;
            case "import":L(0,-9,0,3);L(-4,-1,0,3);L(0,3,4,-1);L(-8,1,-8,8);L(-8,8,8,8);L(8,8,8,1);break;
            case "search":case "zoom-in":case "zoom-out":dl.AddCircle(c-new Vector2(2)*s,6*s,ink,24,1.3f*s);L(3,3,9,9);if(kind!="search")L(-5,-2,1,-2);if(kind=="zoom-in")L(-2,-5,-2,1);break;
            case "settings":dl.AddCircle(c,5*s,ink,20,1.3f*s);dl.AddCircle(c,2*s,ink,16,1.3f*s);for(int i=0;i<8;i++){var d=new Vector2(MathF.Cos(i*MathF.PI/4),MathF.Sin(i*MathF.PI/4));dl.AddLine(c+d*6*s,c+d*9*s,ink,2*s);}break;
            case "sliders":for(int i=0;i<3;i++){float y=-6+i*6;L(-9,y,9,y);dl.AddCircle(c+new Vector2(i==1?4:-3,y)*s,2.1f*s,ink,16,1.3f*s);}break;
            case "hanger":L(-2,-6,0,-9);L(0,-9,3,-7);L(3,-7,0,-3);L(0,-3,-10,6);L(-10,6,10,6);L(10,6,0,-3);break;
            case "pin":dl.AddCircle(c-new Vector2(0,3)*s,5*s,ink,20,1.3f*s);L(-4,0,0,9);L(0,9,4,0);dl.AddCircle(c-new Vector2(0,3)*s,1.4f*s,ink,16,1*s);break;
            case "info":dl.AddCircle(c,8*s,ink,24,1.2f*s);L(0,-1,0,5);dl.AddCircleFilled(c+new Vector2(0,-4)*s,1*s,ink);break;
            case "female":dl.AddCircle(c-new Vector2(0,3)*s,5*s,ink,20,1.3f*s);L(0,2,0,10);L(-4,6,4,6);break;
            case "male":dl.AddCircle(c+new Vector2(-2,2)*s,5*s,ink,20,1.3f*s);L(2,-2,8,-8);L(3,-8,8,-8);L(8,-8,8,-3);break;
            case "race":dl.AddCircle(c+new Vector2(0,3)*s,4*s,ink,16,1.3f*s);foreach(var q in new[]{new Vector2(-7,-2),new(-3,-7),new(3,-7),new(7,-2)})dl.AddCircle(c+q*s,2*s,ink,12,1.1f*s);break;
            case "star":for(int i=0;i<10;i++){float a=(i-2.5f)*MathF.PI/5,b=(i+1-2.5f)*MathF.PI/5;dl.AddLine(c+new Vector2(MathF.Cos(a),MathF.Sin(a))*(i%2==0?9:4)*s,c+new Vector2(MathF.Cos(b),MathF.Sin(b))*((i+1)%2==0?9:4)*s,ink,1.3f*s);}break;
            case "bow":L(-9,-7,9,7);L(-9,-7,-4,5);L(-4,5,9,7);L(-9,7,9,-7);L(5,-7,9,-7);L(9,-7,9,-3);break;
            case "sword":L(-7,8,7,-8);L(-7,8,-4,2);L(-4,2,7,-8);L(-7,-1,0,5);break;
            case "invisible":dl.AddCircle(c,6*s,ink,20,1.3f*s);L(-9,8,9,-8);break;
            case "clothing":L(-3,-8,-8,-5);L(-8,-5,-10,1);L(-10,1,-6,3);L(-6,3,-5,-1);L(-5,-1,-5,9);L(-5,9,5,9);L(5,9,5,-1);L(5,-1,6,3);L(6,3,10,1);L(10,1,8,-5);L(8,-5,3,-8);L(-3,-8,0,-5);L(0,-5,3,-8);break;
            default:
                float dir=kind=="rotate-right"?1:-1;for(int i=0;i<16;i++){float a=(.2f+i*.32f)*dir,b=(.2f+(i+1)*.32f)*dir;dl.AddLine(c+new Vector2(MathF.Cos(a),MathF.Sin(a))*7*s,c+new Vector2(MathF.Cos(b),MathF.Sin(b))*7*s,ink,1.3f*s);}L(7,-2*dir,7,4*dir);L(7,4*dir,2,2*dir);break;
        }
    }
    public static void Heading(string text,float logicalSize=28,float maxWidth=0)
    {
        float font=logicalSize*WorkspaceControls.Scale;var size=ImGui.CalcTextSize(text)*font/ImGui.GetFontSize();var p=ImGui.GetCursorScreenPos();
        if(maxWidth>0)size.X=Math.Min(size.X,maxWidth);
        var dl=ImGui.GetWindowDrawList();dl.PushClipRect(p,p+size,true);dl.AddText(ImGui.GetFont(),font,p,0xfff6f2ee,text);dl.PopClipRect();ImGui.Dummy(size);
    }
    public static void Badge(string text,string glyph="",bool accent=false,float height=26,float maxWidth=0,Picture? icon=null)
    {
        bool hasIcon=icon.HasValue||glyph.Length>0;
        float s=WorkspaceControls.Scale;float font=14*s;var t=ImGui.CalcTextSize(text)*font/ImGui.GetFontSize();var p=ImGui.GetCursorScreenPos();var size=new Vector2(t.X+(hasIcon?40:24)*s,height*s);if(maxWidth>0)size.X=Math.Min(size.X,maxWidth);var dl=ImGui.GetWindowDrawList();
        dl.AddRectFilled(p,p+size,accent?0x302f5531u:0x304a3c35u,6*s);dl.AddRect(p,p+size,accent?0xaaaec55cu:0x807b6e5eu,6*s);
        if(icon is {} picture)picture.Paint(p+new Vector2(6*s,(size.Y-22*s)/2),p+new Vector2(28*s,(size.Y+22*s)/2));
        else if(glyph.Length>0)Glyph(dl,p+new Vector2(16*s,size.Y/2),18*s,glyph,accent?Accent:0xffe4dcd4);
        dl.PushClipRect(p,p+size-new Vector2(6*s,0),true);dl.AddText(ImGui.GetFont(),font,p+new Vector2((hasIcon?30:12)*s,(size.Y-t.Y)/2),0xffeee6de,text);dl.PopClipRect();ImGui.Dummy(size);if(ImGui.IsItemHovered()&&t.X+(hasIcon?40:24)*s>size.X)ImGui.SetTooltip(text);
    }
    /// <summary>A compact read-only badge containing related icon/label pairs.</summary>
    public static void IconLabelBadge(IReadOnlyList<(string Text,Picture? Icon)> parts,float maxWidth=0)
    {
        if(parts.Count==0)return;
        float s=WorkspaceControls.Scale,font=14*s;var p=ImGui.GetCursorScreenPos();
        float width=16*s+parts.Sum(part=>ImGui.CalcTextSize(part.Text).X*font/ImGui.GetFontSize()+(part.Icon.HasValue?24*s:0))+Math.Max(0,parts.Count-1)*18*s;
        if(maxWidth>0)width=Math.Min(width,maxWidth);var size=new Vector2(width,26*s);var dl=ImGui.GetWindowDrawList();
        dl.AddRectFilled(p,p+size,0x302f5531,6*s);dl.AddRect(p,p+size,0xaaaec55c,6*s);dl.PushClipRect(p,p+size-new Vector2(5*s,0),true);
        float x=p.X+8*s;
        for(int i=0;i<parts.Count;i++){
            if(i>0){dl.AddText(ImGui.GetFont(),font,new(x,p.Y+(size.Y-font)/2),0xffaaa99f,"/");x+=18*s;}
            var part=parts[i];if(part.Icon is {} icon){icon.Paint(new(x,p.Y+4*s),new(x+18*s,p.Y+22*s));x+=24*s;}
            dl.AddText(ImGui.GetFont(),font,new(x,p.Y+(size.Y-font)/2),0xffeee6de,part.Text);x+=ImGui.CalcTextSize(part.Text).X*font/ImGui.GetFontSize();
        }
        dl.PopClipRect();ImGui.Dummy(size);if(ImGui.IsItemHovered())ImGui.SetTooltip(string.Join(" / ",parts.Select(part=>part.Text)));
    }
    public static bool Search(string id,string hint,ref string value,int max)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(30,7)*s);
        bool changed=ImGui.InputTextWithHint(id,hint,ref value,max);ImGui.PopStyleVar();Glyph(ImGui.GetWindowDrawList(),p+new Vector2(14*s,ImGui.GetItemRectSize().Y/2),16*s,"search",0xffd6d0c8);return changed;
    }
    public static bool IconButton(string id,string glyph,Vector2 size,string hint,bool active=false)
    {
        bool clicked=ImGui.Button("###"+id,size);var c=(ImGui.GetItemRectMin()+ImGui.GetItemRectMax())/2;Glyph(ImGui.GetWindowDrawList(),c,19*WorkspaceControls.Scale,glyph,active?Accent:0xffede7df);if(ImGui.IsItemHovered())ImGui.SetTooltip(hint);return clicked;
    }
    public static bool FilterHeading(string id,string label,bool initial=true)
    {
        float s=WorkspaceControls.Scale;ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(0,2)*s);ImGui.PushStyleColor(ImGuiCol.Text,Vector4.Zero);ImGui.PushStyleColor(ImGuiCol.Header,Vector4.Zero);
        bool open=ImGui.TreeNodeEx("###"+id,ImGuiTreeNodeFlags.NoTreePushOnOpen|ImGuiTreeNodeFlags.SpanAvailWidth|ImGuiTreeNodeFlags.FramePadding|(initial?ImGuiTreeNodeFlags.DefaultOpen:0));ImGui.PopStyleColor(2);ImGui.PopStyleVar();
        var p=ImGui.GetItemRectMin();var dl=ImGui.GetWindowDrawList();var c=p+new Vector2(7,10)*s;uint ink=0xffede6df;
        dl.AddLine(c+new Vector2(-4,open?-2:-4)*s,c+new Vector2(open?0:2,open?2:0)*s,ink,1.2f*s);dl.AddLine(c+new Vector2(open?0:2,open?2:0)*s,c+new Vector2(open?4:-4,open?-2:4)*s,ink,1.2f*s);
        dl.AddText(p+new Vector2(21,0)*s,ink,label);return open;
    }
    public static void Panel(string id,string label,Action content,bool collapsible=true,string provider="",Action? contextMenu=null,bool accentHeader=true)
    {
        float s=WorkspaceControls.Scale;ImGui.PushID(id);ImGui.BeginGroup();var start=ImGui.GetCursorScreenPos();float width=ImGui.GetContentRegionAvail().X;
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,new Vector2(12,8)*s);ImGui.PushStyleColor(ImGuiCol.Text,Vector4.Zero);ImGui.PushStyleColor(ImGuiCol.Header,Vector4.Zero);
        bool open=ImGui.TreeNodeEx("###header",ImGuiTreeNodeFlags.NoTreePushOnOpen|ImGuiTreeNodeFlags.SpanAvailWidth|ImGuiTreeNodeFlags.Framed|ImGuiTreeNodeFlags.DefaultOpen|(!collapsible?ImGuiTreeNodeFlags.Leaf:0));ImGui.PopStyleColor(2);ImGui.PopStyleVar();if(!collapsible)open=true;
        var end=ImGui.GetItemRectMax();var dl=ImGui.GetWindowDrawList();if(accentHeader)dl.AddRectFilledMultiColor(start,new(start.X+width,end.Y),0xd0464324,0xa0484932,0xb0444328,0xc0464324);else dl.AddRectFilled(start,new(start.X+width,end.Y),0x304c4034);
        if(collapsible){var c=start+new Vector2(19*s,(end.Y-start.Y)/2);dl.AddLine(c+new Vector2(-4,open?-2:-4)*s,c+new Vector2(open?0:2,open?2:0)*s,0xffe7ebe2,1.3f*s);dl.AddLine(c+new Vector2(open?0:2,open?2:0)*s,c+new Vector2(open?4:-4,open?-2:4)*s,0xffe7ebe2,1.3f*s);}
        dl.AddText(start+new Vector2((collapsible?40:14)*s,(end.Y-start.Y-ImGui.GetTextLineHeight())/2),0xfff0eae2,label);
        if(provider.Length>0){var w=ImGui.CalcTextSize(provider).X;Glyph(dl,new(start.X+width-w-30*s,(start.Y+end.Y)/2),14*s,"info",0xffccc8bc);dl.AddText(new(start.X+width-w-10*s,(start.Y+end.Y-ImGui.GetTextLineHeight())/2),0xffccc8bc,provider);}
        if(contextMenu!=null){if(ImGui.IsItemHovered())ImGui.SetTooltip("Right-click for override actions.");if(ImGui.BeginPopupContextItem("panel-actions")){contextMenu();ImGui.EndPopup();}}
        if(open){ImGui.Dummy(new Vector2(0,4*s));ImGui.Indent(14*s);content();ImGui.Unindent(14*s);ImGui.Dummy(new Vector2(0,5*s));}
        ImGui.EndGroup();dl.AddRect(start,new(start.X+width,ImGui.GetItemRectMax().Y),0xa5a5ab68,6*s);ImGui.PopID();ImGui.Dummy(new Vector2(0,8*s));
    }
    public static void PaintRow(string id,string label,Action paint,string colourLabel,Action colours,Action apply)
    {
        float s=WorkspaceControls.Scale;float width=ImGui.GetContentRegionAvail().X;bool full=width>510*s;ImGui.PushID(id);
        if(ImGui.BeginTable("paint",full?4:3,ImGuiTableFlags.SizingFixedFit)){
            ImGui.TableSetupColumn("label",ImGuiTableColumnFlags.WidthFixed,width*(full?.32f:.49f));ImGui.TableSetupColumn("paint",ImGuiTableColumnFlags.WidthFixed,full?width*.23f:46*s);
            if(full)ImGui.TableSetupColumn("caption",ImGuiTableColumnFlags.WidthStretch);ImGui.TableSetupColumn("colours",ImGuiTableColumnFlags.WidthFixed,76*s);
            ImGui.TableNextRow(ImGuiTableRowFlags.None,38*s);ImGui.TableNextColumn();ImGui.AlignTextToFramePadding();apply();ImGui.SameLine();ImGui.TextUnformatted(label);ImGui.TableNextColumn();paint();
            if(full){ImGui.TableNextColumn();ImGui.AlignTextToFramePadding();ImGui.TextUnformatted(colourLabel);}ImGui.TableNextColumn();colours();ImGui.EndTable();
        }ImGui.PopID();
    }
    public static void Note(string text,string hint="",bool italic=false)
    {
        float s=WorkspaceControls.Scale;var p=ImGui.GetCursorScreenPos();Glyph(ImGui.GetWindowDrawList(),p+new Vector2(9,9)*s,17*s,"info",0xffb9b1a7);ImGui.SetCursorPosX(ImGui.GetCursorPosX()+28*s);var dl=ImGui.GetWindowDrawList();int first=dl.VtxBuffer.Size;ImGui.PushStyleColor(ImGuiCol.Text,ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled]);ImGui.PushTextWrapPos(0);ImGui.TextUnformatted(text);ImGui.PopTextWrapPos();ImGui.PopStyleColor();
        if(italic){var vertices=dl.VtxBuffer;for(int i=first;i<vertices.Size;i++){var vertex=vertices[i];vertex.Pos.X+=(p.Y+ImGui.GetTextLineHeight()-vertex.Pos.Y)*.15f;vertices[i]=vertex;}}
        if(ImGui.IsItemHovered() && hint.Length>0)ImGui.SetTooltip(hint);
    }
    public static bool TextAction(string id,string label,string glyph="",bool accent=false)
    {
        float s=WorkspaceControls.Scale;float extra=glyph.Length>0?28*s:0;float width=ImGui.CalcTextSize(label).X+extra+16*s;
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize,0);ImGui.PushStyleColor(ImGuiCol.Button,Vector4.Zero);
        bool clicked=ImGui.Button("###"+id,new Vector2(width,32*s));ImGui.PopStyleColor();ImGui.PopStyleVar();var p=ImGui.GetItemRectMin();var max=ImGui.GetItemRectMax();uint ink=ImGui.GetColorU32(ImGuiCol.Text);
        if(glyph.Length>0)Glyph(ImGui.GetWindowDrawList(),new(p.X+13*s,(p.Y+max.Y)/2),20*s,glyph,accent?Accent:ink);
        ImGui.GetWindowDrawList().AddText(new(p.X+8*s+extra,(p.Y+max.Y-ImGui.GetTextLineHeight())/2),ink,label);return clicked;
    }
    public static void Surface(Vector2 p,Vector2 size,float rounding=8)
    {
        var dl=ImGui.GetWindowDrawList();int first=dl.VtxBuffer.Size;dl.AddRectFilled(p,p+size,0xffffffff,rounding*WorkspaceControls.Scale);var vertices=dl.VtxBuffer;
        for(int i=first;i<vertices.Size;i++){var v=vertices[i];var uv=Vector2.Clamp((v.Pos-OwnerOrigin)/Vector2.Max(OwnerSize,Vector2.One),Vector2.Zero,Vector2.One);var rgb=BackdropColor(uv);v.Col=(v.Col&0xff000000)|(uint)rgb.X|((uint)rgb.Y<<8)|((uint)rgb.Z<<16);vertices[i]=v;}
    }
}
