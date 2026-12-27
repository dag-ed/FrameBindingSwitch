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
        if(arg=="--install-startup"||arg=="--remove-startup")return SetupRegistration(arg=="--remove-startup");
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
            if(arg=="--test")throw new ArgumentException(T("TestCommand"));
#endif
            if(arg=="--preview"){Preview();return 0;}
            UseLanguage(ReadPreferences().Language);
            if(arg=="--enable-startup"||arg=="--disable-startup"||arg=="--startup-status"){
                using(var input=new SteamInput())input.Startup(arg);
                return 0;
            }
            using(var mutex=new Mutex(false,InstanceName)){
                try{Check(mutex.WaitOne(0),T("AlreadyRunning"));}
                catch(AbandonedMutexException){}
                if(arg=="--setup"||arg=="--probe"){
                    using(var input=new SteamInput()){
                        input.Start(null);
                        if(arg=="--probe"){for(int i=0;i<100;i++){input.Poll();Thread.Sleep(20);}Console.WriteLine(Request("getactions.json?app_key=local.frameswitch"));return 0;}
                        Console.WriteLine(T("InputTest"));
                        while(!input.Quitting&&(!Console.KeyAvailable || Console.ReadKey(true).Key!=ConsoleKey.Escape)){
                            int key=input.Poll();
                            if(key!=0)Console.WriteLine(T("Received")+new[]{"",T("NextProfile"),T("FirstProfile"),T("SecondProfile")}[key]);
                            Thread.Sleep(15);
                        }
                    }
                    return 0;
                }
                LoadDevice();
                try{Target(File.Exists(Settings)?File.ReadAllText(Settings):DefaultApp);}
                catch(InvalidDataException){throw;}
                catch(Exception ex){Target(DefaultApp);MessageBox.Show(T("TargetFallback")+ex.Message,"FrameBindingSwitch");}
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
