using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Obj=System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    // Used only by Setup, while SteamVR is stopped. Interactive changes use OpenVR.
    static int SetupRegistration(bool remove){
        try{
            string paths=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "openvr","openvrpaths.vrpath");
            string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam","config");
            if(File.Exists(paths)){
                var locations=(IList)Parse(File.ReadAllText(paths))["config"];
                if(locations.Count!=1||!Path.IsPathRooted((string)locations[0]))return 2;
                dir=(string)locations[0];
            }
            string manifest=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"SteamInput","frameswitch.vrmanifest");
            RegisterOffline(dir,manifest,remove,()=>Process.GetProcessesByName("vrserver").Length!=0);
            return 0;
        }catch(Exception){return 1;}
    }

    static bool SamePath(string a,string b){
        return String.Equals(Path.GetFullPath(a),Path.GetFullPath(b),StringComparison.OrdinalIgnoreCase);
    }
    static bool IsPreviousCopy(string path){
        if(!String.Equals(Path.GetFileName(path),"frameswitch.vrmanifest",StringComparison.OrdinalIgnoreCase)
            ||!Path.IsPathRooted(path)||path.StartsWith(@"\\")||!File.Exists(path))return false;
        var apps=(IList)Parse(File.ReadAllText(path))["applications"];
        return apps.Count==1 && (string)((Obj)apps[0])["app_key"]=="local.frameswitch";
    }

    static void RegisterOffline(string dir,string manifest,bool remove,Func<bool> running){
        string registry=Path.Combine(dir,"appconfig.json");
        string option=Path.Combine(dir,"vrappconfig","local.frameswitch.vrappconfig");
        if(remove&&!File.Exists(registry))return;
        string before=File.ReadAllText(registry);
        var config=Parse(before);
        var paths=((IList)config["manifest_paths"]).Cast<string>().ToList();
        int count=paths.Count;
        bool owned=paths.Any(p=>SamePath(p,manifest));
        if(remove&&!owned)return;
        if(running())throw new InvalidOperationException();
        if(!remove&&!IsPreviousCopy(manifest))throw new InvalidDataException();
        paths.RemoveAll(p=>SamePath(p,manifest));
        bool shared=paths.Any(IsPreviousCopy);
        if(!remove){
            paths.RemoveAll(IsPreviousCopy);
            paths.Add(manifest);
        }
        config["manifest_paths"]=paths;
        string after=json.Serialize(config);
        // Leave the shared app key alone if another copy remains registered.
        bool changeFlag=!remove||(!shared&&File.Exists(option));
        string oldFlag=changeFlag&&File.Exists(option)?File.ReadAllText(option):null;
        var settings=oldFlag==null?new Obj():Parse(oldFlag);
        settings["autolaunch"]=!remove;
        string newFlag=json.Serialize(settings);
        bool changePaths=!owned||remove||shared||count!=paths.Count;
        if(changePaths)ReplaceConfig(registry,before,after,running);
        try{
            if(changeFlag)ReplaceConfig(option,oldFlag,newFlag,running);
        }catch{
            if(changePaths)ReplaceConfig(registry,after,before,running);
            throw;
        }
    }
    static void ReplaceConfig(string path,string before,string after,Func<bool> running){
        if(before==after)return;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(temp,after,utf);
            if(running()||(File.Exists(path)?File.ReadAllText(path):null)!=before)
                throw new IOException("SteamVR configuration changed");
            if(before==null)File.Move(temp,path);
            else File.Replace(temp,path,path+".FrameBindingSwitch.bak");
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
}
