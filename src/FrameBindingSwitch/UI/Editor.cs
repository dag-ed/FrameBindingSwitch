using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.IO;

partial class FrameBindingSwitch {
    TextBox nameField,bindingField;
    string selectedIcon;
    int bindingKind;
    TextBox Field(string value){
        return new TextBox{Text=value,Foreground=ink,Background=panel,BorderBrush=line,CaretBrush=ink,MinHeight=36};
    }
    void Drawer(string title,FrameworkElement fields,UIElement actions){
        editing=true;
        var content=new DockPanel();
        var header=Space(Pair(Txt(title,18,ink,true),Tool("close",T("Close"),Dismiss)),0,0,0,15);
        DockPanel.SetDock(header,Dock.Top);content.Children.Add(header);
        if(actions!=null){
            DockPanel.SetDock(actions,Dock.Bottom);content.Children.Add(actions);
        }
        content.Children.Add(Scroll(fields));
        var drawer=Box(content,bg,22,0);drawer.Width=Math.Min(435,Math.Max(320,Width));drawer.HorizontalAlignment=HorizontalAlignment.Right;
        shade.Child=drawer;shade.Visibility=Visibility.Visible;
        ((UIElement)shell.Children[0]).IsEnabled=false;
        KeyboardNavigation.SetTabNavigation(drawer,KeyboardNavigationMode.Cycle);
    }
    protected override void OnPreviewKeyDown(KeyEventArgs e){
        if(e.Key==Key.Escape&&editing&&shade.IsEnabled){Dismiss();e.Handled=true;return;}
        base.OnPreviewKeyDown(e);
    }
    void Dismiss(){
        if(!shade.IsEnabled)return;
        editing=false;shade.Child=null;shade.Visibility=Visibility.Collapsed;
        ((UIElement)shell.Children[0]).IsEnabled=true;
    }
    void ChooseApp(){
        if(busy||editing)return;
        var field=Field("");
        var results=Stack();
        Action search=delegate{
            results.Children.Clear();
            foreach(var name in keys.Keys.Where(n=>n.IndexOf(field.Text,StringComparison.OrdinalIgnoreCase)>=0)){
                string value=name;
                var b=Btn(Txt(value,14,keys[value]==App?mint:ink),()=>SaveTarget(value),false,value);
                results.Children.Add(b);
            }
        };
        field.TextChanged+=delegate{search();};
        field.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Enter)SaveTarget(field.Text);};
        search();
        Drawer(T("TargetApp"),Stack(Txt(T("SearchHint"),13,muted),
            Space(Pair(field,Space(Primary(T("Apply"),()=>SaveTarget(field.Text)),8)),0,8,0,15),results),null);
        field.Focus();
    }
    void ManagePage(){
        manageTarget=AppButton();manageController=ControllerButton();management=Stack();
        AddPage(Stack(Pair(manageTarget,Space(manageController,10)),management));
    }
    void ListProfiles(){
        management.Children.Clear();flags.Clear();
        management.Children.Add(Space(Pair(Txt(T("Order"),16,ink,true),Primary(T("New"),()=>Edit(-1))),0,20,0,10));
        for(int i=0;i<profiles.Count;i++){
            int n=i;var p=profiles[i];
            var flag=Txt("",12,mint);flags.Add(flag);
            var more=Tool("more",T("Actions"),()=>ProfileMenu(n));
            var desc=Stack(Txt(p.Name(),15,ink,true),Txt(KindLabel(p),12,muted));
            var grip=Space(Glyph("grip",20,muted),0,0,10);grip.Cursor=Cursors.SizeNS;
            grip.MouseMove+=delegate(object sender,MouseEventArgs e){
                if(e.LeftButton==MouseButtonState.Pressed)DragDrop.DoDragDrop(grip,new DataObject("FrameBindingSwitch.Profile",n),DragDropEffects.Move);
            };
            var leading=Row(grip,Space(Txt((n+1).ToString("00"),13,muted),0,0,12),Glyph(Symbol(p),23));
            var row=Box(Pair(Pair(Btn(desc,()=>Edit(n),false,p.Name()),leading,true),Row(flag,more)),panel,10);
            row.AllowDrop=true;
            row.Drop+=delegate(object sender,DragEventArgs e){
                object from=e.Data.GetData("FrameBindingSwitch.Profile");
                if(from is int)MoveProfile((int)from,n);
            };
            management.Children.Add(Space(row,0,0,0,6));
        }
        var tip=Txt(T("Reorder"),13,muted);tip.TextWrapping=TextWrapping.Wrap;
        management.Children.Add(Space(tip,0,8,0,14));
        if(Presets().Any(p=>!profiles.Any(x=>x.Binding==p.Binding)))
            management.Children.Add(Cmd(T("AddPresets"),AddPresets,true,"plus"));
    }
    string KindLabel(Profile p){
        return p.Binding==With?T("AutoOn"):p.Binding==Without?T("AutoOff"):T("Existing");
    }
    void ProfileMenu(int i){
        var menu=new ContextMenu{Background=panel,Foreground=ink,BorderBrush=line};
        Action<string,Action,bool> add=(title,action,enabled)=>{
            var item=new MenuItem{Header=title,IsEnabled=enabled};
            item.Click+=delegate{if(!busy&&!editing&&i<profiles.Count)action();};
            menu.Items.Add(item);
        };
        add(T("Apply"),()=>Run(SlotKey(i)),verified);
        add(T("Edit"),()=>Edit(i),true);
        add(T("Duplicate"),()=>Edit(i,true),true);
        add(T("MoveUp"),()=>MoveProfile(i,i-1),i>0);
        add(T("MoveDown"),()=>MoveProfile(i,i+1),i+1<profiles.Count);
        add(T("Delete"),delegate{
            if(MessageBox.Show(this,String.Format(T("ConfirmDelete"),profiles[i].Name()),Title,MessageBoxButton.YesNo)==MessageBoxResult.Yes)
                DeleteProfile(i);
        },true);
        menu.IsOpen=true;
    }
    void MoveProfile(int from,int to){
        if(from==to||from<0||from>=profiles.Count||to<0||to>=profiles.Count)return;
        var list=new List<Profile>(profiles);var p=list[from];list.RemoveAt(from);list.Insert(to,p);Commit(list);
    }
    void DeleteProfile(int index){
        var list=new List<Profile>(profiles);list.RemoveAt(index);Commit(list);
    }
    void AddPresets(){
        var list=new List<Profile>(profiles);
        foreach(var p in Presets())if(!list.Any(x=>x.Binding==p.Binding))list.Add(p);
        Commit(list);
    }
    void Commit(List<Profile> list){
        if(busy||closing)return;
        try{
            var previous=mode>=0&&mode<profiles.Count?profiles[mode]:null;
            SaveProfiles(list);
            mode=previous==null?-1:list.FindIndex(p=>Same(p.Binding,previous.Binding));
            if(verified)displayMode=mode>=0?profiles[mode].Name():T("Unlisted");
            Dismiss();ShowChoices();
            if(verified)Render();
            nextRead=DateTime.MinValue;
        }catch(Exception e){Warn(e.Message);}
    }
    void Edit(int index,bool copy=false){
        if(busy||editing)return;
        var p=index<0?new Profile{Label="",Binding="",Icon="pad"}:profiles[index];
        nameField=Field(p.Name()+(copy?T("Copy"):""));nameField.MaxLength=32;
        selectedIcon=Symbol(p);
        var iconName=Txt("",12,mint);
        var fields=Stack(Txt(T("DisplayName")),Space(nameField,0,6,0,13),Pair(Txt(T("Icon")),iconName));
        var icons=new List<Button>();
        foreach(var group in groups){
            fields.Children.Add(Space(Txt(group[0],12,muted),0,6,0,4));
            var grid=new UniformGrid{Columns=6};
            foreach(string entry in group.Skip(1)){
                string[] pair=entry.Split(':');
                string id=pair[0];
                var b=Space(Btn(null,()=>{},true,pair[1]),0,0,5);
                b.Tag=id;b.Padding=new Thickness(2,6,2,6);
                b.Click+=delegate{selectedIcon=id;UpdateIcons(icons,iconName);};
                icons.Add(b);grid.Children.Add(b);
            }
            fields.Children.Add(grid);
        }
        UpdateIcons(icons,iconName);
        bindingField=Field(Generated(p.Binding)?"":p.Binding);
        var fileFields=Stack(Space(Txt(T("BindingHint"),12,muted),0,8,0,5),bindingField,
            Space(Row(Cmd(T("Capture"),ReadCurrent,true),Space(Cmd(T("Browse"),Browse,true),6)),0,7));
        var kind=Cmd("",()=>{},true);
        Action<int> select=k=>{
            bindingKind=k;kind.Content=Pair(Txt(new[]{T("ExistingSteam"),T("AutoOff"),T("AutoOn")}[k]),Glyph("down",15));
            fileFields.Visibility=k==0?Visibility.Visible:Visibility.Collapsed;
        };
        kind.Click+=delegate{
            var popup=new ContextMenu{Background=panel,Foreground=ink,PlacementTarget=kind,Placement=PlacementMode.Bottom};
            int i=0;
            foreach(var label in new[]{T("ExistingSteam"),T("AutoOff"),T("AutoOn")}){
                int k=i++;var item=new MenuItem{Header=label};
                item.Click+=delegate{select(k);};popup.Items.Add(item);
            }
            popup.IsOpen=true;
        };
        select(p.Binding==With?2:p.Binding==Without?1:0);
        fields.Children.Add(Space(Txt(T("Destination")),0,15,0,6));fields.Children.Add(kind);fields.Children.Add(fileFields);
        var note=Txt(copy?T("CopyHint"):T("GeneratedHint"),12,muted);
        note.TextWrapping=TextWrapping.Wrap;fields.Children.Add(Space(note,0,10));
        var actions=Row(Cmd(T("Cancel"),Dismiss),Space(Primary(T("Save"),()=>SaveEntry(copy?-1:index)),8));
        actions.HorizontalAlignment=HorizontalAlignment.Right;
        Drawer(index<0||copy?T("CreateProfile"):T("EditProfile"),fields,Space(actions,0,15));
    }
    void UpdateIcons(List<Button> icons,TextBlock label){
        foreach(var b in icons){
            bool on=(string)b.Tag==selectedIcon;
            b.Background=on?tint:panel;b.BorderBrush=on?mint:line;
            b.Content=Glyph((string)b.Tag,20,on?mint:ink);
            if(on)label.Text=(string)b.ToolTip;
        }
    }
    void SaveEntry(int index){
        try{
            var entry=new Profile{Label=nameField.Text.Trim(),Icon=selectedIcon,
                Binding=bindingKind==1?Without:bindingKind==2?With:BindingUrl(bindingField.Text)};
            if(index>=0&&profiles[index].DefaultLabel&&profiles[index].Binding==entry.Binding&&profiles[index].Name()==entry.Label)
                entry.DefaultLabel=true;
            if(!Generated(entry.Binding)&&new Uri(entry.Binding).IsFile)CheckedBinding(entry.Binding);
            var list=new List<Profile>(profiles);
            if(index<0)list.Add(entry);else list[index]=entry;
            Commit(list);
        }catch(Exception e){Warn(e.Message);}
    }
    void Browse(){
        var dialog=new Microsoft.Win32.OpenFileDialog{Filter=T("FileFilter")};
        if(dialog.ShowDialog(this)==true)bindingField.Text=dialog.FileName;
    }
    async void ReadCurrent(){
        shade.IsEnabled=false;
        try{
            string url=await Task.Run(()=>BindingUrl(Current()));
            if(!disposed)bindingField.Text=url;
        }catch(Exception e){Warn(e.Message);}
        finally{shade.IsEnabled=true;}
    }
}
