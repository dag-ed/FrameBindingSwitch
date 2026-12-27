using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Ellipse=System.Windows.Shapes.Ellipse;

partial class FrameBindingSwitch {
    public sealed class Preferences {
        public bool Light,Minimize=true,RestoreOnExit=true,Feedback=true,IndexGestures;
        public string Language="auto";
        public int Power=45;
        public uint[] Modifiers={3,3,3,3};
        public uint[] Codes={120,121,122,123};
    }
    Preferences prefs=new Preferences();
    string[] actionNames {get{return new[]{T("NextProfile"),T("FirstProfile"),T("SecondProfile"),T("Quit")};}}
    Button[] shortcuts=new Button[4];
    static string PrefFile {get{return System.IO.Path.Combine(home,"desktop.json");}}
    static Preferences ReadPreferences(){
        if(File.Exists(PrefFile)){
            try{
                var p=json.Deserialize<Preferences>(File.ReadAllText(PrefFile));
                Check(p!=null&&p.Modifiers!=null&&p.Modifiers.Length==4&&p.Codes!=null&&p.Codes.Length==4&&
                    p.Modifiers.All(m=>m>0&&m<8)&&p.Codes.All(k=>k>0&&k<255)&&p.Power>=1&&p.Power<=100,T("InvalidSettings"));
                if(p.Language!="ja"&&p.Language!="en")p.Language="auto";
                return p;
            }catch(Exception ex){Console.Error.WriteLine(ex.Message);}
        }
        return new Preferences();
    }
    void LoadPreferences(){
        prefs=ReadPreferences();
        UseLanguage(prefs.Language);
        input.FeedbackEnabled=prefs.Feedback;input.Strength=prefs.Power;
    }
    void Store(){
        input.FeedbackEnabled=prefs.Feedback;input.Strength=prefs.Power;
        try{Save(PrefFile,json.Serialize(prefs));}catch(Exception e){Warn(e.Message);}
    }
    static string KeyLabel(uint modifiers,uint code){
        return ((modifiers&2)>0?"Ctrl+":"")+((modifiers&1)>0?"Alt+":"")+((modifiers&4)>0?"Shift+":"")+KeyInterop.KeyFromVirtualKey((int)code);
    }
    readonly string[] registeredKeys=new string[4];
    void ShowKey(int i){
        string label=registeredKeys[i]??T("NotRegistered");
        shortcuts[i].Content=Row(Txt(label,13),Space(Glyph("edit",15,muted),12));
    }
    void RegisterKeys(){
        for(int i=0;i<4;i++){
            uint mods=prefs.Modifiers[i],code=prefs.Codes[i];
            bool ok=test||handle==IntPtr.Zero||RegisterHotKey(handle,i+1,0x4000|mods,code);
            if(!ok){
                mods=6;code=(uint)(116+i);
                ok=RegisterHotKey(handle,i+1,0x4000|mods,code);
            }
            registeredKeys[i]=ok?KeyLabel(mods,code):null;
            ShowKey(i);
        }
    }
    void UpdateKeys(){
        if(handle!=IntPtr.Zero)for(int i=1;i<=4;i++)UnregisterHotKey(handle,i);
        RegisterKeys();Store();
    }
    void Capture(int index){
        if(busy)return;
        var field=Field(T("PressKeys"));field.IsReadOnly=true;
        uint mods=0,code=0;
        field.PreviewKeyDown+=delegate(object sender,KeyEventArgs e){
            e.Handled=true;
            Key k=e.Key==Key.System?e.SystemKey:e.Key;
            var m=Keyboard.Modifiers;
            if(m==ModifierKeys.None||m.HasFlag(ModifierKeys.Windows)||k==Key.LeftAlt||k==Key.RightAlt||
               k==Key.LeftCtrl||k==Key.RightCtrl||k==Key.LeftShift||k==Key.RightShift)return;
            mods=(uint)m;code=(uint)KeyInterop.VirtualKeyFromKey(k);
            field.Text=KeyLabel(mods,code);
        };
        var save=Primary(T("Save"),delegate{
            if(code==0)return;
            if(Enumerable.Range(0,4).Any(i=>i!=index&&prefs.Codes[i]==code&&prefs.Modifiers[i]==mods)){Warn(T("DuplicateKey"));return;}
            prefs.Codes[index]=code;prefs.Modifiers[index]=mods;UpdateKeys();Dismiss();
        });
        Drawer(actionNames[index],Stack(Txt(T("KeyHint"),13,muted),Space(field,0,15)),
            Row(Cmd(T("Cancel"),Dismiss),save));
        field.Focus();
    }
    void SetSwitch(Button b,bool on){
        var dot=new Ellipse{Width=14,Height=14,Fill=on?bg:muted,HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left};
        var track=Box(dot,on?mint:panel,3,14);track.BorderBrush=on?mint:muted;track.Width=44;
        b.Content=track;b.Padding=new Thickness(2);
        System.Windows.Automation.AutomationProperties.SetItemStatus(b,on?T("On"):T("Off"));
    }
    Button Switch(string title,bool initial,Action action){
        var b=Btn(null,action,false,title);SetSwitch(b,initial);return b;
    }
    UIElement Item(string title,UIElement control){
        return Space(Pair(Txt(title),control),3,5,3,5);
    }
    UIElement Option(string title,Func<bool> read,Action<bool> write){
        Button b=null;
        b=Switch(title,read(),delegate{write(!read());SetSwitch(b,read());Store();});
        return Item(title,b);
    }
    UIElement Group(string title,params UIElement[] rows){
        return Stack(Space(Txt(title,16,ink,true),0,6,0,10),Space(Box(Stack(rows),panel,12),0,0,0,18));
    }
    void InputPage(){
        buttons=Txt(T("WaitingInput"),13,muted);buttons.TextWrapping=TextWrapping.Wrap;
        var slider=new Slider{Width=110,Minimum=1,Maximum=100,Value=prefs.Power,IsSnapToTickEnabled=true,TickFrequency=1,VerticalAlignment=VerticalAlignment.Center};
        var percent=Txt(prefs.Power+"%",13);percent.Width=40;
        slider.ValueChanged+=delegate{
            prefs.Power=(int)slider.Value;input.Strength=prefs.Power;percent.Text=prefs.Power+"%";
        };
        slider.LostMouseCapture+=delegate{Store();};slider.KeyUp+=delegate{Store();};
        var pulse=Cmd(T("Test"),delegate{
            if(!input.Listening){Warn(T("CheckSteam"));return;}
            if(!prefs.Feedback){Warn(T("EnableHaptics"));return;}
            input.Feedback(1);
        },true);
        var rows=new StackPanel();
        for(int i=0;i<4;i++){
            int n=i;shortcuts[i]=Btn(null,()=>Capture(n),true,actionNames[n]);
            rows.Children.Add(Item(actionNames[n],shortcuts[i]));
        }
        if(handle==IntPtr.Zero)RegisterKeys();
        else for(int i=0;i<4;i++)ShowKey(i);
        rows.Children.Add(Cmd(T("ResetKeys"),delegate{
            var defaults=new Preferences();prefs.Modifiers=defaults.Modifiers;prefs.Codes=defaults.Codes;UpdateKeys();
        },false,"undo",mint));
        var hint=Txt(T("IndexHint"),13,muted);hint.TextWrapping=TextWrapping.Wrap;
        AddPage(Stack(Group(T("Controller"),Item(T("DefaultNext"),Txt(Device==Frame||Device==Index?String.Join(" + ",Shortcuts()):T("Assign"),14,mint,true)),buttons,
                Item(T("Bindings"),Cmd(T("Open"),()=>Open(Host+"/dashboard/controllerbinding.html"),true,"out"))),
            Device==Index?Group("VRChat · Valve Index",Option(T("IndexGestures"),()=>prefs.IndexGestures,x=>prefs.IndexGestures=x),hint):null,
            Group(T("Haptics"),Option(T("Vibrate"),()=>prefs.Feedback,x=>prefs.Feedback=x),
                Item(T("Strength"),Row(slider,Space(percent,10),pulse))),
            Group(T("Shortcuts"),rows)));
    }
    void Open(string path){
        try{Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}catch(Exception e){Warn(e.Message);}
    }
    Button languageButton;
    void ChangeLanguage(string language){
        if(busy||closing||editing||language==prefs.Language)return;
        prefs.Language=language;
        UseLanguage(language);
        Store();
        CloseQuick();
        LoadApps();
        if(verified)displayMode=mode>=0?profiles[mode].Name():T("Unlisted");
        BuildDesktop();
        if(tray.ContextMenuStrip!=null){
            tray.ContextMenuStrip.Items[0].Text=T("OpenTray");
            tray.ContextMenuStrip.Items[1].Text=T("Quit");
        }
        nextRead=DateTime.MinValue;
    }
    void LanguagePicker(){
        var menu=new ContextMenu{Background=panel,Foreground=ink,PlacementTarget=languageButton,Placement=PlacementMode.Bottom};
        foreach(string code in new[]{"auto","ja","en"}){
            var item=new MenuItem{Header=LanguageLabel(code),IsChecked=prefs.Language==code};
            item.Click+=delegate{ChangeLanguage(code);};
            menu.Items.Add(item);
        }
        menu.IsOpen=true;
    }
    static string LanguageLabel(string code){
        return code=="ja"?"日本語":code=="en"?"English":T("Automatic");
    }
    void SettingsPage(){
        languageButton=Btn(Row(Txt(LanguageLabel(prefs.Language)),Space(Glyph("down",14),12)),LanguagePicker,true,T("Language"));
        languageButton.IsEnabled=!busy;
        startup=Switch(T("Launch"),autoLaunch,ToggleStartup);
        AddPage(Stack(Group(T("Startup"),Item(T("Launch"),startup),
                Option(T("MinimizeTray"),()=>prefs.Minimize,x=>prefs.Minimize=x),
                Option(T("RestoreExit"),()=>prefs.RestoreOnExit,x=>prefs.RestoreOnExit=x)),
            Group(T("Appearance"),Item(T("Language"),languageButton),Option(T("Light"),()=>prefs.Light,delegate(bool x){
                prefs.Light=x;Dispatcher.BeginInvoke((Action)delegate{BuildDesktop();});
            })),
            Group(T("Troubleshooting"),Item(T("RefreshStatus"),Cmd(T("Refresh"),()=>{nextConnect=DateTime.MinValue;Run(0);},true,"refresh")),
                Item(T("Folder"),Cmd(T("Open"),delegate{try{Directory.CreateDirectory(root);Open(root);}catch(Exception e){Warn(e.Message);}},true,"out"))),
            Cmd(T("Quit"),RestoreAndQuit,true,"undo")));
    }
}
