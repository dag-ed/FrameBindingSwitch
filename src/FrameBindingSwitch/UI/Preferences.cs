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
        public bool Light,Minimize=true,RestoreOnExit=true,Feedback=true;
        public int Power=45;
        public uint[] Modifiers={3,3,3,3};
        public uint[] Codes={120,121,122,123};
    }
    Preferences prefs=new Preferences();
    readonly string[] actionNames={"次のプロファイル","プロファイル 1","プロファイル 2","元に戻して終了"};
    Button[] shortcuts=new Button[4];
    static string PrefFile {get{return System.IO.Path.Combine(home,"desktop.json");}}
    void LoadPreferences(){
        if(File.Exists(PrefFile)){
            try{
                var p=json.Deserialize<Preferences>(File.ReadAllText(PrefFile));
                Check(p!=null&&p.Modifiers!=null&&p.Modifiers.Length==4&&p.Codes!=null&&p.Codes.Length==4&&
                    p.Modifiers.All(m=>m>0&&m<8)&&p.Codes.All(k=>k>0&&k<255)&&p.Power>=1&&p.Power<=100,"デスクトップ設定が無効です。");
                prefs=p;
            }catch(Exception ex){Console.Error.WriteLine(ex.Message);}
        }
        input.FeedbackEnabled=prefs.Feedback;input.Strength=prefs.Power;
    }
    void Store(){
        input.FeedbackEnabled=prefs.Feedback;input.Strength=prefs.Power;
        try{Save(PrefFile,json.Serialize(prefs));}catch(Exception e){Warn(e.Message);}
    }
    static string KeyLabel(uint modifiers,uint code){
        return ((modifiers&2)>0?"Ctrl+":"")+((modifiers&1)>0?"Alt+":"")+((modifiers&4)>0?"Shift+":"")+KeyInterop.KeyFromVirtualKey((int)code);
    }
    void RegisterKeys(){
        keyHelp="";
        for(int i=0;i<4;i++){
            uint mods=prefs.Modifiers[i],code=prefs.Codes[i];
            bool ok=test||handle==IntPtr.Zero||RegisterHotKey(handle,i+1,0x4000|mods,code);
            if(!ok){
                mods=6;code=(uint)(116+i);
                ok=RegisterHotKey(handle,i+1,0x4000|mods,code);
            }
            string label=ok?KeyLabel(mods,code):"未登録";
            shortcuts[i].Content=Row(Txt(label,13),Space(Glyph("edit",15,muted),12));
            keyHelp+=actionNames[i]+" "+label+"  ";
        }
    }
    void UpdateKeys(){
        if(handle!=IntPtr.Zero)for(int i=1;i<=4;i++)UnregisterHotKey(handle,i);
        RegisterKeys();Store();
    }
    void Capture(int index){
        if(busy)return;
        var field=Field("キーを押してください");field.IsReadOnly=true;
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
        var save=Primary("保存",delegate{
            if(code==0)return;
            if(Enumerable.Range(0,4).Any(i=>i!=index&&prefs.Codes[i]==code&&prefs.Modifiers[i]==mods)){Warn("同じキーが登録されています。");return;}
            prefs.Codes[index]=code;prefs.Modifiers[index]=mods;UpdateKeys();Dismiss();
        });
        Drawer(actionNames[index],Stack(Txt("Ctrl・Alt・Shift のいずれかを含めてください。",13,muted),Space(field,0,15)),
            Row(Cmd("キャンセル",Dismiss),save));
        field.Focus();
    }
    void SetSwitch(Button b,bool on){
        var dot=new Ellipse{Width=14,Height=14,Fill=on?bg:muted,HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left};
        var track=Box(dot,on?mint:panel,3,14);track.BorderBrush=on?mint:muted;track.Width=44;
        b.Content=track;b.Padding=new Thickness(2);
        System.Windows.Automation.AutomationProperties.SetItemStatus(b,on?"オン":"オフ");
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
        buttons=Txt("接続待ち",13,muted);buttons.TextWrapping=TextWrapping.Wrap;
        var slider=new Slider{Width=110,Minimum=1,Maximum=100,Value=prefs.Power,IsSnapToTickEnabled=true,TickFrequency=1,VerticalAlignment=VerticalAlignment.Center};
        var percent=Txt(prefs.Power+"%",13);percent.Width=40;
        slider.ValueChanged+=delegate{
            prefs.Power=(int)slider.Value;input.Strength=prefs.Power;percent.Text=prefs.Power+"%";
        };
        slider.LostMouseCapture+=delegate{Store();};slider.KeyUp+=delegate{Store();};
        var pulse=Cmd("テスト",delegate{
            if(!input.Listening){Warn("SteamVR の接続を確認してください。");return;}
            if(!prefs.Feedback){Warn("振動を有効にしてください。");return;}
            input.Feedback(1);
        },true);
        var rows=new StackPanel();
        for(int i=0;i<4;i++){
            int n=i;shortcuts[i]=Btn(null,()=>Capture(n),true,actionNames[n]);
            rows.Children.Add(Item(actionNames[n],shortcuts[i]));
        }
        if(handle==IntPtr.Zero)RegisterKeys();
        else for(int i=0;i<4;i++)shortcuts[i].Content=Txt(KeyLabel(prefs.Modifiers[i],prefs.Codes[i]));
        rows.Children.Add(Cmd("既定のキーに戻す",delegate{
            var defaults=new Preferences();prefs.Modifiers=defaults.Modifiers;prefs.Codes=defaults.Codes;UpdateKeys();
        },false,"undo",mint));
        AddPage(Stack(Group("コントローラー",Item("次のプロファイル（初期設定）",Txt("View  +  Menu",14,mint,true)),buttons,
                Item("SteamVR バインド設定",Cmd("開く",()=>Open(Host+"/dashboard/controllerbinding.html"),true,"out"))),
            Group("振動フィードバック",Option("切り替え時に振動する",()=>prefs.Feedback,x=>prefs.Feedback=x),
                Item("振動の強さ",Row(slider,Space(percent,10),pulse))),
            Group("キーボードショートカット",rows)));
    }
    void Open(string path){
        try{Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}catch(Exception e){Warn(e.Message);}
    }
    void SettingsPage(){
        startup=Switch("SteamVR と同時に起動",autoLaunch,ToggleStartup);
        AddPage(Stack(Group("起動と終了",Item("SteamVR と同時に起動",startup),
                Option("閉じるときに通知領域に格納",()=>prefs.Minimize,x=>prefs.Minimize=x),
                Option("終了時に元のバインドを復元",()=>prefs.RestoreOnExit,x=>prefs.RestoreOnExit=x)),
            Group("外観",Option("ライトテーマ",()=>prefs.Light,delegate(bool x){
                prefs.Light=x;Dispatcher.BeginInvoke((Action)delegate{BuildDesktop();if(handle!=IntPtr.Zero)UpdateKeys();});
            })),
            Group("トラブルシューティング",Item("SteamVR の状態を更新",Cmd("更新",()=>{nextConnect=DateTime.MinValue;Run(0);},true,"refresh")),
                Item("設定フォルダー",Cmd("開く",delegate{try{Directory.CreateDirectory(root);Open(root);}catch(Exception e){Warn(e.Message);}},true,"out"))),
            Cmd("元に戻して終了",RestoreAndQuit,true,"undo")));
    }
}
