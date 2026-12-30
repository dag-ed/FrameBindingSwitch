using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Shell;
using Shape=System.Windows.Shapes;
using Forms=System.Windows.Forms;

partial class FrameBindingSwitch {
    static string[][] groups {get{return new[]{
        new[]{T("Devices"),"pad:"+T("Gamepad"),"hand:"+T("Hand"),"headset:"+T("Headset"),"keyboard:"+T("Keyboard"),"mouse:"+T("Mouse"),"aim:"+T("Aim")},
        new[]{T("Media"),"cam:"+T("Camera"),"video:"+T("Video"),"mic:"+T("Mic"),"music:"+T("Music"),"chat:"+T("Chat"),"people:"+T("People")},
        new[]{T("Symbols"),"layers:"+T("Layers"),"star:"+T("Star"),"heart:"+T("Heart"),"bolt:"+T("Bolt"),"moon:"+T("Moon"),"home:"+T("House")},
    };}}
    static readonly Dictionary<string,string> glyphs=new Dictionary<string,string>{
        {"home","M3 10 12 3l9 7v10a1 1 0 0 1-1 1h-5v-7H9v7H4a1 1 0 0 1-1-1Z"},
        {"layers","M2 7l10-5 10 5-10 5Z M2 12l10 5 10-5 M2 17l10 5 10-5"},
        {"pad","M8 6h8c3 0 4 2 5 6l1 5c.5 4-3 4-5 1l-2-2H9l-2 2c-2 3-5.5 3-5-1l1-5q1-6 5-6 M6 11h4 M8 9v4 M15 12h.2 M18 10h.2"},
        {"gear","M10 2h4l.6 2.5 2 .9 2.4-1 2.2 3.4-1.8 1.9.3 2.3 2.3 1.5-1.4 4-2.7-.2-1.7 1.6-.1 2.5-4.1.6-1.2-2.3-2.4-.7-2.1 1.3-3-3 1.3-2.2-.6-2.2-2.3-1.3.7-4 2.6-.2 1.5-1.6-.1-2.5z M15.8 12a3.8 3.8 0 1 1-7.6 0 3.8 3.8 0 0 1 7.6 0"},
        {"tray","M3 5h18v13H3z M8 21h8 M12 17v-6m-3 3 3-3 3 3"},
        {"down","M5 9l7 7 7-7"},
        {"right","m9 5 7 7-7 7"},
        {"check","m5 12 5 5L20 7"},
        {"undo","M8 4 3 9l5 5 M3 9h11a6 6 0 1 1 0 12h-4"},
        {"hand","M6.5 13V5a1.5 1.5 0 1 1 3 0v6-8a1.5 1.5 0 0 1 3 0v8-7a1.5 1.5 0 0 1 3 0v8-5a1.5 1.5 0 0 1 3 0v8c0 9-9 9-12 5l-5-7q-1-3 2-2l3 3"},
        {"cam","M3 7h4l2-3h6l2 3h4v13H3z M16 13a4 4 0 1 0-8 0 4 4 0 1 0 8 0"},
        {"plus","M12 5v14M5 12h14"},
        {"close","M5 5 19 19M5 19 19 5"},
        {"min","M4 12h16"},
        {"max","M5 5h14v14H5z"},
        {"edit","M4 16 17 3l4 4L8 20l-5 1zM14 6l4 4"},
        {"more","M5 12h.4m6.4 0h.4m6.4 0h.4"},
        {"out","M10 5H4v15h15v-6M13 3h8v8M21 3 10 14"},
        {"grip","M9 5h.2m5.8 0h.2M9 12h.2m5.8 0h.2M9 19h.2m5.8 0h.2"},
        {"headset","M5 5h14q3 0 3 3v8q0 3-3 3h-3l-3-3h-2l-3 3H5q-3 0-3-3V8q0-3 3-3z M6 10v3 M18 10v3"},
        {"keyboard","M2 5h20v14H2z M6 9h.2m3.8 0h.2m3.8 0h.2m3.8 0h.2 M6 12h.2m3.8 0h.2m3.8 0h.2m3.8 0h.2 M8 15h8"},
        {"mouse","M5 9a7 7 0 0 1 14 0v6a7 7 0 0 1-14 0z M12 6v4"},
        {"aim","M20 12a8 8 0 1 1-16 0 8 8 0 1 1 16 0 M12 1v6m0 10v6M1 12h6m10 0h6"},
        {"video","M2 6h13v12H2z M15 10l7-4v12l-7-4z"},
        {"mic","M9 5a3 3 0 0 1 6 0v6a3 3 0 0 1-6 0z M5 10v1a7 7 0 0 0 14 0v-1M12 18v4m-4 0h8"},
        {"music","M9 17V5l11-2v12M9 17a3 3 0 1 1-6 0 3 3 0 1 1 6 0 M20 15a3 3 0 1 1-6 0 3 3 0 1 1 6 0"},
        {"chat","M21 5v12H9l-6 4V5z M7 10h10m-10 3h6"},
        {"people","M13 8a4 4 0 1 1-8 0 4 4 0 1 1 8 0M2 21a7 6 0 0 1 14 0M16 4a4 4 0 0 1 0 8m2 3q4 1 4 6"},
        {"star","M12 2l3 6.5 7 1-5 5 1.2 7L12 18l-6.2 3.5 1.2-7-5-5 7-1Z"},
        {"heart","M12 21 3 12Q-1 5 6 4q4-1 6 3 2-4 6-3 7 1 3 8Z"},
        {"bolt","M14 2 4 14h7l-1 8 10-12h-7z"},
        {"moon","M21 14A9.5 9.5 0 0 1 10 3a9.5 9.5 0 1 0 11 11Z"},
        {"refresh","M21 10A9 9 0 1 0 19 18M21 4v6h-6"},
        {"logo","M3 13V4H19L15 8M21 11V20H5L9 16M8 12H16"}
    };
    static Brush Paint(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
    Brush bg,rail,panel,ink,muted,mint,line,tint;
    Grid shell,body;
    Border shade;
    StackPanel choices,management;
    readonly List<Button> cards=new List<Button>();
    readonly List<Button> navigation=new List<Button>();
    readonly List<TextBlock> flags=new List<TextBlock>();
    Button target,manageTarget,refresh,restore,edit,startup;
    TextBlock link,status,info,buttons,caption,heading;
    Border graphic;
    Window quick;
    int page;
    string[] titles {get{return new[]{T("Home"),T("Profiles"),T("Input"),T("Settings")};}}
    static string Symbol(Profile p){
        return p.Icon!=null&&glyphs.ContainsKey(p.Icon)?p.Icon:p.Binding==With?"hand":p.Binding==Without?"pad":"layers";
    }
    static T Space<T>(T item,double left=0,double top=0,double right=0,double bottom=0) where T:FrameworkElement{
        item.Margin=new Thickness(left,top,right,bottom);return item;
    }
    TextBlock Txt(string s,double size=14,Brush color=null,bool bold=false){
        return new TextBlock{Text=s,FontSize=size,Foreground=color??ink,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
            TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center};
    }
    FrameworkElement Glyph(string id,double size=20,Brush color=null){
        var canvas=new Canvas{Width=24,Height=24};
        canvas.Children.Add(new Shape.Path{Data=Geometry.Parse(glyphs[id]),Stroke=color??ink,StrokeThickness=id=="more"||id=="grip"?3:id=="logo"?2.5:1.7,
            StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round});
        return new Viewbox{Width=size,Height=size,Child=canvas,VerticalAlignment=VerticalAlignment.Center};
    }
    static StackPanel Stack(params UIElement[] children){
        var s=new StackPanel();foreach(var c in children)if(c!=null)s.Children.Add(c);return s;
    }
    static StackPanel Row(params UIElement[] items){
        var r=Stack(items);r.Orientation=Orientation.Horizontal;r.VerticalAlignment=VerticalAlignment.Center;return r;
    }
    static DockPanel Pair(UIElement fill,UIElement side,bool left=false){
        var p=new DockPanel{VerticalAlignment=VerticalAlignment.Center};
        DockPanel.SetDock(side,left?Dock.Left:Dock.Right);p.Children.Add(side);p.Children.Add(fill);return p;
    }
    Border Box(UIElement item,Brush fill=null,double padding=14,double radius=10,bool outline=true){
        return new Border{Child=item,Background=fill??panel,BorderBrush=line,BorderThickness=new Thickness(outline?1:0),
            Padding=new Thickness(padding),CornerRadius=new CornerRadius(radius)};
    }
    Button Btn(UIElement child,Action action,bool framed=false,string tip=null){
        var b=new Button{Content=child,Foreground=ink,Background=framed?panel:Brushes.Transparent,BorderBrush=framed?line:Brushes.Transparent};
        if(tip!=null){b.ToolTip=tip;System.Windows.Automation.AutomationProperties.SetName(b,tip);}
        b.Click+=delegate{action();};return b;
    }
    Button Cmd(string label,Action action,bool framed=false,string icon=null,Brush color=null){
        var text=Txt(label,14,color);
        return Btn(icon==null?(UIElement)text:Row(Space(Glyph(icon,17,color),0,0,8),text),action,framed);
    }
    Button Primary(string label,Action action){
        var b=Cmd(label,action,false,null,bg);b.Background=mint;return b;
    }
    Button Tool(string id,string tip,Action action){
        var b=Btn(Glyph(id,17),action,false,tip);b.Padding=new Thickness(9);return b;
    }
    static ScrollViewer Scroll(UIElement content){
        return new ScrollViewer{Content=content,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,CanContentScroll=false};
    }
    void BuildDesktop(){
        bool light=prefs.Light;
        bg=Paint(light?"#F6F8FB":"#191E26");rail=Paint(light?"#E8EDF3":"#1E242E");
        panel=Paint(light?"#FFFFFF":"#252B35");ink=Paint(light?"#172635":"#F1F4F8");
        muted=Paint(light?"#566578":"#ABB4C2");mint=Paint(light?"#087763":"#62E6C8");
        line=Paint(light?"#CAD5DF":"#353C48");tint=Paint("#2055DCC2");
        Background=bg;Foreground=ink;
        WindowChrome.SetWindowChrome(this,new WindowChrome{CaptionHeight=43,CornerRadius=new CornerRadius(9),
            GlassFrameThickness=new Thickness(0),ResizeBorderThickness=new Thickness(5),UseAeroCaptionButtons=false});
        shell=new Grid{Background=bg};
        var frame=new DockPanel();
        var controls=Row(Tool("min",T("Minimize"),()=>WindowState=WindowState.Minimized),
            Tool("max",T("Maximize"),()=>WindowState=WindowState==WindowState.Normal?WindowState.Maximized:WindowState.Normal),
            Tool("close",T("Close"),Close));
        WindowChrome.SetIsHitTestVisibleInChrome(controls,true);
        var title=Box(Pair(Row(Space(Glyph("logo",26,mint),22,0,10),Txt("FrameBindingSwitch",16,ink,true)),Space(controls,0,0,8)),rail,0,0,false);
        title.Height=48;DockPanel.SetDock(title,Dock.Top);frame.Children.Add(title);
        var side=new DockPanel{Background=rail,Width=196,LastChildFill=false};
        navigation.Clear();
        string[] pict={"home","layers","pad","gear"};
        for(int i=0;i<4;i++){
            int n=i;
            var b=Btn(null,()=>Navigate(n));b.Padding=new Thickness(14,12,8,12);b.Tag=pict[i];
            navigation.Add(b);DockPanel.SetDock(b,i==3?Dock.Bottom:Dock.Top);
            side.Children.Add(Space(b,12,i==0?24:3,12,i==3?16:0));
        }
        var q=Space(Cmd(T("Quick"),Quick,false,"tray",muted),14,0,6,4);
        DockPanel.SetDock(q,Dock.Bottom);side.Children.Add(q);
        frame.Children.Add(side);
        frame.SizeChanged+=delegate{
            bool small=frame.ActualWidth<840;
            side.Width=small?64:196;
            q.Content=small?(UIElement)Glyph("tray",19,muted):Row(Space(Glyph("tray",17,muted),0,0,8),Txt(T("Quick"),14,muted));
            q.ToolTip=T("Quick");
            foreach(var b in navigation)((StackPanel)b.Content).Children[1].Visibility=small?Visibility.Collapsed:Visibility.Visible;
        };
        heading=Txt("",26,ink,true);link=Txt("",13,muted);
        body=new Grid();
        var content=new DockPanel();
        var top=Space(Pair(heading,link),30,22,30,16);
        DockPanel.SetDock(top,Dock.Top);content.Children.Add(top);content.Children.Add(body);
        frame.Children.Add(content);shell.Children.Add(frame);
        shade=new Border{Visibility=Visibility.Collapsed,Background=Paint("#85000000")};
        shade.MouseLeftButtonDown+=delegate(object s,MouseButtonEventArgs e){if(e.OriginalSource==shade)Dismiss();};
        shell.Children.Add(shade);Content=shell;
        HomePage();ManagePage();InputPage();SettingsPage();
        ShowChoices();Navigate(page);ShowLink();Lock(busy);
        if(verified)Render();else Error(T("WaitingHint"));
    }
    void AddPage(FrameworkElement p){body.Children.Add(Scroll(Space(p,30,0,30,22)));}
    void Navigate(int n){
        if(editing)return;
        page=n;heading.Text=titles[n];
        for(int i=0;i<4;i++){
            var b=navigation[i];var c=n==i?mint:muted;
            b.Background=n==i?tint:Brushes.Transparent;
            var label=Space(Txt(titles[i],14,c,true),14);
            if(ActualWidth>0&&ActualWidth<840)label.Visibility=Visibility.Collapsed;
            b.ToolTip=titles[i];b.Content=Row(Glyph((string)b.Tag,20,c),label);
            body.Children[i].Visibility=n==i?Visibility.Visible:Visibility.Collapsed;
        }
    }
    void ShowLink(){
        link.Text=connected?T("Connected"):serverSeen?T("Connecting"):T("Waiting");
        link.Foreground=connected?mint:muted;startup.IsEnabled=connected&&!busy&&!changingStartup;
    }
    Button AppButton(){
        var b=Btn(null,ChooseApp,true);b.Height=54;return b;
    }
    void AppTitle(Button b){
        b.Content=Pair(Pair(Txt(AppName(),16,ink,true),Space(Glyph(App==DefaultApp?"chat":"layers",23),0,0,14),true),
            Row(Space(Txt(T("TargetApp"),12,muted),0,0,13),Glyph("down",16,muted)));b.ToolTip=App;
    }
    void HomePage(){
        target=AppButton();controller=ControllerButton();
        status=Txt(T("Checking"),26,Brushes.White,true);
        var accent=Paint("#71E8CD");
        caption=Txt("",13,accent,true);
        graphic=new Border{Width=140,VerticalAlignment=VerticalAlignment.Center};
        var label=Stack(caption,Space(status,0,5,0,6),Row(Space(Glyph("pad",19,Brushes.LightGray),0,0,9),Txt(DeviceName(Device),13,Brushes.LightGray)));
        var dots=new DrawingBrush(new GeometryDrawing(Paint("#3871E8CD"),null,new EllipseGeometry(new Point(8,8),1,1))){
            TileMode=TileMode.Tile,ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,16,16),
            ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,16,16)};
        var layer=new Grid();
        layer.Children.Add(new Border{Background=dots,OpacityMask=new LinearGradientBrush(Colors.Transparent,Colors.White,0)});
        layer.Children.Add(Pair(label,graphic));
        var hero=Box(layer,new LinearGradientBrush(Color.FromRgb(33,49,58),Color.FromRgb(20,71,67),0),0,13);
        hero.Height=128;hero.Padding=new Thickness(23,0,23,0);hero.BorderBrush=Paint("#3A585B");
        edit=Cmd(T("Edit"),()=>Navigate(1),false,"edit",mint);
        choices=Stack();
        restore=Cmd(T("Restore"),()=>Run(4),false,"undo",muted);
        var chord=Shortcuts();
        var shortcut=chord==null?Cmd(T("NextProfile"),()=>Run(1),true):Btn(Row(Box(Txt(chord[0],12),panel,5,5),Txt("  +  ",13,muted),Box(Txt(chord[1],12),panel,5,5),
            Space(Txt(T("Next"),13,muted),10)),()=>Run(1),false,T("NextTip"));
        refresh=Tool("refresh",T("Refresh"),()=>Run(0));
        info=Txt("",12,muted);info.TextWrapping=TextWrapping.Wrap;
        var foot=Pair(shortcut,restore);
        AddPage(Stack(Pair(target,Space(controller,10)),Space(hero,0,15),Space(Pair(Txt(T("Profiles"),16,ink,true),edit),0,13,0,5),choices,
            Space(new Border{Background=line,Height=1},0,14,0,8),foot,Space(Pair(info,refresh),5,5,0,0)));
    }
    Button Choice(int n){return cards[n];}
    void ShowChoices(){
        AppTitle(target);AppTitle(manageTarget);
        cards.Clear();choices.Children.Clear();
        var tiles=new UniformGrid{Columns=2,Margin=new Thickness(-5,0,-5,0)};
        for(int i=0;i<profiles.Count;i++){
            int n=i;
            var b=Space(Btn(null,()=>Run(SlotKey(n)),true,profiles[i].Name()),5,5,5,5);
            b.Height=86;cards.Add(b);tiles.Children.Add(b);
        }
        if(cards.Count>0)choices.Children.Add(tiles);
        else choices.Children.Add(Txt(T("EmptyHint"),14,muted));
        ListProfiles();MarkChoice(verified?mode:-1);
    }
    void MarkChoice(int current){
        if(current>=profiles.Count)current=-1;
        caption.Text=current<0?T("Profiles"):T("ActiveProfile")+(current+1);
        graphic.Child=Glyph(current<0?"layers":Symbol(profiles[current]),72,Paint("#67D2BD"));
        for(int i=0;i<cards.Count;i++){
            bool active=i==current;
            var b=cards[i];var p=profiles[i];
            b.BorderBrush=active?mint:line;b.Background=active?tint:panel;
            var text=Stack(Txt((i+1).ToString("00"),12,muted),Space(Txt(p.Name(),16,ink,true),0,2));
            var icon=Box(Glyph(Symbol(p),23,active?mint:ink),active?tint:Paint("#218194AD"),9,9,false);
            b.Content=Pair(Pair(text,Space(icon,0,0,13),true),Txt(active?"✓":"",17,mint,true));
            flags[i].Text=active?T("Active"):"";
        }
        if(quick!=null)FillQuick();
    }
    void CloseQuick(){if(quick!=null)quick.Close();}
    void Quick(){
        if(disposed||closing||busy)return;
        if(editing){Reveal();return;}
        if(quick!=null){CloseQuick();return;}
        var w=new Window{Title=Title,Width=330,SizeToContent=SizeToContent.Height,WindowStyle=WindowStyle.None,
            ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,Topmost=true,Background=bg,FontFamily=FontFamily,FontSize=14,
            Resources=Resources,IsEnabled=!busy};
        quick=w;
        var mouse=Forms.Cursor.Position;
        var area=Forms.Screen.FromPoint(mouse).WorkingArea;
        var scale=System.Windows.Interop.HwndSource.FromHwnd(handle).CompositionTarget.TransformFromDevice;
        var end=scale.Transform(new Point(area.Right,area.Bottom));
        w.MaxHeight=area.Height*scale.M22-30;
        w.SizeChanged+=delegate{w.Left=end.X-w.ActualWidth-14;w.Top=end.Y-w.ActualHeight-14;};
        // Close also raises Deactivated. Detach the current panel before that notification.
        w.Closing+=delegate{if(quick==w)quick=null;};
        w.Deactivated+=delegate{if(quick==w)w.Close();};
        w.KeyDown+=delegate(object s,KeyEventArgs e){if(e.Key==Key.Escape)w.Close();};
        FillQuick();w.Show();w.Activate();
    }
    void FillQuick(){
        var p=Stack(Pair(Row(Space(Glyph("logo",23,mint),0,0,8),Txt(Title,16,ink,true)),Tool("gear",T("Settings"),()=>{Reveal();Navigate(3);})),
            Space(Txt(DeviceName(Device)+"  ·  "+link.Text,13,muted),0,3,0,12),Space(Cmd(AppName(),()=>{Reveal();ChooseApp();},true,"layers"),0,0,0,8));
        for(int i=0;i<profiles.Count;i++){
            int n=i;bool on=verified&&mode==i;
            var b=Cmd(profiles[i].Name()+(on?"   ✓":""),()=>Run(SlotKey(n)),false,Symbol(profiles[i]),on?mint:ink);
            b.IsEnabled=verified;if(on)b.Background=tint;p.Children.Add(b);
        }
        if(!verified)p.Children.Add(Txt(status.Text,13,muted));
        var back=Cmd(T("Restore"),()=>Run(4),false,"undo");
        back.IsEnabled=ownsSelection;
        p.Children.Add(Space(back,0,12));p.Children.Add(Cmd(T("OpenMain"),Reveal,false,"out"));
        quick.Content=Scroll(Box(p,bg,16));
    }
}
