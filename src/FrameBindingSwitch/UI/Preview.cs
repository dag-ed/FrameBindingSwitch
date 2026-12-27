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
        foreach(string language in new[]{"ja","en"}){
            UseLanguage(language);
            PreviewLanguage(language=="ja"?"":"en-");
        }
    }
    static void PreviewLanguage(string prefix){
        test=true;home=Path.Combine(Path.GetTempPath(),"FramePreview-"+Guid.NewGuid().ToString("N"));Target(DefaultApp,Frame);
        Save(PrefFile,json.Serialize(new Preferences{Language=prefix==""?"ja":"en"}));
        using(var f=new FrameBindingSwitch(false)){
            f.ShowInTaskbar=false;f.Opacity=0;f.Show();f.connected=true;f.ShowLink();
            f.buttons.Text=T("Listening")+T("Next");f.ShowStartup(true);
            mode=1;displayMode=T("Tracking");profileName="VRChat  /  Frame Controller";ownsSelection=true;
            f.Render();f.Lock(false);Shot(f.shell,prefix+"preview.png");
            f.Navigate(1);f.Edit(1);Shot(f.shell,prefix+"editor-preview.png");
            f.Dismiss();f.Navigate(2);Shot(f.shell,prefix+"input-preview.png");
            f.Navigate(3);Shot(f.shell,prefix+"settings-preview.png");
            Target(DefaultApp,Index);
            mode=1;displayMode=T("Tracking");profileName="VRChat  /  Valve Index";
            ownsSelection=true;f.BuildDesktop();f.Navigate(0);f.Lock(false);
            Shot(f.shell,prefix+"index-preview.png");
            f.Navigate(2);Shot(f.shell,prefix+"index-input-preview.png");f.Navigate(0);
            f.ChooseController();Shot(f.shell,prefix+"controller-preview.png");
            f.Close();
        }
        File.Delete(PrefFile);Directory.Delete(home);
    }
}
