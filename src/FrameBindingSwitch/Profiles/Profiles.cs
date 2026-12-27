using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Obj=System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    const string Without="@off", With="@on";
    public sealed class Profile {
        public string Label {get;set;}
        public string Icon {get;set;}
        public string Binding {get;set;}
        public bool DefaultLabel {get;set;}
        public string Name(){
            if(!DefaultLabel||!Generated(Binding))return Label;
            string key=Binding==With?"Tracking":"Gestures";
            if(Label!=japanese[key]&&Label!=english[key])return Label;
            string translated=T(key);
            // A customized label takes precedence over a translated default.
            return profiles.Any(p=>p!=this&&String.Equals(p.Label,translated,StringComparison.OrdinalIgnoreCase))?Label:translated;
        }
        public override string ToString(){return Name();}
    }
    static List<Profile> profiles=new List<Profile>();
    static string ProfileFile {get{return Path.Combine(root,"profiles.json");}}
    static string Marker {get{return Path.Combine(root,"selected.txt");}}

    static List<Profile> Presets(){
        return new List<Profile>{
            new Profile{DefaultLabel=true,Label=T("Gestures"),Binding=Without},
            new Profile{DefaultLabel=true,Label=T("Tracking"),Binding=With}};
    }
    static bool Generated(string url){return url==With||url==Without;}
    static void ValidateList(List<Profile> list){
        Check(list!=null,T("InvalidList"));
        var labels=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var urls=new List<string>();
        foreach(var p in list){
            Check(p!=null&&!String.IsNullOrWhiteSpace(p.Label)&&p.Label.Length<=32&&labels.Add(p.Label.Trim()),
                T("InvalidLabel"));
            Check(!String.IsNullOrWhiteSpace(p.Binding)&&!urls.Any(t=>Same(t,p.Binding)),
                T("DuplicateBinding"));
            urls.Add(p.Binding);
        }
    }
    static List<Profile> LoadProfiles(string folder,string key,string device){
        string file=Path.Combine(folder,"profiles.json");
        if(!File.Exists(file))return (key==DefaultApp&&(device==Frame||device==Index))||File.Exists(Path.Combine(folder,"original.txt"))?Presets():new List<Profile>();
        try{
            var list=json.Deserialize<List<Profile>>(File.ReadAllText(file));
            ValidateList(list);return list;
        }catch(Exception ex){
            throw new InvalidDataException(T("InvalidProfiles")+file,ex);
        }
    }
    static void SaveProfiles(List<Profile> list){
        ValidateList(list);
        Save(ProfileFile,json.Serialize(list));profiles=list;
    }
    static string BindingUrl(string text){
        text=text.Trim().Trim('"');
        if(System.Text.RegularExpressions.Regex.IsMatch(text,@"^[0-9]+$"))text="vr-input-workshop://"+text;
        Uri uri;
        Check(Uri.TryCreate(text,UriKind.Absolute,out uri)&&
            ((uri.IsFile&&!uri.IsUnc&&File.Exists(uri.LocalPath))||
            (uri.Scheme.StartsWith("vr-input-",StringComparison.OrdinalIgnoreCase)&&uri.Host.Length>0)),
            T("InvalidUrl"));
        string url=uri.IsFile?Url(uri.LocalPath):text;
        Check(!Own(url),T("GeneratedFile"));
        return url;
    }
    static Obj CheckedBinding(string url){
        var cfg=ReadConfig(url);
        Check(cfg.ContainsKey("app_key")&&(string)cfg["app_key"]==App&&cfg.ContainsKey("controller_type")&&
            (string)cfg["controller_type"]==Device&&cfg.ContainsKey("bindings")&&cfg["bindings"] is Obj,
            T("WrongTarget"));
        return cfg;
    }
    static bool Managed(string url){
        return Own(url)||(File.Exists(Marker)&&Same(url,File.ReadAllText(Marker)));
    }
    static void ForgetSelection(){
        if(File.Exists(Marker))File.Delete(Marker);
        ownsSelection=false;
    }
    static int SlotKey(int index){return index<2?index+2:index+3;}
    static int KeySlot(int key){return key<4?key-2:key-3;}
    static int Detect(string now,Obj cfg){
        int found=profiles.FindIndex(p=>!Generated(p.Binding)&&Same(p.Binding,now));
        if(found>=0)return found;
        if(Own(now))return profiles.FindIndex(p=>p.Binding==(Same(now,normal)?Without:With));
        if(!profiles.Any(p=>Generated(p.Binding)))return -1;
        try{
            int s=Inspect(cfg,null);
            return s==2?-1:profiles.FindIndex(p=>p.Binding==(s==0?Without:With));
        }catch(InvalidOperationException){return -1;}
    }
    static void Snapshot(string now){
        ownsSelection=Managed(now);
        if(!ownsSelection&&File.Exists(Marker))ForgetSelection();
        original=ownsSelection?RestoreUrl():now;
        var cfg=CheckedBinding(now);
        profileName=cfg.ContainsKey("name")?(string)cfg["name"]:App;
        mode=Detect(now,cfg);
        displayMode=mode>=0?profiles[mode].Name():T("Unlisted");
    }
    static void Restore(){
        string now=Current();
        if(!Managed(now)){ForgetSelection();return;}
        string url=RestoreUrl();
        CheckedBinding(url);
        Check(Same(Current(),now),T("RestoreConflict"));
        if(!Same(now,url))Select(url);
        ForgetSelection();
    }
    static bool Apply(int key,bool indexGestures=false){
        if(key==4){Restore();Snapshot(Current());return false;}
        string now=Current();
        Snapshot(now);
        if(key==0)return false;
        Check(profiles.Count>0,T("NeedProfile"));
        int index=key==1?(mode+1)%profiles.Count:key<0?(mode-key)%profiles.Count:KeySlot(key);
        Check(index>=0&&index<profiles.Count,T("MissingSlot"));
        var p=profiles[index];
        bool generated=Generated(p.Binding);
        string target=generated?(p.Binding==With?fingers:normal):BindingUrl(p.Binding);
        if(Same(target,now))return false;
        var cfg=CheckedBinding(generated?original:target);
        if(generated){
            Inspect(cfg,p.Binding==With);
            if(indexGestures&&p.Binding!=With&&App==DefaultApp&&Device==Index)SupplementIndex(cfg);
        }
        Check(Same(Current(),now),T("SelectionConflict"));
        Save(state,original);
        if(generated)Save(new Uri(target).LocalPath,json.Serialize(cfg));
        string prior=ownsSelection?now:null;
        Save(Marker,target);
        ownsSelection=true;
        try{Select(target);}
        catch{
            if(prior!=null&&Same(Current(),prior))Save(Marker,prior);
            throw;
        }
        if(Same(original,target))ForgetSelection();
        mode=index;displayMode=p.Name();
        profileName=cfg.ContainsKey("name")?(string)cfg["name"]:App;
        return true;
    }
}
