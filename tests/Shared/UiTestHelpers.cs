using System;
using System.Windows;
using System.Windows.Controls;

partial class FrameBindingSwitch {
    static void Click(Button b){
        Check(b.IsEnabled,"disabled button");
        b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }
    static async System.Threading.Tasks.Task Pump(FrameBindingSwitch f){
        var until=DateTime.Now.AddSeconds(5);
        while((f.busy||f.changingStartup)&&DateTime.Now<until){await System.Threading.Tasks.Task.Delay(10);}
        Check(!f.busy&&!f.changingStartup,"GUI timeout");
    }
}
