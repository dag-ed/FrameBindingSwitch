using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
using Obj=System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    readonly Dictionary<string,string> keys=new Dictionary<string,string>();
    readonly SteamInput input=new SteamInput();
    readonly DispatcherTimer clock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
    readonly Forms.NotifyIcon tray=new Forms.NotifyIcon();
    bool busy,closing,serverSeen,switching,editing,verified,autoLaunch,connected;
    int queued;
    DateTime nextRead,nextConnect;
    IntPtr handle;
    bool disposed,forceRestore;
    [DllImport("user32.dll")]static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mod,uint key);
    [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr hwnd,int id);
    void LoadApps(){
        keys.Clear();
        keys["VRChat"]=DefaultApp;
        try{
            var mf=Parse(File.ReadAllText(@"C:\Program Files (x86)\Steam\config\steamapps.vrmanifest"));
            foreach(Obj item in (System.Collections.IEnumerable)mf["applications"]){
                string key=(string)item["app_key"];
                if(key==DefaultApp||!key.StartsWith("steam.app."))continue;
                string title=key;
                if(item.ContainsKey("strings")){
                    var names=(Obj)item["strings"];
                    foreach(string lang in strings==japanese?new[]{"ja_jp","en_us"}:new[]{"en_us","ja_jp"})if(names.ContainsKey(lang)){title=(string)((Obj)names[lang])["name"];break;}
                }
                keys[title+"  ·  "+key.Substring(10)]=key;
            }
        }catch(Exception){/* Manual Steam App ID entry remains available. */}

    }
    string AppName(){return keys.FirstOrDefault(p=>p.Value==App).Key??App;}
    readonly bool startInTray;
    void RunDesktop(Application desktop){
        desktop.MainWindow=this;
        desktop.ShutdownMode=ShutdownMode.OnMainWindowClose;
        // Run(window) implicitly calls Show. A hidden HWND is enough for hotkeys.
        if(startInTray)new WindowInteropHelper(this).EnsureHandle();
        else Show();
        desktop.Run();
    }
    FrameBindingSwitch(bool auto){
        startInTray=auto;
        LoadPreferences();
        LoadApps();
        Title="FrameBindingSwitch";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Width=Math.Min(1000,SystemParameters.WorkArea.Width);
        Height=Math.Min(716,SystemParameters.WorkArea.Height);
        MinWidth=Math.Min(680,Width);MinHeight=Math.Min(430,Height);
        FontFamily=new System.Windows.Media.FontFamily("Segoe UI, Yu Gothic UI, Meiryo");
        FontSize=14;UseLayoutRounding=true;
        using(var stream=typeof(FrameBindingSwitch).Assembly.GetManifestResourceStream("Theme.xaml"))
            Resources=(ResourceDictionary)System.Windows.Markup.XamlReader.Load(stream);
        BuildDesktop();
        Closed+=delegate{Dispose();};
        if(test&&!auto)return;
        if(auto)ShowInTaskbar=false;
        SourceInitialized+=delegate{
            handle=new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle).AddHook(WndProc);
            RegisterKeys();
            Dispatcher.BeginInvoke((Action)delegate{
                if(disposed||closing)return;
                clock.Tick+=delegate{Tick();};clock.Start();Tick();
            });
        };
        input.Shutdown+=ServerQuit;
        tray.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)??System.Drawing.SystemIcons.Application;
        tray.Text=Title;
        tray.MouseClick+=delegate(object sender,Forms.MouseEventArgs e){
            if(e.Button==Forms.MouseButtons.Left)Dispatcher.BeginInvoke((Action)Quick);
        };
        tray.DoubleClick+=delegate{Reveal();};
        var menu=new Forms.ContextMenuStrip();
        menu.Items.Add(T("OpenTray"),null,delegate{Reveal();});
        menu.Items.Add(T("Quit"),null,delegate{RestoreAndQuit();});
        tray.ContextMenuStrip=menu;tray.Visible=!test;
        Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){
            if(closing)return;
            e.Cancel=true;
            if(prefs.Minimize)Dispatcher.BeginInvoke((Action)delegate{if(!closing&&!disposed)Hide();});
            else Dispatcher.BeginInvoke((Action)Quit);
        };
    }
    public void Dispose(){
        if(disposed)return;
        disposed=true;
        clock.Stop();CloseQuick();
        tray.Visible=false;tray.Dispose();input.Dispose();
        if(handle!=IntPtr.Zero)for(int i=1;i<=4;i++)UnregisterHotKey(handle,i);
    }
    void Reveal(){
        if(closing||disposed)return;
        CloseQuick();ShowInTaskbar=true;
        Show();if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
        Activate();nextRead=DateTime.MinValue;
    }
    IntPtr WndProc(IntPtr hwnd,int msg,IntPtr w,IntPtr l,ref bool handled){
        if(msg==0x312){
            int k=w.ToInt32();handled=true;
            if(k==4)RestoreAndQuit();else if(k>=1&&k<=3)Run(k);
        }
        return IntPtr.Zero;
    }
    void Tick(){
        if(test)return;
        var processes=Process.GetProcessesByName("vrserver");
        bool live=processes.Length>0;
        foreach(var p in processes)p.Dispose();
        if(!live&&serverSeen&&!busy){closing=true;Close();return;}
        if(live)serverSeen=true;
        if(live&&!input.Listening&&DateTime.Now>=nextConnect){
            try{input.Start(Run);ShowStartup(input.AutoLaunch(null));}
            catch(Exception e){buttons.Text=e.Message;}
            nextConnect=DateTime.Now.AddSeconds(5);
        }
        connected=live&&input.Listening;
        ShowLink();
        if(DetectHands())return;
        if(input.Listening){
            int m=input.Mask;
            buttons.Text=m<=0?T("NoInput"):
                T("Listening")+String.Join("    ",new[]{T("Next"),T("SlotOne"),T("SlotTwo")}.Where((s,i)=>(m&(1<<i))!=0));
        }
        if(!live&&!editing&&!busy&&status.Text!=T("Unknown"))Error(T("WaitingHint"));
        if(live&&!busy&&!editing&&DateTime.Now>=nextRead)Run(0);
    }
    void ShowStartup(bool active){autoLaunch=active;SetSwitch(startup,active);}
    bool changingStartup;
    async void ToggleStartup(){
        if(changingStartup||closing)return;
        changingStartup=true;startup.IsEnabled=false;
        try{
            bool wanted=!input.AutoLaunch(null);
            if(wanted&&SteamInput.StartupPathWarning&&!test)
                MessageBox.Show(this,T("StartupPath"),Title,MessageBoxButton.OK,MessageBoxImage.Warning);
            input.AutoLaunch(wanted);
            // Manifest registration can reload the old value after SetApplicationAutoLaunch.
            for(int i=0;i<4;i++){
                await Task.Delay(250);
                if(disposed||closing||input.Quitting)return;
                bool current=input.AutoLaunch(null);
                if(current==wanted){ShowStartup(current);return;}
                if(i<3)input.AutoLaunch(wanted);
            }
            Warn(T("StartupFailed"));
        }catch(Exception e){Warn(e.Message);}
        finally{changingStartup=false;startup.IsEnabled=connected&&!busy;}
    }
    Action<string> reportWarning {get;set;}
    void Warn(string text){
        if(reportWarning!=null){reportWarning(text);return;}
        if(test)throw new InvalidOperationException(text);
        if(!closing&&!disposed)MessageBox.Show(this,text,Title);
    }
    void Lock(bool value){
        busy=value;
        controller.IsEnabled=manageController.IsEnabled=target.IsEnabled=manageTarget.IsEnabled=refresh.IsEnabled=edit.IsEnabled=!value;
        management.IsEnabled=languageButton.IsEnabled=!value;
        startup.IsEnabled=!value&&connected&&!changingStartup;
        choices.IsEnabled=!value&&verified;
        restore.IsEnabled=!value&&ownsSelection;
        if(quick!=null)quick.IsEnabled=!value;
    }
    void Render(){
        verified=true;
        status.Text=displayMode;
        info.Text=profileName+"  ·  "+String.Format(T("Checked"),DateTime.Now.ToString("HH:mm:ss"));
        info.ToolTip=App+"  /  "+(ownsSelection?T("Managed"):T("Original"));
        MarkChoice(mode);
        if(!test)tray.Text="FrameBindingSwitch  ·  "+displayMode;
    }
    void Error(string message){
        verified=false;
        status.Text=T("Unknown");info.Text=message;info.ToolTip=message;
        MarkChoice(-1);
        if(!test)tray.Text=T("TrayUnknown");
    }
    // Compose requests on the UI thread. A full cycle cancels, an explicit
    // destination supersedes earlier requests, and quit always wins.
    static int Pending(int previous,int key){
        if(previous==4||key==0)return previous;
        if(key!=1)return key;
        int n=profiles.Count;
        if(n==0)return 0;
        if(previous>=2)return SlotKey((KeySlot(previous)+1)%n);
        int steps=previous==1?2:1-previous;
        steps%=n;
        return steps==0?0:steps==1?1:-steps;
    }
    async void Run(int key){
        if(input.Quitting||editing||disposed)return;
        if(busy||closing){if(switching&&key!=4)queued=Pending(queued,key);return;}
        switching=true;
        Lock(true);
        if(key!=0)status.Text=T("Switching");
        try{
            bool indexGestures=prefs.IndexGestures;
            bool changed=await Task.Run(()=>Apply(key,indexGestures));
            Render();
            if(changed)input.Feedback(mode);
        }catch(Exception e){
            if(queued!=4)queued=0;
            Error(e.Message);
            if(key!=0)input.Feedback(-1);
        }
        finally{
            Lock(false);switching=false;nextRead=DateTime.Now.AddSeconds(10);
            int pending=queued;queued=0;
            if(pending==4)Quit();else if(pending!=0)Run(pending);
        }
    }
    async void SaveTarget(string value,string device=null,bool auto=false){
        if(busy||closing||input.Quitting)return;
        string key;
        try{if(device!=null)key=App;else if(!keys.TryGetValue(value,out key))key=Validate(value);}
        catch(Exception e){Warn(e.Message);return;}
        Dismiss();
        bool deviceChange=device!=null&&device!=Device;
        if(App==key&&!deviceChange){
            if(device!=null){
                try{Save(DeviceFile,(auto?"auto:":"")+device);automatic=auto;}
                catch(Exception e){Warn(e.Message);return;}
            }
            Run(0);return;
        }
        Lock(true);
        try{
            await Task.Run(delegate{
                if(ownsSelection||File.Exists(Marker))Restore();
                string old=App,previous=Device;
                Target(key,device);
                try{
                    if(deviceChange){Save(DeviceFile,(auto?"auto:":"")+device);automatic=auto;}
                    else Save(Settings,key);
                }catch{Target(old,previous);throw;}
            });
            if(deviceChange){verified=false;BuildDesktop();}else ShowChoices();
            Error(T("TargetSaved"));
        }catch(Exception e){nextRead=DateTime.MinValue;Warn(e.Message);return;}
        finally{
            Lock(false);
            if(queued==4){queued=0;Quit();}
        }
        if(closing||busy)return;
        nextRead=DateTime.MinValue;
        if(serverSeen)Run(0);
    }
    async void ServerQuit(){
        // SteamVR waits five seconds. Never block its shutdown on a dialog
        // or a slow local API. Keep the recovery URL for the next session.
        clock.Stop();
        queued=0;
        var until=Stopwatch.StartNew();
        while(busy&&!closing&&until.ElapsedMilliseconds<2000)await Task.Delay(30);
        if(closing||disposed)return;
        closing=true;
        if(!busy&&ownsSelection&&prefs.RestoreOnExit){
            var restoreJob=Task.Run((Action)Restore);
            var finished=await Task.WhenAny(restoreJob,Task.Delay(Math.Max(1,3600-(int)until.ElapsedMilliseconds)));
            if(finished==restoreJob&&restoreJob.IsFaulted)Console.Error.WriteLine(restoreJob.Exception.GetBaseException().Message);
        }
        input.ConfirmExit();
        Close();
    }
    void RestoreAndQuit(){
        if(editing){Reveal();return;}
        forceRestore=true;Quit();
    }
    async void Quit(){
        if(editing){Reveal();return;}
        if(busy||closing){if(busy&&!closing)queued=4;return;}
        Lock(true);
        try{if(ownsSelection&&(forceRestore||prefs.RestoreOnExit))await Task.Run((Action)Restore);}
        catch(Exception e){
            if(!input.Quitting&&MessageBox.Show(e.Message+T("QuitConfirm"),Title,MessageBoxButton.YesNo)!=MessageBoxResult.Yes){forceRestore=false;Lock(false);return;}
        }
        closing=true;Close();
    }
}
