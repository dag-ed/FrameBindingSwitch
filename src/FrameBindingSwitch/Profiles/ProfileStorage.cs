using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Obj = System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    const string DefaultApp="steam.app.438100", Frame="frame_controller", Index="knuckles";
    static string Device=Frame;
    static string DeviceFile {get{return Path.Combine(home,"controller.txt");}}
    static bool automatic=true;
    internal static bool ValidDevice(string id){
        return id!=null&&System.Text.RegularExpressions.Regex.IsMatch(id,@"\A[a-zA-Z0-9][a-zA-Z0-9_.-]{0,95}\z");
    }
    static string DeviceName(string id){
        switch(id){
            case Frame:return "Steam Frame";
            case Index:return "Valve Index";
            case "oculus_touch":return "Meta Touch";
            case "vive_controller":return "VIVE Controller";
            default:return id;
        }
    }
    static void LoadDevice(){
        string saved=File.Exists(DeviceFile)?File.ReadAllText(DeviceFile).Trim():"";
        automatic=saved.StartsWith("auto:",StringComparison.Ordinal)||saved=="";
        if(automatic&&saved.Length>0)saved=saved.Substring(5);
        if(!ValidDevice(saved)){Device=Frame;automatic=true;}
        else Device=saved;
    }
    static JavaScriptSerializer json=new JavaScriptSerializer();
    static string App=DefaultApp, root;
    static string home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FrameFingerSwitch");
    static string state {get{return Path.Combine(root,"original.txt");}}
    static string original, normal, fingers;
    static UTF8Encoding utf=new UTF8Encoding(false);
    static void Check(bool ok,string why){if(!ok) throw new InvalidOperationException(why);}
    static Obj Parse(string s){return json.Deserialize<Obj>(s);}
    static string Url(string path){return new Uri(path).AbsoluteUri;}
    static bool Same(string a,string b){
        if(a==b)return true;
        Uri x,y;
        return Uri.TryCreate(a,UriKind.Absolute,out x)&&Uri.TryCreate(b,UriKind.Absolute,out y)
            && x.IsFile && y.IsFile && String.Equals(x.LocalPath,y.LocalPath,StringComparison.OrdinalIgnoreCase);
    }
    static string profileName, displayMode;
    static int mode;
    static bool ownsSelection;
    static string Settings { get{return Path.Combine(home,"target.txt");} }
    static string Validate(string input){
        string key=input.Trim();
        if(System.Text.RegularExpressions.Regex.IsMatch(key,@"^[0-9]+$"))key="steam.app."+key;
        Check(System.Text.RegularExpressions.Regex.IsMatch(key,@"^[A-Za-z0-9][A-Za-z0-9_.-]{0,119}$"),T("InvalidApp"));
        return key;
    }
    static void Target(string key,string device=null){
        key=Validate(key);
        string folder=key==DefaultApp?home:Path.Combine(home,"profiles",BitConverter.ToString(Encoding.UTF8.GetBytes(key)).Replace("-",""));
        device=device??Device;
        Check(ValidDevice(device),T("InvalidDevice"));
        // Keep legacy Frame paths intact and bound the length for new targets.
        if(device!=Frame){
            using(var hash=System.Security.Cryptography.SHA256.Create()){
                byte[] bytes=hash.ComputeHash(Encoding.UTF8.GetBytes(device+"\n"+key));
                string id=BitConverter.ToString(bytes,0,16).Replace("-","");
                folder=Path.Combine(home,"controllers",id);
            }
        }
        var next=LoadProfiles(folder,key,device);
        Device=device;App=key;root=folder;profiles=next;
        normal=Url(Path.Combine(root,"normal.json"));
        fingers=Url(Path.Combine(root,"fingers.json"));
        original=null;ownsSelection=false;profileName="";mode=-1;
    }
    static void Save(string path,string data){
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string tmp=path+".new";
        File.WriteAllText(tmp,data,utf);
        if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
    }
    static string RestoreUrl(){
        Check(File.Exists(state),T("MissingOriginal"));
        string url=File.ReadAllText(state).Trim();
        Uri uri;
        Check(!Own(url)&&Uri.TryCreate(url,UriKind.Absolute,out uri)&&
            ((uri.IsFile&&!uri.IsUnc&&File.Exists(uri.LocalPath))||
             (uri.Scheme.StartsWith("vr-input-",StringComparison.OrdinalIgnoreCase)&&uri.Host.Length>0)),
            T("InvalidOriginal"));
        return url;
    }
}
