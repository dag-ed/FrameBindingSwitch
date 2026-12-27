using System;
using System.Diagnostics;
using System.Windows;
using System.IO;
using System.Threading.Tasks;
partial class FrameBindingSwitch {
    class Lab {
        static async Task Press(string path,string[] lines,int side,int ms){
            var held=(string[])lines.Clone();
            held[side]=held[side].Substring(0,held[side].Length-3)+(side==1?"1 0":"0 1");
            try{File.WriteAllLines(path,held);await Task.Delay(ms);}
            finally{File.WriteAllLines(path,lines);}
        }
        static async Task Hold(string path,string[] lines,int mask,int ms){
            var held=(string[])lines.Clone();
            for(int i=0;i<2;i++)held[i]+=" "+((mask>>i)&1);
            File.WriteAllLines(path,held);
            await Task.Delay(ms);
        }
        static void Pulses(string log,ref int skip,int count,string duration){
            var events=File.Exists(log)?File.ReadAllLines(log):new string[0];
            foreach(string side in new[]{"L","R"}){
                int found=0;
                long last=0;
                for(int i=skip;i<events.Length;i++){
                    var fields=events[i].Split(' ');
                    if(fields[1]!=side)continue;
                    // SteamVR emits its own 20 Hz press/release clicks on Index pads.
                    if(Device==Index&&fields[2]=="0.000"&&fields[3]=="20.0")continue;
                    long tick=long.Parse(fields[0]);
                    Check(fields[2]==duration && (found==0||tick-last>=80),"pulse "+events[i]);
                    last=tick;found++;
                }
                Check(found==count,side+" pulses "+found+" expected "+count);
            }
            skip=events.Length;
        }
        static async Task Chord(FrameBindingSwitch f,string path,string[] lines){
            Check(f.input.Mask==1&&mode==0,"initial mask="+f.input.Mask+" mode="+mode);
            string log=path+".haptics";
            int skip=File.Exists(log)?File.ReadAllLines(log).Length:0;
            if(Device==Index){
                var touched=(string[])lines.Clone();
                for(int i=0;i<2;i++)touched[i]+=" 2";
                File.WriteAllLines(path,touched);await Task.Delay(500);
                await Hold(path,lines,0,400);await Pump(f);
                Check(mode==0,"touch only");Pulses(log,ref skip,0,"");
                Console.WriteLine("touch only PASS");
                Check(!f.prefs.IndexGestures,"default option");
                f.prefs.IndexGestures=true;
            }
            foreach(int side in new[]{1,2}){
                await Hold(path,lines,side,300);await Hold(path,lines,0,300);
            }
            await Pump(f);Check(mode==0,"single");Pulses(log,ref skip,0,"");
            Console.WriteLine("single buttons PASS");
            foreach(int side in new[]{1,2,0,0}){
                int want=1-mode;
                await Hold(path,lines,side,220);
                await Hold(path,lines,3,side==1?1200:300);
                await Hold(path,lines,0,600);await Pump(f);
                Check(mode==want&&Same(Current(),want==1?fingers:normal),"chord "+side+" "+f.info.Text);
                if(Device==Index){
                    string data=File.ReadAllText(new Uri(Current()).LocalPath);
                    int count=data.Split(new[]{"gesture_activator_index"},StringSplitOptions.None).Length-1;
                    Check(count==(want==0&&f.prefs.IndexGestures?6:0),"gesture count "+count);
                    if(want==0)f.prefs.IndexGestures=false;
                }
                Pulses(log,ref skip,want+1,"0.055");
                Console.WriteLine("chord first="+side+" mode="+mode+" PASS");
            }
            f.Run(2);await Pump(f);f.Run(0);await Pump(f);await Task.Delay(400);
            Pulses(log,ref skip,0,"");
            profiles.Insert(1,new Profile{Label="missing",Binding=Path.Combine(Path.GetDirectoryName(path),"intentionally-missing.json")});
            f.ShowChoices();
            try{
                await Hold(path,lines,3,350);await Hold(path,lines,0,600);await Pump(f);
                Check(Same(Current(),normal)&&f.status.Text==T("Unknown"),"failed switch");
                Pulses(log,ref skip,1,"0.300");
                Console.WriteLine("no-op and failure PASS");
            }finally{profiles.RemoveAt(1);f.ShowChoices();}
            string extra=Url(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"external.json"));
            profiles.Add(new Profile{Label="third",Binding=extra});
            f.ShowChoices();
            try{
                f.Run(SlotKey(2));await Pump(f);await Task.Delay(650);
                Check(mode==2&&Same(Current(),extra),"third profile");
                Pulses(log,ref skip,3,"0.055");
                Console.WriteLine("third profile PASS");
            }finally{profiles.RemoveAt(2);f.ShowChoices();}
        }
        static async Task Advanced(FrameBindingSwitch f,string path,string[] lines,string dir){
            Check(f.input.Mask==7,"long/double bindings inactive");
            f.Close();Check(!f.IsVisible&&!f.disposed,"tray hide");f.Reveal();f.Opacity=0;
            Check(f.IsVisible,"tray reveal");Console.WriteLine("tray PASS");
            await Task.Delay(1200);await Pump(f);
            bool auto=f.input.AutoLaunch(null);
            try{Click(f.startup);await Pump(f);Check(f.input.AutoLaunch(null)!=auto,"startup toggle");}
            finally{f.input.AutoLaunch(auto);}
            Console.WriteLine("startup PASS");
            await Press(path,lines,1,110);await Task.Delay(600);await Pump(f);Check(mode==0,"short press");
            await Press(path,lines,1,1200);await Task.Delay(350);await Pump(f);
            Check(mode==1,"long press");Console.WriteLine("long PASS");
            await Press(path,lines,1,90);await Task.Delay(95);await Press(path,lines,1,90);await Task.Delay(600);await Pump(f);
            Check(mode==0,"double click");Console.WriteLine("double PASS");
            for(int i=0;i<6;i++){await Press(path,lines,0,85);await Task.Delay(80);}
            await Task.Delay(500);await Pump(f);Check(mode==0,"burst");Console.WriteLine("burst PASS");
            Click(f.Choice(1));await Pump(f);Check(mode==1,"gui");
            var other=Url(Path.Combine(dir,"external.json"));
            Select(other);Click(f.refresh);await Pump(f);
            Check(!ownsSelection&&mode==0&&Same(Current(),other),"external status");
            Restore();Check(Same(Current(),other),"external overwritten");
            Console.WriteLine("external PASS");
            Select(Url(Path.Combine(dir,"base.json")));
            f.Run(0);await Pump(f);
            var proc=Process.GetCurrentProcess();var t=Stopwatch.StartNew();var cpu=proc.TotalProcessorTime;
            await Task.Delay(12000);proc.Refresh();
            Console.WriteLine("idle cpu ms "+(proc.TotalProcessorTime-cpu).TotalMilliseconds+" wall ms "+t.ElapsedMilliseconds+" processors "+Environment.ProcessorCount+" KB "+proc.WorkingSet64/1024);
        }
        static int Lifecycle(string dir,string task){
            var log=Path.Combine(dir,"lifecycle.log");
            Action<string> record=message=>File.AppendAllText(log,DateTime.Now.ToString("HH:mm:ss")+" "+message+Environment.NewLine);
            record(task+" launched");
            var file=Path.Combine(dir,"finish.flag");
            int outcome=0;
            using(var f=new FrameBindingSwitch(true)){
                f.reportWarning=message=>{record("warning "+message);Console.WriteLine(message);outcome=1;};
                bool ran=false;
                f.Loaded+=async delegate{
                    if(ran)return;
                    ran=true;
                    try{
                        await Task.Delay(3000);await Pump(f);
                        record("ready "+f.status.Text+" mask "+f.input.Mask+" owns "+ownsSelection);
                        if(task=="desktop"){
                            Check(!f.IsVisible&&f.input.Listening&&f.verified,"auto start");
                            f.Quick();Check(f.quick!=null&&f.quick.IsVisible,"tray panel");
                            f.quick.Opacity=0;
                            f.Opacity=0;f.Reveal();Check(f.quick==null&&f.IsVisible,"reveal");
                            f.Close();await Task.Delay(120);Check(!f.disposed&&!f.IsVisible,"close to tray");
                            f.Reveal();await Pump(f);
                            bool auto=f.input.AutoLaunch(null);
                            try{Click(f.startup);await Pump(f);Check(f.input.AutoLaunch(null)!=auto&&f.autoLaunch!=auto,"startup toggle");}
                            finally{f.input.AutoLaunch(auto);}
                            Click(f.Choice(1));await Pump(f);
                            Check(mode==1&&ownsSelection,"desktop switch");
                            record("desktop PASS");f.Quit();return;
                        }
                        if(task=="--auto"&&!ownsSelection){
                            Check(Same(Current(),Url(Path.Combine(dir,"base.json"))),"unexpected startup state");
                            record("clean startup PASS");f.input.AutoLaunch(false);f.Quit();return;
                        }
                        if(task=="--auto"||task=="resume"){
                            Check(ownsSelection&&(mode==1||mode==0),"resume selection missing");
                            f.Run(4);await Pump(f);
                            Check(Same(Current(),Url(Path.Combine(dir,"base.json"))),"resume restore failed");
                            record("resume restore PASS");
                            if(task=="--auto"){
                                f.input.AutoLaunch(false);
                                record("startup disabled");f.Quit();
                                return;
                            }
                        }
                        if(task=="stay"){
                            f.input.AutoLaunch(true);
                            record("startup enabled");
                        }
                        f.Run(3);await Pump(f);Check(mode==1&&ownsSelection,"ON");
                        record("ON");
                        if(task=="interrupt")Environment.Exit(0);
                        for(int i=0;i<480&& !f.disposed;i++){
                            await Task.Delay(500);
                            if(f.disposed)return;
                            if(File.Exists(file)){
                                await Pump(f);
                                f.Run(2);await Pump(f);Check(mode==0,"OFF after restart");
                                f.Run(3);await Pump(f);Check(mode==1,"ON after restart");
                                record("restart switch PASS");
                                if(task=="stay")return;
                                f.Quit();return;
                            }
                        }
                        if(!f.disposed)f.Quit();
                    }catch(Exception e){outcome=1;record("FAIL "+e.Message);if(!f.disposed)f.Quit();}
                };
                new Application{MainWindow=f,ShutdownMode=ShutdownMode.OnMainWindowClose}.Run(f);record("exit");return outcome;
            }
        }
        [STAThread] public static int Main(string[] args){
            var dir=AppDomain.CurrentDomain.BaseDirectory;
            var path=Environment.GetEnvironmentVariable("NMS_PHOTO_TEST_HANDS");
            Check(path==Path.Combine(dir,"run","hands.txt")&&Environment.GetEnvironmentVariable("VR_PATHREG_OVERRIDE")==Path.Combine(dir,"run","openvrpaths.vrpath"),"profile");
            if(args[0]!="--auto")Check(Process.GetProcessesByName("vrserver")[0].Id==int.Parse(args[0]),"session");
            home=Path.Combine(dir,"labstate");
            Target(DefaultApp,String.IsNullOrEmpty(Environment.GetEnvironmentVariable("FBS_TEST_INDEX"))?Frame:Index);
            if(args[0]=="--auto")return Lifecycle(dir,"--auto");
            if(args.Length==2&&Array.IndexOf(new[]{"interrupt","resume","stay","desktop"},args[1])>=0)return Lifecycle(dir,args[1]);
            string src=Url(Path.Combine(dir,"base.json"));
            Check(Same(Current(),src),"Unexpected initial binding");
            if(args.Length>1&&args[1]=="workshop"){
                string workshop=File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FrameFingerSwitch","original.txt")).Trim();
                Check(System.Text.RegularExpressions.Regex.IsMatch(workshop,@"^vr-input-workshop://[0-9]+/?$"),"not workshop");
                try{
                    Select(workshop);Apply(3);Check(mode==1,"workshop ON");
                    Apply(2);Check(mode==0,"workshop OFF");
                    Restore();Check(Same(Current(),workshop),"workshop restore");
                    Console.WriteLine("workshop PASS");
                }finally{
                    string current=Current();
                    if(Own(current)||Same(current,workshop))Select(src);
                }
                Check(Same(Current(),src),"reset");return 0;
            }
            if(args.Length>1&&args[1]=="sample"){
                Target("local.frameswitch.sample");profiles=Presets();
                var originalLines=File.ReadAllLines(path);
                var grip=(string[])originalLines.Clone();
                grip[1]="0.18 -0.15 -0.30 0 0 0 0 0.8 0 0 0 0 0";
                try{
                    Apply(0);Check(mode==1,"sample default");
                    File.WriteAllLines(path,grip);System.Threading.Thread.Sleep(750);
                    Apply(2);Console.WriteLine("sample OFF");System.Threading.Thread.Sleep(1000);
                    Apply(3);Console.WriteLine("sample ON");System.Threading.Thread.Sleep(1000);
                }finally{File.WriteAllLines(path,originalLines);Restore();}
                Target(DefaultApp);Check(Same(Current(),src),"cross-app write");
                Console.WriteLine("isolation PASS");return 0;
            }
            using(var f=new FrameBindingSwitch(false)){
                f.Opacity=0; f.ShowInTaskbar=false;
                var lines=File.ReadAllLines(path);
                var initialState=(string[])lines.Clone();
                int result=1;
                bool ran=false;
                f.Loaded+=async delegate{
                    if(ran)return;
                    ran=true;
                    try{
                        await Task.Delay(3500);
                        for(int i=0;i<20&&(f.busy);i++)await Task.Delay(500);
                        Console.WriteLine("Mask "+f.input.Mask+" "+f.info.Text);
                        Check(f.input.Listening,"no input");
                        if(args.Length>1&&args[1]=="chord"){await Chord(f,path,lines);}
                        else if(args.Length>1&&args[1]=="profiles"){
                            Check(profiles.Count==2&&mode==0,"default VRChat preset");
                            string extra=Url(Path.Combine(dir,"external.json"));
                            profiles.Add(new Profile{Label="別バインド",Binding=extra});
                            f.ShowChoices();
                            for(int n=1;n<=6;n++){
                                await Press(path,lines,n%2,200);await Task.Delay(180);await Pump(f);
                                int slot=n%3;
                                string url=slot==0?normal:slot==1?fingers:extra;
                            Check(Same(Current(),url)&&mode==slot&&f.status.Text==profiles[slot].Name(),"profile "+n+" "+f.info.Text);
                                Console.WriteLine("Profile "+(slot+1)+" "+displayMode+" PASS");
                            }
                        }else if(args.Length>1&&args[1]=="dashboard"){
                            Check(f.input.Mask==0,"dashboard not capturing input");
                            await Press(path,lines,1,180);await Task.Delay(800);await Pump(f);
                            Check(Same(Current(),src),"dashboard leaked toggle");
                            Console.WriteLine("Dashboard input suppression PASS");
                        }else if(args.Length>1&&args[1]=="advanced"){await Advanced(f,path,lines,dir);}else{
                        bool direct=args.Length>1&&args[1]=="direct";
                        int count=direct?4:args.Length>1?int.Parse(args[1]):10;
                        var proc=Process.GetCurrentProcess();
                        var cpu=proc.TotalProcessorTime;
                        var total=Stopwatch.StartNew();
                        var originalLines=(string[])lines.Clone();
                        if(!direct)Check((f.input.Mask&1)!=0,"toggle not active");
                        Console.WriteLine("registered "+String.Join("  ",f.registeredKeys));
                        for(int i=0;i<count;i++){
                            var sw=Stopwatch.StartNew();
                            long observed=-1;int wanted=(i+1)%2;
                            if(direct){f.Run(1);}else{
                            lines=(string[])originalLines.Clone();
                            int side=i%2==0?1:0;
                            if(args.Length>2&&args[2]=="right")side=1;
                            if(i%10==2)lines[0]="-0.18 -0.15 -0.30 0 0 0 0 0 0.5 0 0 0 0";
                            if(i%10==4)lines[1]="0.18 -0.15 -0.30 0 0 0 0 0.8 0 0 0 0 0";
                            lines[side]=lines[side].Substring(0,lines[side].Length-3)+(side==1?"1 0":"0 1");
                            File.WriteAllLines(path,lines);
                            while(sw.ElapsedMilliseconds<(i==0?1200:240)){
                                if(observed<0&&!f.busy&&mode==wanted)observed=sw.ElapsedMilliseconds;
                                await Task.Delay(10);
                            }
                            File.WriteAllLines(path,originalLines);
                            }
                            for(int n=0;n<800&&(f.busy||mode!=wanted);n++)await Task.Delay(10);
                            sw.Stop();
                            string selected=Current();
                            Console.WriteLine((i+1)+" "+f.status.Text+" "+(observed<0?sw.ElapsedMilliseconds:observed)+"ms "+selected);
                            Check(!f.busy&&mode==wanted&&Same(selected,wanted==1?fingers:normal),"switch failed: "+f.info.Text);
                            Check(f.status.Text==displayMode&&f.restore.IsEnabled,"GUI out of sync");
                            await Task.Delay(125);
                            if(i%10==9){proc.Refresh();Console.WriteLine("workingKB "+proc.WorkingSet64/1024+" handles "+proc.HandleCount);}
                        }
                        Console.WriteLine("elapsed_ms "+total.ElapsedMilliseconds+" cpu_ms "+(proc.TotalProcessorTime-cpu).TotalMilliseconds);
                        f.Run(2);await Pump(f);Check(mode==0,"explicit off");
                        f.Run(2);await Pump(f);Check(mode==0,"repeat off");
                        f.Run(3);await Pump(f);Check(mode==1,"explicit on");
                        f.Run(3);await Pump(f);Check(mode==1,"repeat on");
                        Console.WriteLine("repeated mode PASS");
                        f.Run(1);f.Run(1);await Pump(f);
                        Console.WriteLine("two toggles from on: "+mode);
                        Check(mode==1,"second toggle dropped");
                        }
                        result=0;
                    }catch(Exception ex){Console.WriteLine(ex);}
                    {
                        File.WriteAllLines(path,initialState);f.clock.Stop();f.input.Dispose();
                        while(f.busy)await Task.Delay(100);
                        try{Restore();if(Same(Current(),Url(Path.Combine(dir,"external.json"))))Select(src);Check(Same(Current(),src),"restore");Console.WriteLine("Restored");}catch(Exception e){Console.WriteLine(e);result=1;}
                        f.closing=true;f.Close();
                    }
                };
                new Application{MainWindow=f,ShutdownMode=ShutdownMode.OnMainWindowClose}.Run(f);
                return result;
            }
        }
    }
}
