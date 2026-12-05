using System.Numerics;
using AetherglassUI;
using Dalamud.Bindings.ImGui;
unsafe
{
 ImGui.CreateContext();var io=ImGui.GetIO();io.IniFilename=null;io.DisplaySize=new(1200,760);io.DeltaTime=1f/60;
 io.Fonts.AddFontDefault();byte* pixels;int width,height;io.Fonts.GetTexDataAsRGBA32(0,&pixels,&width,&height);
 int caught=0;
 for(int frame=0;frame<4;frame++)
 {
  ImGui.NewFrame();ImGui.SetNextWindowPos(Vector2.Zero);ImGui.SetNextWindowSize(io.DisplaySize);ImGui.Begin("scope-test");
  uint before=ImGui.GetID("probe");var window=ImGui.GetWindowPos();
  try
  {
   WorkspaceControls.SplitInset("outer",0,new Pane("pane",1,()=>
    WorkspacePanels.Footer("footer",60,()=>
     WorkspacePanels.Section("section","Character",()=>
     {
      if(frame%2==0)throw new ExpectedFailure();
      WorkspacePanels.Row("row","Choice",()=>throw new ExpectedFailure());
     }),()=>throw new Exception("Actions must not run after failed content"))));
  }
  catch(ExpectedFailure){caught++;}
  if(ImGui.GetID("probe")!=before || ImGui.GetWindowPos()!=window)throw new Exception("Exception leaked a child window or ID scope");
  // Subsequent tables and the next frame must remain usable after unwinding.
  WorkspaceControls.SplitInset("after",0,new Pane("healthy",1,()=>WorkspacePanels.Row("ok","Label",()=>ImGui.TextUnformatted("Ready"))));
  ImGui.End();ImGui.Render();
 }
 ImGui.DestroyContext();if(caught!=4)throw new Exception("Failure cases were not exercised");
 Console.WriteLine("Native ImGui scope checks passed across content/field exceptions and subsequent frames.");
}
sealed class ExpectedFailure:Exception{}
