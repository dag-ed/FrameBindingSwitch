using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Obj = System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    const string DefaultApp="steam.app.438100", Device="frame_controller";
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
        Check(System.Text.RegularExpressions.Regex.IsMatch(key,@"^[A-Za-z0-9][A-Za-z0-9_.-]{0,119}$"),"Steam App ID またはアプリキーを指定してください。");
        return key;
    }
    static void Target(string key){
        key=Validate(key);
        string folder=key==DefaultApp?home:Path.Combine(home,"profiles",BitConverter.ToString(Encoding.UTF8.GetBytes(key)).Replace("-",""));
        var next=LoadProfiles(folder,key);
        App=key;root=folder;profiles=next;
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
        Check(File.Exists(state),"復元先がありません。SteamVRで元の設定を選択してください。");
        string url=File.ReadAllText(state).Trim();
        Uri uri;
        Check(!Own(url)&&Uri.TryCreate(url,UriKind.Absolute,out uri)&&
            ((uri.IsFile&&!uri.IsUnc&&File.Exists(uri.LocalPath))||
             (uri.Scheme.StartsWith("vr-input-",StringComparison.OrdinalIgnoreCase)&&uri.Host.Length>0)),
            "復元先が無効です。SteamVRで元の設定を選択してください。");
        return url;
    }
}
