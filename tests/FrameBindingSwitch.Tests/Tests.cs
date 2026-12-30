using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using Obj=System.Collections.Generic.Dictionary<string,object>;
partial class FrameBindingSwitch {
    static string mockUrl, mockJson;
    static Action mockRead;
    static void LayoutTest(){
        using(var f=new FrameBindingSwitch(false)){
            f.ShowInTaskbar=false;f.Opacity=0;f.Show();
            foreach(double width in new[]{680d,820d,1000d}){
                f.Width=width;f.Height=width*0.72;
                for(int i=0;i<4;i++){
                    f.Navigate(i);f.UpdateLayout();
                    var viewer=(ScrollViewer)f.body.Children[i];
                    Check(viewer.ViewportWidth>0&&viewer.ExtentWidth<=viewer.ViewportWidth+1,"layout "+i+" "+width);
                }
            }
            foreach(var group in groups)foreach(string icon in System.Linq.Enumerable.Skip(group,1))f.Glyph(icon.Split(':')[0]);
            f.prefs.Light=true;f.prefs.Feedback=false;f.prefs.Power=30;f.prefs.Codes[1]=65;
            f.Store();
            f.Close();
        }
        using(var f=new FrameBindingSwitch(false)){
            Check(f.prefs.Light&&!f.input.FeedbackEnabled&&f.input.Strength==30&&f.prefs.Codes[1]==65,"preferences");
            f.ShowInTaskbar=false;f.Opacity=0;f.Show();
            f.Navigate(1);f.Edit(0);f.UpdateLayout();Check(f.shade.IsVisible,"editor");f.Dismiss();
            f.ChooseApp();f.UpdateLayout();f.Dismiss();f.Close();
        }
        File.Delete(PrefFile);
    }
    static void GuiTest(){
        using(var f=new FrameBindingSwitch(false)){
            f.ShowInTaskbar=false;f.Opacity=0;
            Exception failure=null;
            f.Loaded+=async delegate{
            try{
            Click(f.refresh);await Pump(f);
            Check(f.Choice(1).IsEnabled&&f.AppName()=="VRChat","initial GUI");
            mockRead=delegate{throw new System.Net.WebException("unknown app");};
            Click(f.refresh);await Pump(f);
            Check(!f.Choice(1).IsEnabled&&!f.Choice(0).IsEnabled&&f.status.Text==T("Unknown"),"unavailable app");
            mockRead=delegate{System.Threading.Thread.Sleep(300);throw new System.Net.WebException("timeout",System.Net.WebExceptionStatus.Timeout);};
            Click(f.refresh);
            await System.Threading.Tasks.Task.Delay(30);
            Check(f.busy,"UI did not process while waiting");
            await Pump(f);
            Check(f.status.Text==T("Unknown")&&!f.Choice(1).IsEnabled,"timeout status");
            mockRead=null;
            Click(f.refresh);await Pump(f);Check(f.Choice(1).IsEnabled,"timeout recovery");
            Click(f.Choice(0));await Pump(f);
            Check(mode==0&&f.restore.IsEnabled,"GUI off");
            Click(f.Choice(1));await Pump(f);Check(mode==1&&f.status.Text==T("Tracking"),"GUI on");
            Click(f.restore);await Pump(f);Check(mockUrl==original,"GUI restore");
            Click(f.Choice(0));await Pump(f);
            f.SaveTarget("12345");await Pump(f);
            Check(App=="steam.app.12345"&&mockUrl!=normal&&File.ReadAllText(Settings)==App,"GUI app selection "+App+" "+f.AppName()+" "+f.target.IsEnabled+" "+f.info.Text);
            f.SaveTarget("VRChat");await Pump(f);
            Check(App==DefaultApp&&mockUrl==File.ReadAllText(state),"GUI recovery");
            File.Delete(Settings);
            Click(f.controller);Check(f.editing,"controller drawer");f.Dismiss();
            Click(f.refresh);await Pump(f);
            Click(f.Choice(0));await Pump(f);
            string oldUrl=original,oldRoot=root,frameData=mockJson;
            f.SetController(Index,false);await Pump(f);
            Check(Device==Index&&mockUrl==oldUrl&&root!=oldRoot&&!automatic,"restore before changing controller");
            LoadDevice();Check(Device==Index&&!automatic&&profiles.Count==2,"pinned Index");
            Check(!f.prefs.IndexGestures,"Index default");
            f.prefs.IndexGestures=true;f.Store();
            Check(ReadPreferences().IndexGestures,"Index preference");
            mockJson=frameData.Replace(Frame,Index);
            Click(f.refresh);await Pump(f);
            Click(f.Choice(0));await Pump(f);
            Check(mode==0&&Inspect(ReadConfig(mockUrl),null)==0,"Index gestures");
            Click(f.Choice(1));await Pump(f);
            Check(mode==1&&json.Serialize(ReadConfig(mockUrl))==json.Serialize(Parse(mockJson)),"Index tracking");
            f.SetController(Frame,true);await Pump(f);
            Check(Device==Frame&&automatic&&mockUrl==oldUrl&&root==home,"Frame restored");
            mockJson=frameData;File.Delete(DeviceFile);
            }catch(Exception e){failure=e;}finally{f.Close();}
            };
            f.ShowDialog();
            if(failure!=null)throw failure;
        }
    }
    static void ProfileTest(string src){
        Check(profiles.Count==2&&profiles[0].Binding==Without&&profiles[1].Binding==With,"VRChat preset");
        var config=Parse(mockJson);
        foreach(Obj group in ((Obj)config["bindings"]).Values)group.Remove("skeleton");
        string file=Path.Combine(home,"alternate.json");
        Save(file,json.Serialize(config));
        string custom=BindingUrl(file);
        var list=Presets();list[0].Label="会話";list[1].Label="撮影";
        list.Add(new Profile{Label="移動用",Binding=custom});SaveProfiles(list);
        Target(DefaultApp);
        Check(profiles.Count==3&&profiles[0].Label=="会話","saved profile labels");
        Check(Pending(1,1)==-2&&Pending(-2,1)==0&&Pending(3,1)==5,"three profile queue");
        Apply(2);Check(displayMode=="会話","renamed auto");
        Apply(1);Check(displayMode=="撮影","next");
        Apply(1);Check(Same(mockUrl,custom)&&displayMode=="移動用","existing without skeleton");
        Check(File.ReadAllText(file)==json.Serialize(config),"custom file was changed");
        Target(DefaultApp);Apply(0);Check(mode==2&&ownsSelection,"reload");
        Apply(1);Check(mode==0,"wrap around");
        Apply(5);Restore();Check(mockUrl==src&&!File.Exists(Marker),"return to original");
        Apply(5);mockUrl="external";Restore();Check(mockUrl=="external","manual selection");
        mockUrl=src;
        Target("584");Check(profiles.Count==0,"empty app");
        Target(DefaultApp);Check(profiles.Count==3,"per-app list");
        bool duplicate=false;
        try{ValidateList(new List<Profile>{list[0],list[0]});}catch{duplicate=true;}
        Check(duplicate,"duplicate allowed");
        using(var f=new FrameBindingSwitch(false)){
            f.Navigate(1);f.Edit(2);f.nameField.Text="操作用";f.selectedIcon="cam";f.SaveEntry(2);
            f.MoveProfile(2,1);f.MoveProfile(1,0);
            f.Edit(1);f.nameField.Text="破棄";f.Dismiss();
            Check(profiles[1].Label=="会話","discard");
            f.DeleteProfile(2);f.AddPresets();Check(profiles.Count==3,"presets");
        }
        Target(DefaultApp);Check(profiles[0].Icon=="cam","saved icon");
        Target(DefaultApp);Check(profiles[0].Label=="操作用"&&profiles[0].Binding==custom,"editor order");
        Apply(2);Check(Same(mockUrl,custom),"first slot");Restore();
        File.Delete(file);File.Delete(ProfileFile);Target(DefaultApp);
    }
    static void LanguageTest(){
        Check(new HashSet<string>(english.Keys).SetEquals(japanese.Keys),"translation keys");
        foreach(var key in english.Keys)
            Check(!String.IsNullOrWhiteSpace(english[key])&&!String.IsNullOrWhiteSpace(japanese[key]),"empty "+key);
        var thread=System.Threading.Thread.CurrentThread;
        var saved=thread.CurrentUICulture;
        try{
            thread.CurrentUICulture=new System.Globalization.CultureInfo("fr-FR");
            Save(PrefFile,"{\"Light\":true}");
            Target(DefaultApp);
            using(var f=new FrameBindingSwitch(false)){
                Check(f.prefs.Language=="auto"&&f.heading.Text=="Home"&&f.prefs.Light,"legacy preferences");
                f.Navigate(3);
                f.ChangeLanguage("ja");
                Check(f.heading.Text=="設定"&&f.Choice(1).ToolTip.ToString()=="指追従","live Japanese");
                Check(f.status.Text=="状態未確認"&&groups[0][1]=="pad:ゲームパッド","Japanese status and icon");
                Apply(3);f.Render();
                string selected=mockUrl;
                f.ChangeLanguage("en");
                Check(f.heading.Text=="Settings"&&f.status.Text=="Finger tracking"&&mockUrl==selected,"live English");
                Apply(2);Check(displayMode=="Gestures","translated after switch");
                Restore();
                f.Edit(0);f.nameField.Text="通常ジェスチャー";f.SaveEntry(0);
                Check(!profiles[0].DefaultLabel&&profiles[0].Name()=="通常ジェスチャー","custom label");
            }
            thread.CurrentUICulture=new System.Globalization.CultureInfo("ja-JP");
            Target(DefaultApp);
            using(var f=new FrameBindingSwitch(false)){
                Check(f.heading.Text=="Home"&&f.prefs.Language=="en"&&f.prefs.Light,"persisted override");
                string before=File.ReadAllText(ProfileFile);
                f.ChangeLanguage("auto");
                Check(f.heading.Text=="ホーム"&&profiles[1].Name()=="指追従","automatic Japanese");
                f.ChangeLanguage("en");
                Check(profiles[0].Name()=="通常ジェスチャー"&&File.ReadAllText(ProfileFile)==before,"preserve profiles");
            }
            Save(ProfileFile,"[{\"Label\":\"指追従\",\"Binding\":\"@on\"}]");
            Target(DefaultApp);
            Check(profiles[0].Name()=="指追従","legacy profile");
            File.Delete(ProfileFile);
            File.Delete(PrefFile);
        }finally{
            thread.CurrentUICulture=saved;UseLanguage("auto");Target(DefaultApp);
        }
    }
    static void RegistrationTest(){
        string dir=Path.Combine(Path.GetTempPath(),"FrameInstall-"+Guid.NewGuid().ToString("N"));
        string manifest=Path.Combine(dir,"new","frameswitch.vrmanifest");
        string previous=Path.Combine(dir,"旧 版","frameswitch.vrmanifest");
        string other=Path.Combine(dir,"other.vrmanifest");
        string config=Path.Combine(dir,"appconfig.json");
        string flag=Path.Combine(dir,"vrappconfig","local.frameswitch.vrappconfig");
        Func<bool> idle=()=>false;
        foreach(string file in new[]{manifest,previous})
            Save(file,json.Serialize(new {applications=new[]{new {app_key="local.frameswitch"}}}));
        string initial=json.Serialize(new {manifest_paths=new[]{other,previous},extra=42});
        Save(config,initial);
        Save(flag,json.Serialize(new {autolaunch=false,last_launch_time="123"}));
        RegisterOffline(dir,manifest,true,idle);
        Check(File.ReadAllText(config)==initial,"uninstall must not unregister portable");
        bool refused=false;
        try{RegisterOffline(dir,manifest,false,()=>true);}catch(InvalidOperationException){refused=true;}
        Check(refused&&File.ReadAllText(config)==initial,"running SteamVR");
        RegisterOffline(dir,manifest,false,idle);
        RegisterOffline(dir,manifest,false,idle);
        var settings=Parse(File.ReadAllText(flag));
        Check((bool)settings["autolaunch"]&&(string)settings["last_launch_time"]=="123","autolaunch");
        Check(File.ReadAllText(config)==json.Serialize(new {manifest_paths=new[]{other,manifest},extra=42}),"registration migration");
        Save(config,json.Serialize(new {manifest_paths=new[]{other,manifest,previous}}));
        RegisterOffline(dir,manifest,true,idle);
        Check((bool)Parse(File.ReadAllText(flag))["autolaunch"],"shared registration");
        RegisterOffline(dir,manifest,false,idle);
        RegisterOffline(dir,manifest,true,idle);
        Check(!(bool)Parse(File.ReadAllText(flag))["autolaunch"],"uninstall");
        Check(File.ReadAllText(config)==json.Serialize(new {manifest_paths=new[]{other}}),"preserve other apps");
        Save(flag,"{broken");
        bool rejected=false;
        try{RegisterOffline(dir,manifest,false,idle);}catch(ArgumentException){rejected=true;}
        Check(rejected&&!File.ReadAllText(config).Contains("frameswitch")&&File.ReadAllText(flag)=="{broken","invalid settings");
        Directory.Delete(dir,true);
    }
    static void GestureTest(){
        foreach(string set in new[]{"/actions/global","/actions/action_menu","/actions/one_hand","/actions/menu"}){
            string axis=set+"/in/gesture_trigger_axis",activator=set+"/in/gesture_activator_index";
            var left=new Obj{{"pull",new Obj{{"output",axis}}}};
            var right=new Obj{{"pull",new Obj{{"output",axis}}}};
            var sources=new List<Obj>{
                new Obj{{"path","/user/hand/left/input/trigger"},{"mode","trigger"},{"inputs",left}},
                new Obj{{"path","/user/hand/right/input/trigger"},{"mode","trigger"},{"inputs",right}}
            };
            var cfg=new Obj{{"bindings",new Obj{{set,new Obj{{"sources",sources}}}}}};
            string before=json.Serialize(cfg);
            SupplementIndex(cfg);
            if(set=="/actions/menu"){Check(before==json.Serialize(cfg),"unrelated action set");continue;}
            foreach(var map in new[]{left,right})
                Check((string)((Obj)map["touch"])["output"]==activator,"trigger touch "+set);
            left.Remove("touch");right.Remove("touch");
            Check(before==json.Serialize(cfg),"only touches added");
            sources.Add(new Obj{{"path","/user/hand/left/input/trigger"},{"inputs",new Obj{{"touch",new Obj{{"output","none"}}}}}});
            sources.Add(new Obj{{"path","/user/hand/right/input/a"},{"inputs",new Obj{{"click",new Obj{{"output",activator}}}}}});
            before=json.Serialize(cfg);
            SupplementIndex(cfg);
            Check(before==json.Serialize(cfg),"preserve user assignments");
        }
    }
    static void ControllerTest(){
        GestureTest();
        Check(PairType(Index,Index)==Index&&PairType(null,Index)==null&&PairType(Frame,Index)==null,"hand detection");
        Check(!ValidDevice("../other")&&!ValidDevice("id&app_key=x"),"invalid controller");
        var actions=new Obj{{"current_binding_url",new Obj{{Frame,"frame"},{Index,"index"}}}};
        Check(BindingFor(actions)=="frame","Frame binding map");
        string before=mockJson,src=mockUrl;
        Target(DefaultApp,Index);
        Check(BindingFor(actions)=="index","Index binding map");
        bool refused=false;
        try{Apply(2);}catch(InvalidOperationException){refused=true;}
        Check(refused&&mockUrl==src,"cross-device binding");
        string indexRoot=root;
        Target("12345",Index);
        Check(root!=indexRoot&&profiles.Count==0,"per-app Index profiles");
        Target(DefaultApp,"other_controller");
        Check(root!=indexRoot&&profiles.Count==0,"generic controller");
        var cfg=Parse(before);cfg["controller_type"]=Device;
        foreach(Obj group in ((Obj)cfg["bindings"]).Values)group.Remove("skeleton");
        mockJson=json.Serialize(cfg);
        string path=Path.Combine(root,"alternate.json");
        Save(path,mockJson);
        SaveProfiles(new List<Profile>{new Profile{Label="Alternate",Binding=Url(path)}});
        Apply(2);Check(mockUrl==Url(path),"controller without Skeleton");
        Restore();Check(mockUrl==src,"generic restore");
        Target(DefaultApp,Frame);mockJson=before;
        Directory.Delete(Path.Combine(home,"controllers"),true);
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool IsWindowVisible(IntPtr hwnd);
    static void TrayStartupTest(){
        var desktop=new Application();
        using(var f=new FrameBindingSwitch(true)){
            bool shown=false,passed=false;
            f.IsVisibleChanged+=delegate{shown|=f.IsVisible;};
            desktop.Startup+=async delegate{
                await System.Threading.Tasks.Task.Delay(150);
                Check(!shown&&!f.IsLoaded&&!f.ShowInTaskbar&&f.handle!=IntPtr.Zero&&
                    !IsWindowVisible(f.handle)&&f.clock.IsEnabled,"hidden startup");
                f.Quick();
                Check(!shown&&f.quick!=null&&f.quick.IsVisible,"quick before first show");
                f.Reveal();f.UpdateLayout();
                Check(f.quick==null&&f.IsVisible&&IsWindowVisible(f.handle)&&f.ShowInTaskbar&&
                    f.Opacity==1&&f.shell.ActualWidth>0,"first reveal");
                f.Close();
                await System.Threading.Tasks.Task.Delay(100);
                Check(!f.IsVisible&&!f.disposed&&f.clock.IsEnabled,"return to tray");
                f.Reveal();Check(f.IsVisible,"second reveal");
                passed=true;f.closing=true;f.Close();
            };
            f.RunDesktop(desktop);
            Check(passed&&f.disposed&&!f.clock.IsEnabled,"tray shutdown");
        }
    }
    static void Test(string path){
        RegistrationTest();
        test=true;
        home=Path.Combine(Path.GetTempPath(),"FrameTest-"+Guid.NewGuid().ToString("N"));
        Target(DefaultApp);
        string src=Url(Path.GetFullPath(path));
        mockUrl=src;mockJson=File.ReadAllText(path);
        string first=normal;
        Apply(0);Check(!Directory.Exists(home),"read only");
        Apply(2);Check(mockUrl==normal&&mode==0,"off");
        Apply(1);Check(mockUrl==fingers&&mode==1,"on");
        var cfg=ReadConfig(mockUrl);var expected=Parse(mockJson);
        // Derive expectations independently of Inspect and compare the whole binding.
        var offExpected=Parse(mockJson);
        var group=(Obj)((Obj)offExpected["bindings"])["/actions/global"];
        int count=0;
        foreach(Obj bone in (System.Collections.IEnumerable)group["skeleton"]){
            bone["output"]="none";count++;
        }
        Check(count==2,"fixture needs both hands");
        Check(json.Serialize(ReadConfig(normal))==json.Serialize(offExpected),"unexpected normal edit");
        Check(json.Serialize(cfg)==json.Serialize(expected),"unexpected edit");
        var recovered=Parse(json.Serialize(offExpected));
        Inspect(recovered,true);
        Check(json.Serialize(recovered)==json.Serialize(expected),"VRChat fallback changed other input");
        Target(DefaultApp);Apply(0);Check(ownsSelection,"resume");
        Restore();Check(mockUrl==src,"restore");
        ProfileTest(src);
        LanguageTest();
        foreach(string language in new[]{"ja","en"}){
            Save(PrefFile,json.Serialize(new Preferences{Language=language}));
            UseLanguage(language);Target(DefaultApp);
            GuiTest();
            LayoutTest();
        }
        ControllerTest();
        using(var one=new System.Threading.Mutex(true,InstanceName+".test")){
            bool second=System.Threading.Tasks.Task.Run(delegate{
                using(var other=new System.Threading.Mutex(false,InstanceName+".test"))return other.WaitOne(0);
            }).Result;
            Check(!second,"mutex contention");
            one.ReleaseMutex();
        }
        Check(Pending(1,1)==0&&Pending(2,1)==3&&Pending(3,1)==2&&Pending(1,2)==2&&Pending(4,1)==4,"queued requests");
        Apply(2);
        string selected=mockUrl;
        File.WriteAllText(state,"not-a-binding");
        bool corrupt=false;
        try{Restore();}catch{corrupt=true;}
        Check(corrupt&&mockUrl==selected,"invalid restore URL accepted");
        Save(state,src);
        string valid=mockJson;
        mockJson=valid.Replace(DefaultApp,"steam.app.99");
        corrupt=false;try{Restore();}catch{corrupt=true;}
        Check(corrupt&&mockUrl==selected,"wrong application");
        mockJson=valid;
        Restore();
        mockJson="{broken";
        corrupt=false;try{Apply(1);}catch{corrupt=true;}
        Check(corrupt&&mockUrl==src,"broken binding");
        mockJson=valid;
        Check(Same(mockUrl,src),"restore after repair");
        bool invalid=false;
        try{Target("bad/key?");}catch{invalid=true;}
        Check(invalid&&App==DefaultApp,"invalid app");
        Target("12345");Check(normal!=first&&App=="steam.app.12345","isolation");
        mockJson=mockJson.Replace(DefaultApp,App).Replace("/actions/global","/actions/other").Replace("skeletonlefthand","leftcustom").Replace("skeletonrighthand","rightcustom");
        profiles=Presets();
        Apply(2);Check(mode==0,"other off");
        Apply(3);Check(mode==1&&json.Serialize(ReadConfig(mockUrl))==json.Serialize(Parse(mockJson)),"other on");
        mockUrl="external";Restore();Check(mockUrl=="external","external");
        mockJson=File.ReadAllText(new Uri(normal).LocalPath);
        bool failed=false;try{Apply(3);}catch{failed=true;}
        Check(failed&&mockUrl=="external","disabled unknown");
        foreach(string key in new[]{App,DefaultApp}){
            Target(key);
            foreach(string f in new[]{state,new Uri(normal).LocalPath,new Uri(fingers).LocalPath})File.Delete(f);
            if(key!=DefaultApp)Directory.Delete(root);
        }
        Directory.Delete(Path.Combine(home,"profiles"));Directory.Delete(home);
        TrayStartupTest();
        Console.WriteLine("PASS");
    }
}
