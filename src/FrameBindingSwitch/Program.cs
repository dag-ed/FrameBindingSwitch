using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

partial class FrameBindingSwitch : Window, IDisposable {
    static bool test;
    const string InstanceName="Local\\FrameFingerSwitch438100";
    [DllImport("kernel32.dll")]static extern bool AttachConsole(uint id);
    [DllImport("kernel32.dll")]static extern bool AllocConsole();
    [DllImport("kernel32.dll")]static extern IntPtr GetConsoleWindow();
    [STAThread] static int Main(string[] args){
        string arg=args.Length==0?"":args[0];
        bool gui=arg==""||arg=="--auto"||arg=="--preview";
        if(!gui){
            if(!AttachConsole(uint.MaxValue)&&GetConsoleWindow()==IntPtr.Zero)AllocConsole();
            Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),Console.OutputEncoding){AutoFlush=true});
            Console.SetError(Console.Out);
        }
        try{
#if TEST_RUNNER
            if(arg=="--test"){Test(args[1]);return 0;}
#else
            if(arg=="--test")throw new ArgumentException("テストは build.ps1 または TestRunner.exe で実行してください。");
#endif
            if(arg=="--preview"){Preview();return 0;}
            if(arg=="--enable-startup"||arg=="--disable-startup"||arg=="--startup-status"){
                using(var input=new SteamInput())input.Startup(arg);
                return 0;
            }
            using(var mutex=new Mutex(false,InstanceName)){
                try{Check(mutex.WaitOne(0),"既に起動しています。通知領域の FrameBindingSwitch を開いてください。");}
                catch(AbandonedMutexException){}
                if(arg=="--setup"||arg=="--probe"){
                    using(var input=new SteamInput()){
                        input.Start(null);
                        if(arg=="--probe"){for(int i=0;i<100;i++){input.Poll();Thread.Sleep(20);}Console.WriteLine(Request("getactions.json?app_key=local.frameswitch"));return 0;}
                        Console.WriteLine("入力テスト専用。Esc で終了します。");
                        while(!input.Quitting&&(!Console.KeyAvailable || Console.ReadKey(true).Key!=ConsoleKey.Escape)){
                            int key=input.Poll();
                            if(key!=0)Console.WriteLine("受信  "+new[]{"","次のプロファイル","プロファイル 1","プロファイル 2"}[key]);
                            Thread.Sleep(15);
                        }
                    }
                    return 0;
                }
                try{Target(File.Exists(Settings)?File.ReadAllText(Settings):DefaultApp);}
                catch(InvalidDataException){throw;}
                catch(Exception ex){Target(DefaultApp);MessageBox.Show("対象設定を読み込めないため VRChat を使用します。\n"+ex.Message,"FrameBindingSwitch");}
                var desktop=new Application();
                desktop.ShutdownMode=ShutdownMode.OnMainWindowClose;
                desktop.Run(new FrameBindingSwitch(arg=="--auto"));
            }
            return 0;
        }catch(Exception e){
            if(gui&&arg!="--preview")MessageBox.Show(e.Message,"FrameBindingSwitch");
            else Console.Error.WriteLine(e);
            return 1;
        }
    }
}
