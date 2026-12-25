using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class FrameBindingSwitch {
    static void Shot(FrameworkElement view,string path){
        view.UpdateLayout();
        var bmp=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
        bmp.Render(view);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var file=File.Create(path))png.Save(file);
    }
    static void Preview(){
        test=true;home=Path.Combine(Path.GetTempPath(),"FramePreview-"+Guid.NewGuid().ToString("N"));Target(DefaultApp);
        using(var f=new FrameBindingSwitch(false)){
            f.ShowInTaskbar=false;f.Opacity=0;f.Show();f.connected=true;f.ShowLink();
            f.buttons.Text="受付中    次へ";f.ShowStartup(true);
            mode=1;displayMode="指追従";profileName="VRChat  /  Frame Controller";ownsSelection=true;
            f.Render();f.Lock(false);Shot(f.shell,"preview.png");
            f.Navigate(1);f.Edit(1);Shot(f.shell,"editor-preview.png");
            f.Dismiss();f.Navigate(2);Shot(f.shell,"input-preview.png");
            f.Navigate(3);Shot(f.shell,"settings-preview.png");
            f.Close();
        }
    }
}
