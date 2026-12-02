using System.Numerics;
using Dalamud.Bindings.ImGui;
namespace AetherglassUI;
public enum PageIcon { Body, Details, Physics, Refits, Integrations }
public static class PageIcons
{
    public static Action<Vector2,float,uint> For(PageIcon icon)=>(position,size,color)=>Draw(icon,position,size,color);
    public static void Draw(PageIcon icon,Vector2 position,float size,uint color)
    {
        var d=ImGui.GetWindowDrawList();Vector2 P(float x,float y)=>position+size*new Vector2(x,y);float t=Math.Max(1,size*.07f);
        if(icon==PageIcon.Body){d.AddCircle(P(.5f,.2f),size*.17f,color,16,t);d.AddLine(P(.5f,.4f),P(.5f,.72f),color,t);d.AddLine(P(.1f,.52f),P(.9f,.52f),color,t);d.AddLine(P(.5f,.72f),P(.2f,1),color,t);d.AddLine(P(.5f,.72f),P(.8f,1),color,t);}
        else if(icon==PageIcon.Details){d.AddLine(P(.3f,.65f),P(.9f,.05f),color,t*2);d.AddTriangle(P(.25f,.57f),P(.43f,.75f),P(.06f,.95f),color,t);}
        else if(icon==PageIcon.Physics){float[] stops=[.25f,.75f,.45f];for(int i=0;i<3;i++){float y=.15f+i*.35f;d.AddLine(P(.05f,y),P(.95f,y),color,t);d.AddCircleFilled(P(stops[i],y),size*.11f,color);}}
        else if(icon==PageIcon.Refits){d.AddLine(P(.3f,.15f),P(.05f,.3f),color,t);d.AddLine(P(.05f,.3f),P(.2f,.52f),color,t);d.AddLine(P(.2f,.52f),P(.3f,.45f),color,t);d.AddLine(P(.3f,.45f),P(.3f,.9f),color,t);d.AddLine(P(.3f,.9f),P(.7f,.9f),color,t);d.AddLine(P(.7f,.9f),P(.7f,.45f),color,t);d.AddLine(P(.7f,.45f),P(.8f,.52f),color,t);d.AddLine(P(.8f,.52f),P(.95f,.3f),color,t);d.AddLine(P(.95f,.3f),P(.7f,.15f),color,t);d.AddLine(P(.3f,.15f),P(.5f,.28f),color,t);d.AddLine(P(.5f,.28f),P(.7f,.15f),color,t);}
        else{var a=P(.5f,.14f);var b=P(.12f,.88f);var c=P(.88f,.88f);d.AddLine(a,b,color,t);d.AddLine(a,c,color,t);d.AddLine(b,c,color,t);foreach(var v in new[]{a,b,c})d.AddCircleFilled(v,size*.13f,color);}
    }
}
