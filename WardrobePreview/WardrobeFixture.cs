using System.Numerics;
using AetherglassUI;
using Aetherloom;
using Dalamud.Bindings.ImGui;

internal sealed class WardrobeFixture:IWardrobe
{
    public string OverlayScene {get;set;}="";
    public bool OverlayListSupported=>true;
    public bool OverlaysInherited=>OverlayScene=="overlays-inherited";
    public string OverlayStatus=>"";
    public IEnumerable<WardrobeOverlayDefinition> OverlayDefinitions=>[
        new("clan-marks","Clan marks",["Hair","Highlights","Sun Light","Sun Dark","Moon Two-tone","Moon Muted","Moon Light","Custom"],["Primary","Secondary"],["#A56D78","#3C273E"],true,"Juliet / Juliext (JxT)"),
        new("jxt-rosebud","Rosebud",["Original","Custom"],["Primary","Secondary","Accent","Detail"],["#A56D78","#272436","#788C6D","#E6CBBB"],true,"Juliet / Juliext (JxT)"),
        new("jxt-yucca","Yucca Clanmarks",["White","Black","Sun A","Moon A","Sun B","Moon B","Custom"],["Primary","Secondary","Accent","Detail"],["#FFFFFF","#000000","#ABCDEF","#123456"],true,"Juliet / Juliext (JxT)"),
        new("jxt-long","Lóng Tattoo",["Original","Custom"],["Primary","Secondary"],["#000000","#FFFFFF"],true,"Juliet / Juliext (JxT)")];
    public IEnumerable<WardrobeOverlayRow> OverlayRows=>OverlayScene=="overlays-empty"?[]:[new("clan-marks",true,"Moon Two-tone",["#A56D78","#3C273E"]),new("jxt-rosebud",true,"Custom",["#A56D78","#272436","#788C6D","#E6CBBB"])];
    private readonly Dictionary<uint,Picture> art=[];
    private readonly List<WardrobeSlot> rows=[];
    private readonly List<(Guid Id,string Name,string[] Tags)> outfitDesigns=[],appearanceDesigns=[];
    private List<(Guid Id,string Name,string[] Tags)> designs=>AppearanceMode?appearanceDesigns:outfitDesigns;
    private readonly Dictionary<string,byte> chosen=[];
    private readonly List<WardrobeDye> palette=[];
    public WardrobeLayout Layout=null!;
    private bool appearanceMode;
    private Guid lastOutfit,lastAppearance;
    public bool AppearanceMode {
        get=>appearanceMode;
        set{
            if(value==appearanceMode)return;
            if(appearanceMode)lastAppearance=Selected;else lastOutfit=Selected;
            appearanceMode=value;var last=value?lastAppearance:lastOutfit;
            Selected=designs.Any(d=>d.Id==last)?last:designs.FirstOrDefault().Id;
        }
    }
    public int AppearanceRace=>4;
    public string AppearanceSummary=>"Miqo'te - Female";
    public IEnumerable<WardrobeCharacterField> CharacterFields=>new WardrobeCharacterField[]{
        new("Race","Race",4),new("Clan","Clan",7),new("Gender","Gender",1),new("Height","Height",50,CharacterControl.Percentage),
        new("Face","Face",1,CharacterControl.Icons),new("Hairstyle","Hairstyle",1,CharacterControl.Icons),new("HairColor","Hair colour",0,CharacterControl.Color),
        new("Highlights","Hair highlights",0,CharacterControl.Checkmark,128),new("HighlightsColor","Highlight colour",0,CharacterControl.Color),
        new("Eyebrows","Eyebrows",2,CharacterControl.Dots),new("EyeShape","Eye shape",3,CharacterControl.Dots),new("SmallIris","Small iris",0,CharacterControl.Checkmark,128),
        new("Nose","Nose",1,CharacterControl.Dots),new("Jaw","Jaw",2,CharacterControl.Dots),new("Mouth","Mouth",1,CharacterControl.Dots),
        new("FacialFeature1","Facial feature 1",1,CharacterControl.Feature,1,134311),new("FacialFeature2","Facial feature 2",0,CharacterControl.Feature,2,134312),
        new("FacialFeature3","Facial feature 3",4,CharacterControl.Feature,4,134313),new("FacialFeature4","Facial feature 4",0,CharacterControl.Feature,8,134314),
        new("FacialFeature5","Facial feature 5",0,CharacterControl.Feature,16,134315),new("FacialFeature6","Facial feature 6",0,CharacterControl.Feature,32,134316),
        new("FacialFeature7","Facial feature 7",0,CharacterControl.Feature,64,134317),new("LegacyTattoo","Legacy tattoo",0,CharacterControl.Feature,128,137905),
        new("Lipstick","Lip colour enabled",128,CharacterControl.Checkmark,128),new("LipColor","Lip colour",0,CharacterControl.Color),
        new("MuscleMass","Tail length",50,CharacterControl.Percentage),new("TailShape","Tail shape",1,CharacterControl.Icons),new("BustSize","Bust size",50,CharacterControl.Percentage),
        new("FacePaint","Face paint",0,CharacterControl.Icons),new("FacePaintColor","Face paint colour",1,CharacterControl.Color),
        new("FacePaintReversed","Mirror face paint",0,CharacterControl.Checkmark,128)}.Select(f=>f with {Value=chosen.GetValueOrDefault(f.Key,f.Value)});
    public bool CanExport=>true;
    public string AppearanceContext=>"Arkh - Miqo'te";
    public string AetherformStatus=>"Existing fit available. Settings supplied by Aetherform.";
    public IEnumerable<WardrobeSetting> AppearanceSettings(bool shape)=>shape
        ?[new("chest","Breast size","Body shape","Choice","Medium",["XS","Small","Medium","Large"]),new("legs","Butt size","Body shape","Choice","Medium",["XS","Small","Medium","Large"])]
        :[new("hair","Body hair","Body detail","Choice","None",["None","Light","Full"]),new("nails","Nail shape","Nails","Choice","Rounded",["Rounded","Pointed"]),
          new("paint:fingers","Paint fingernails","Nails","Toggle","true",[]),new("paint:toes","Paint toenails","Nails","Toggle","true",[]),
          new("nail:Finger1","Fingernails · Colour 1","Nails","Color","#F0EBE0",[]),new("nail:Finger2","Fingernails · Colour 2","Nails","Color","#A56D78",[]),new("nail:Toe1","Toenails · Colour 1","Nails","Color","#F0EBE0",[]),new("nail:Toe2","Toenails · Colour 2","Nails","Color","#A56D78",[]),
          new("stripe","Aetherstripe","Miqo'te","Choice","White",["White","Dark"],Race:4),new("tips","Aethertuft tips","Miqo'te","Choice","Dark",["Dark","White"],Race:4)];
    public IEnumerable<WardrobeSetting> GearSettings(uint item)=>[new("shape","Shape changes","Gear","Toggle","true",[]),new("sleeves","Hide sleeves","Gear","Toggle","false",[]),new("waist","Hide waist detail","Gear","Toggle","false",[])];
    public bool CrestSupported {get;set;}=true;
    public bool? PreviewCrest {get;private set;}
    private readonly Dictionary<string,bool> crests=[];
    public bool? GearCrest(string slot,uint item)=>CrestSupported && WardrobeCrests.Bit(slot)>0?crests.GetValueOrDefault(slot):null;
    public void PreviewGear(string slot,uint item,IReadOnlyDictionary<string,string>? options)=>PreviewCrest=options!=null && options.TryGetValue(WardrobeCrests.Option,out var crest)?crest=="true":null;
    public void CommitGear(string slot,uint item,IReadOnlyDictionary<string,string> options)
    {SetItem(slot,item);if(options.TryGetValue(WardrobeCrests.Option,out var crest))crests[slot]=crest=="true";}

    public ImTextureID? HeaderMark {get;}
    public Guid Selected{get;private set;}
    private readonly HashSet<Guid> favourites=[];
    private readonly Dictionary<Guid,Guid> links=[];
    public bool IsFavourite(Guid id)=>favourites.Contains(id);
    public void ToggleFavouriteDesign(){if(!favourites.Remove(Selected))favourites.Add(Selected);}
    public IEnumerable<LibraryDesign> Bases {get;}=[new(Guid.NewGuid(),"Viera appearance",["aetherloom-base"],"Appearance")];
    public Guid? LinkedBase=>links.TryGetValue(Selected,out var value)?value:null;
    public void SetBase(Guid? id){if(id.HasValue)links[Selected]=id.Value;else links.Remove(Selected);}
    public string Title=>designs.FirstOrDefault(d=>d.Id==Selected).Name??"";
    public string[] Tags=>designs.FirstOrDefault(d=>d.Id==Selected).Tags??[];
    public IReadOnlyList<string> KnownTags=>designs.SelectMany(d=>d.Tags).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    public int WeaponTermRequests {get;private set;}
    public bool Wearable(Guid id)=>Designs.First(d=>d.Id==id).Name!="Moonlit Waltz";
    public void FillLibrary()
    {
        for(int i=1;i<=60;i++)designs.Add((Guid.NewGuid(),$"Travel outfit {i:00}",["aetherloom"]));
    }
    public IEnumerable<string> WeaponTerms(Guid id)
    {
        WeaponTermRequests++;
        return ["Bard","BRD"];
    }
    public IEnumerable<string> JobTerms(Guid id)=>["Bard","BRD"];
    public string Message=>"";
    public bool ImportBusy=>false;
    public string ImportStatus {get;private set;}="";
    public void StartImport(bool fromPlates,string url,string parent)=>ImportStatus="Imports are available in game.";
    private readonly List<string> outfitFolders=["[AL] Adventuring","[AL] Adventuring/Winter"],appearanceFolders=["[AL] Characters","[AL] Characters/Seasonal"];
    private List<string> folders=>AppearanceMode?appearanceFolders:outfitFolders;
    private readonly Dictionary<Guid,string> paths=[];
    public IReadOnlyCollection<string> Folders=>folders;
    public IEnumerable<LibraryDesign> Designs=>designs.Select(d=>new LibraryDesign(d.Id,d.Name,d.Tags,paths.GetValueOrDefault(d.Id)??""));
    public IEnumerable<WardrobeDye> Dyes=>palette;
    private readonly byte[] appearancePalette=new byte[5120];
    public WardrobeFixture(Func<string,ImTextureID> load)
    {
        HeaderMark=load("mark");
        foreach(var (job,id) in new[]{("BRD",23),("PLD",19),("RDM",35)})jobIcons[job]=new Picture(load($"job-{id:000}"));
        var gear=load("gear");var look=load("appearance");var acc=load("accessories");
        Picture Cut(ImTextureID t,float x,float y,float w,float h)=>new(t,new(x/1585,y/992),new((x+w)/1585,(y+h)/992));
        art[100]=new Picture(load("character-cutout"));art[101]=Cut(look,960,58,620,849); art[102]=Cut(acc,1020,60,560,840);
        string[] keys=["MainHand","Head","Body","Hands","Legs","Feet","Ears","Neck","Wrists","RFinger","LFinger"];
        string[] labels=["Main hand","Head","Body","Hands","Legs","Feet","Earrings","Necklace","Bracelets","Right ring","Left ring"];
        string[] names=["Longbow","Woolen Beret","Expedition Coat","Leather Gloves","Wool Tights","Expedition Boots","Silver Ear Cuffs","Wayfarer’s Choker","Leather Wristband","Silver Band","Amber Ring"];
        for(int i=0;i<keys.Length;i++){
            uint id=(uint)(i+1);
            art[id]=i<6?Cut(gear,470,new[]{277,363,448,535,621,700}[i],81,61):Cut(acc,542,275+(i-6)*111,103,77);
            rows.Add(new(keys[i],labels[i],new(id,names[i],id,i>=9?0:2,i==0?"Bard":""),52,2,true));
        }
        foreach(uint id in new uint[]{134301,134391,134311,134312,134313,134314,134315,134316,134317,137905})art[id]=new(load("game-icon-"+id));
        var styles=load("appearance-pickers");
        var items=load("gear-picker");
        for(int i=0;i<12;i++){
            float y=273+94*(i/4);
            Picture StyleTile(float x)=>new(styles,new(x/2172,y/724),new((x+66)/2172,(y+66)/724));
            art[(uint)(60+i)]=StyleTile(445+79*(i%4));
            art[(uint)(80+i)]=StyleTile(1531+79*(i%4));
        }
        for(int i=0;i<3;i++)art[(uint)(120+i)]=Cut(items,587,528+i*83,60,60);
        foreach(var name in new[]{"Highland Scout","Rainy Afternoon","Winter Courier","Moonlit Waltz"})designs.Add((Guid.NewGuid(),name,["aetherloom","Winter","Travel"]));
        designs[0]=(designs[0].Id,designs[0].Name,["aetherloom","gender:Female","intended:Ranged DPS","classification:Cool","style:Casual","theme:Adventurer","color:Green","color:Brown","Winter","Travel"]);
        designs[1]=(designs[1].Id,designs[1].Name,["aetherloom","Casual","City"]);
        foreach(var name in new[]{"Arkh - Miqo'te","Arkh - Au Ra","Evening"})appearanceDesigns.Add((Guid.NewGuid(),name,["aetherloom"]));
        paths[appearanceDesigns[0].Id]="[AL] Characters";paths[appearanceDesigns[1].Id]="[AL] Characters";paths[appearanceDesigns[2].Id]="[AL] Characters/Seasonal";
        Selected=designs[0].Id;rules["any|job:23"]=Selected;rules["region:22|job:21"]=designs[1].Id;paths[Selected]="[AL] Adventuring";paths[designs[2].Id]="[AL] Adventuring/Winter";
        using var samples=typeof(WardrobeFixture).Assembly.GetManifestResourceStream("appearance-palette.bin")!;
        samples.ReadExactly(appearancePalette);
        using var stream=typeof(WardrobeFixture).Assembly.GetManifestResourceStream("stains.tsv")!;
        using var reader=new StreamReader(stream);
        while(reader.ReadLine() is {} line)
        {
            var parts=line.Split('\t');
            palette.Add(new(byte.Parse(parts[0]),parts[1],uint.Parse(parts[2]),WardrobeDye.FamilyFromShade(int.Parse(parts[3]))));
        }

    }
    public string Availability(uint id)=>id is 4 or 11 or 25?"Missing":"Glamour Dresser";
    private readonly Dictionary<string,Picture> jobIcons=new(StringComparer.OrdinalIgnoreCase);
    public Picture? JobIcon(string abbreviation)=>jobIcons.TryGetValue(abbreviation,out var icon)?icon:null;
    public Picture? Icon(uint id)=>art.TryGetValue(id,out var img)?img:null;
    public void Select(Guid id)=>Selected=id;
    public bool Create(string name,string folder){Selected=Guid.NewGuid();designs.Add((Selected,name,["aetherloom"]));paths[Selected]=folder;return true;}
    public bool CreateFolder(string parent,string name){folders.Add(parent.Length==0?"[AL] "+name:parent+"/"+name);return true;}
    public bool RelocateFolder(string source,string parent,string name)
    {
        var destination=WardrobeLibrary.PathFor(parent,name);
        if(WardrobeLibrary.Within(parent,source) || destination!=source && folders.Contains(destination))return false;
        for(int i=0;i<folders.Count;i++)
            if(WardrobeLibrary.Within(folders[i],source))folders[i]=destination+folders[i][source.Length..];
        foreach(var (id,path) in paths.Where(p=>designs.Any(d=>d.Id==p.Key)).ToArray())
            if(WardrobeLibrary.Within(path,source))paths[id]=destination+path[source.Length..];
        return true;
    }
    public bool DeleteFolder(string path)
    {
        var parent=WardrobeLibrary.Parent(path);
        var children=folders.Where(f=>WardrobeLibrary.Parent(f)==path).ToArray();
        if(children.Any(c=>folders.Contains(WardrobeLibrary.PathFor(parent,WardrobeLibrary.Label(c)))))return false;
        foreach(var child in children)RelocateFolder(child,parent,WardrobeLibrary.Label(child));
        foreach(var (id,old) in paths.Where(p=>designs.Any(d=>d.Id==p.Key)).ToArray())if(old==path)paths[id]=parent;
        return folders.Remove(path);
    }
    public void MoveDesign(Guid id,string folder)=>paths[id]=folder;
    public void CloneDesign(Guid source,string name)
    {
        var entry=Designs.Single(d=>d.Id==source);
        Selected=Guid.NewGuid();
        designs.Add((Selected,name,[..entry.Tags]));
        paths[Selected]=entry.Folder;
        if(bypassed.Contains(source))bypassed.Add(Selected);
    }
    public bool RenameDesign(Guid id,string name)
    {
        var index=designs.FindIndex(d=>d.Id==id);if(index<0)return false;
        designs[index]=(id,name,designs[index].Tags);return true;
    }
    public bool DeleteDesign(Guid id)
    {
        if(designs.RemoveAll(d=>d.Id==id)==0)return false;
        paths.Remove(id);
        foreach(var entry in rules.Where(a=>a.Value==id).ToArray())rules.Remove(entry.Key);
        if(Selected==id)Selected=designs.FirstOrDefault().Id;
        return true;
    }
    public void EditTags(string[] remove,string? add)
    {
        var i=designs.FindIndex(d=>d.Id==Selected);
        designs[i]=(Selected,Title,Tags.Except(remove,StringComparer.OrdinalIgnoreCase).Concat(add==null?[]:[add]).ToArray());
    }
    public IEnumerable<WardrobeSlot> Slots(bool accessories)=>rows.Where(x=>accessories==(x.Key is "Ears" or "Neck" or "Wrists" or "RFinger" or "LFinger"));
    public uint InvisibleItem(string key)=>key.StartsWith("MainHand")?0u:10033u;
    public bool LongGearCatalog {get;set;}
    public bool ExpandedGearCatalog {get;set;}
    public object OwnershipSnapshot=>this;
    public IEnumerable<WardrobeItem> Catalog(string key){
        if(LongGearCatalog && key=="Body")
        {
            for(uint i=1;i<=120;i++)yield return new(1000+i,$"Chestpiece {i:000}",0,0);
            yield break;
        }
        var item=rows.First(r=>r.Key==key).Item;yield return item;
        if(key!="Body")yield break;
        if(ExpandedGearCatalog){
            foreach(var (name,id,detail) in new[]{("Ishgardian Coat of Aiming",31u,"The Dusk Vigil"),("Sharlayan Hunter's Coat",32u,"The Great Gubal Library"),("Alliance Vest of Aiming",33u,"The Ghimlyt Dark"),("Sky Rat Harness of Aiming",34u,"Crafting"),("Lakeland Coat of Aiming",35u,"Holminster Switch"),("Paglth'an Jacket of Aiming",36u,"Paglth'an")})
                yield return new(id,name,122,2,"BRD / MCH / DNC",60,200,"Dungeons",true,detail,"Ranged");
        }
        foreach(var (name,id) in new[]{("Highland Smock",22u),("Sky Pirate's Jacket",23u),("Adventuring Sweater",25u)})yield return new(id,name,key=="Body"?(id==25?122u:id+98):item.Icon,2,"BRD / MCH",60,200,"Crafting|Dungeons",true,"Dungeon reward","Ranged");
    }
    private void Change(string key,Func<WardrobeSlot,WardrobeSlot> change){int i=rows.FindIndex(x=>x.Key==key);rows[i]=change(rows[i]);}
    public void SetItem(string key,uint id)=>Change(key,s=>s with{Item=id==0?new(0,"Empty",0,0):Catalog(key).First(i=>i.Id==id),First=id==0?(byte)0:s.First,Second=id==0?(byte)0:s.Second,Apply=true});
    public void SetDye(string key,int channel,byte id)=>Change(key,s=>channel==0?s with{First=id}:s with{Second=id});
    public void SetApply(string key,bool apply)=>Change(key,s=>s with{Apply=apply});
    public void AddPairedWeapons(){
        rows.InsertRange(1,[new("MainHand/PLD","Main hand",new(201,"Alternate sword",1,1,"PLD"),0,0,true),
            new("OffHand/PLD","Off hand - PLD",new(202,"Paired shield",1,1,"PLD"),0,0,true),
            new("MainHand/RDM","Main hand",new(203,"Alternate rapier",1,1,"RDM"),0,0,true)]);
    }
    public void MainHand(string? remove){if(remove!=null)rows.RemoveAll(x=>x.Key==remove);else rows.Insert(1,new("MainHand/"+Guid.NewGuid(),"Main hand",new(0,"Empty",0,0),0,0,false));}
    public IEnumerable<WardrobeStyle> Styles(string key)=>key is "Eyebrows" or "EyeShape" or "Nose" or "Jaw" or "Mouth"?Enumerable.Range(0,key=="Jaw"||key=="Mouth"?4:6).Select(i=>new WardrobeStyle((byte)i,"",0)):key is "Face" or "TailShape"?[new(1,key,key=="Face"?134301u:134391u)]:Enumerable.Range(0,12).Select(i=>new WardrobeStyle((byte)i,$"{(key=="Hairstyle"?"Hairstyle":"Pattern")} {i+1}",(uint)((key=="Hairstyle"?60:80)+i)));
    public bool SupportsLipColor=>true;
    public uint AppearanceColor(string key,byte value)
    {
        var index=key switch{"HairColor"=>value,"HighlightsColor"=>256+value,"LipColor"=>1024+value,_=>value<128?512+value:768+value-128};
        return BitConverter.ToUInt32(appearancePalette,index*4)|0xff000000;
    }
    public byte Style(string key)=>chosen.GetValueOrDefault(key,CharacterFields.FirstOrDefault(f=>f.Key==key)?.Value??0);
    public void SetStyle(string key,byte id){chosen[key]=id;if(key=="LipColor")enabled.Add("Lip color");}
    private readonly HashSet<string> enabled=["Hair","Face paint"];
    public bool GroupEnabled(string group)=>enabled.Contains(group);
    public void SetGroupEnabled(string group,bool value){if(value)enabled.Add(group);else enabled.Remove(group);}
    public bool CanCopyPlate {get;set;}
    public string PlateStatus=>CanCopyPlate?"Copy this design to the open glamour plate.":"Open Glamour Plate Creation at a dresser or armoire first.";
    public int PlateCopies {get;private set;}
    public void CopyToPlate()=>PlateCopies++;
    public bool HasCharacter=>true;
    private readonly HashSet<Guid> bypassed=[];
    public bool BypassOwnership {get=>bypassed.Contains(Selected);set{if(value)bypassed.Add(Selected);else bypassed.Remove(Selected);}}
    public void ApplyToCharacter(){AssignmentMode=false;}
    public bool AssignmentMode{get;set;}=true;
    private readonly Dictionary<string,Guid> rules=[];
    public IEnumerable<string> DesignRules=>rules.Where(r=>r.Value==Selected).Select(r=>r.Key);
    public IEnumerable<string> DesignAssignments(Guid id)=>rules.Where(r=>r.Value==id).Select(r=>r.Key);
    public void ShowAssignmentIndicators()
    {
        foreach(var design in designs.Take(2))rules["any|job:"+(design.Id==Selected?"21":"23")]=design.Id;
        favourites.Add(Selected);
    }
    public void ShowJobPips()=>rows[0]=rows[0] with {Item=rows[0].Item with {Jobs="GLA / Paladin / CNJ / White Mage / ARC / Bard"}};
    public string RuleLabel(string key)=>string.Join(" · ",key.Split('|').Select(k=>k switch{"any"=>"Any","region:22"=>"La Noscea","city:500"=>"Limsa Lominsa","job:21"=>"Warrior","job:23"=>"Bard",_=>k}));
    public Guid? RuleOwner(string key)=>rules.TryGetValue(key,out var owner)?owner:null;
    public string RuleNote(string key)=>key=="city:500|job:21"?"Takes priority over Rainy Afternoon (La Noscea · Warrior).":"";
    public bool SaveRule(string key,Guid? expected,bool remove){if(RuleOwner(key)!=expected)return false;if(remove)rules.Remove(key);else rules[key]=Selected;return true;}
    public IEnumerable<(string Key,string Name)> RuleOptions(string type)=>type switch
    {
        "Job"=>[("any","Any job"),("job:21","Warrior"),("job:23","Bard"),("role:0","Tanks")],"Region"=>[("region:22","La Noscea")],
        "City or zone" or "Hub"=>[("city:500","Limsa Lominsa")],_=>[("any","Anywhere")]
    };
    public ISet<byte> FavoriteDyes{get;}=new HashSet<byte>{5,11,14,21,32};
    public void ToggleFavorite(byte id){if(!FavoriteDyes.Remove(id))FavoriteDyes.Add(id);}
    private readonly Dictionary<string,bool?> display=new(){["Weapon"]=true,["Hat"]=true,["Visor"]=false};
    public bool? DisplayOption(string key)=>display.GetValueOrDefault(key);
    public void ToggleDisplay(string key)=>display[key]=key=="Draw"?DisplayOption(key)!=true:DisplayOption(key) switch{null=>true,true=>false,false=>null};
    public void ResetCamera(){}
    public void WeaponSelector(){}
    public void DrawPreview(){
        uint id=100u;
        float aspect=2f/3;
        var size=ImGui.GetContentRegionAvail();var p=ImGui.GetCursorScreenPos();
        float width=size.Y*aspect;
        art[id].Paint(p+new Vector2((size.X-width)/2,0),p+new Vector2((size.X+width)/2,size.Y));
        ImGui.Dummy(size);
    }
}
