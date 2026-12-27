using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

partial class FrameBindingSwitch {
    Button controller,manageController;
    bool detected;
    string[] Shortcuts(){
        return Device==Frame?new[]{"View","Menu"}:Device==Index?new[]{T("LeftPad"),T("RightPad")}:null;
    }
    Button ControllerButton(){
        var b=Btn(Pair(Txt(DeviceName(Device),14,ink,true),Space(Glyph("down",16,muted),10)),ChooseController,true,T("Controller"));
        b.Height=54;b.MinWidth=173;b.MaxWidth=220;
        return b;
    }
    void ChooseController(){
        if(busy||editing)return;
        var field=Field(Device);
        var rows=Stack();
        string left=input.HandType(1),right=input.HandType(2);
        var hint=Txt(T("DetectHint"),13,muted);hint.TextWrapping=TextWrapping.Wrap;
        rows.Children.Add(hint);
        rows.Children.Add(Space(Cmd(T("Automatic")+(automatic?"  ✓":""),()=>SetController(PairType(input.HandType(1),input.HandType(2))??Device,true),true),0,10,0,10));
        foreach(string id in new[]{left,right,Frame,Index,"oculus_touch","vive_controller",Device}.Where(ValidDevice).Distinct()){
            string name=DeviceName(id)+(id==left||id==right?"  ·  "+T("Detected"):"");
            rows.Children.Add(Btn(Txt(name,14,id==Device?mint:ink),()=>SetController(id,false),false,id));
        }
        rows.Children.Add(Space(Txt(T("TypeId"),13,muted),0,16,0,6));
        rows.Children.Add(Pair(field,Space(Primary(T("Apply"),()=>SetController(field.Text.Trim(),false)),8)));
        field.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Enter)SetController(field.Text.Trim(),false);};
        var note=Txt(T("ControllerHelp"),13,muted);note.TextWrapping=TextWrapping.Wrap;
        rows.Children.Add(Space(note,0,14));
        Drawer(T("Controller"),rows,null);
    }
    static string PairType(string left,string right){
        return ValidDevice(left)&&left==right?left:null;
    }
    // Automatic selection is latched for the session. Never switch on a transient disconnect.
    bool DetectHands(){
        if(!automatic||detected||busy||editing||closing||!input.Listening)return false;
        string pair=PairType(input.HandType(1),input.HandType(2));
        if(pair==null)return false;
        detected=true;
        if(pair==Device||ownsSelection||File.Exists(Marker))return false;
        SetController(pair,true);
        return true;
    }
    void SetController(string id,bool auto){
        if(!ValidDevice(id)){Warn(T("InvalidDevice"));return;}
        detected=!auto||PairType(input.HandType(1),input.HandType(2))!=null;
        SaveTarget(App,id,auto);
    }
}
