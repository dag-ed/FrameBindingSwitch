using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

// OpenVR Windows x64 function tables. No SteamVR or VRChat files are modified.
sealed class SteamInput : IDisposable {
    const string Key="local.frameswitch";
    const string Api=@"C:\Program Files (x86)\Steam\steamapps\common\SteamVR\bin\win64\openvr_api.dll";
    [DllImport(Api)] static extern uint VR_InitInternal(out int error,int type);
    [DllImport(Api)] static extern IntPtr VR_GetGenericInterface(string name,out int error);
    [DllImport(Api)] static extern void VR_ShutdownInternal();
    delegate int Add(byte[] path,byte temporary);
    delegate byte Flag(byte[] key);
    static string ManifestFile {get{return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"SteamInput","frameswitch.vrmanifest");}}
    public static bool StartupPathWarning {
        get{return Array.Exists(ManifestFile.ToCharArray(),c=>c<33||c>126);}
    }
    public void Startup(string mode){
        int error;
        VR_InitInternal(out error,4);
        Verify(error,"VR_Init");started=true;
        var apps=Table("IVRApplications_008");
        var key=Str(Key);
        if(mode=="--enable-startup"){
            if(StartupPathWarning)Console.WriteLine(FrameBindingSwitch.T("StartupPath"));
            Verify(Fn<Add>(apps,0)(Str(ManifestFile),0),"AddApplicationManifest");
        }
        bool installed=Fn<Flag>(apps,2)(key)!=0;
        if(mode!="--startup-status"){
            Verify(Fn<Add>(apps,17)(key,(byte)(mode=="--enable-startup"?1:0)),"SetApplicationAutoLaunch");
        }
        bool enabled=Fn<Flag>(apps,18)(key)!=0;
        Console.WriteLine(FrameBindingSwitch.T("StartupStatus"),installed,enabled);
        if(mode!="--startup-status"&&(!installed||enabled!=(mode=="--enable-startup")))throw new Exception(FrameBindingSwitch.T("StartupFailed"));
    }
    // IVRSystem_026 on Windows x64. Only eventType is needed from VREvent_t.
    [StructLayout(LayoutKind.Explicit,Size=64)]
    struct EventData { [FieldOffset(0)] public uint type; }
    delegate byte ReadEvent(out EventData data,uint size);
    delegate void Acknowledge();
    ReadEvent readEvent;
    Acknowledge acknowledge;
    public bool Quitting {get; private set;}
    public event Action Shutdown;
    public void ConfirmExit(){if(started&&Quitting&&acknowledge!=null)acknowledge();}
    delegate int Identify(int pid,byte[] key);
    delegate int Manifest(byte[] path);
    delegate int Lookup(byte[] path,out ulong handle);
    delegate int Update(ref Active set,uint size,uint count);
    delegate int Vibrate(ulong action,float delay,float duration,float frequency,float amplitude,ulong device);
    Vibrate vibrate;
    ulong feedback;
    readonly Stopwatch pulseClock=new Stopwatch();
    int remaining;
    public bool FeedbackEnabled=true;
    public int Strength=45;
    public void Feedback(int index){
        remaining=0;
        if(!FeedbackEnabled||!Listening||Quitting||feedback==0||vibrate==null)return;
        remaining=Math.Max(0,Math.Min(index,2));
        Pulse(index<0);
    }
    // SteamVR can dispatch delayed pulses together. Space them on the input timer.
    void Pulse(bool error){
        int result=vibrate(feedback,0,error?0.30f:0.055f,150f,Math.Min(1f,Strength/45f*(error?0.65f:0.45f)),0);
        pulseClock.Restart();
        if(result!=0){remaining=0;Console.Error.WriteLine(FrameBindingSwitch.T("HapticFailed")+result);}
    }
    delegate int Digital(ulong handle,out Data data,uint size,ulong device);
    [StructLayout(LayoutKind.Sequential)] struct Active {public ulong set,device,secondary; public uint padding;public int priority;}
    [StructLayout(LayoutKind.Sequential)] struct Data {public byte active;public ulong origin;public byte state,changed;public float time;}
    static T Fn<T>(IntPtr table,int slot) where T:class {
        return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(table,slot*8),typeof(T));
    }
    static byte[] Str(string text){return Encoding.UTF8.GetBytes(text+"\0");}
    static void Verify(int n,string op){if(n!=0)throw new Exception(op+FrameBindingSwitch.T("OpenVRError")+n);}
    static IntPtr Table(string name){
        int error;
        var ptr=VR_GetGenericInterface("FnTable:"+name,out error);
        Verify(error,name);
        if(ptr==IntPtr.Zero)throw new Exception(name);
        return ptr;
    }
    readonly Timer timer=new Timer{Interval=15};
    static readonly string[] names={"toggle","normal","fingers","pad_left","pad_right"};
    readonly ulong[] handles=new ulong[names.Length];
    readonly bool[] down=new bool[names.Length];
    Update update;
    Digital read;
    Active set;
    bool started;
    int lastMask=-1;
    public int Poll(){
        EventData ev;
        for(int i=0;i<128&&readEvent(out ev,64)!=0;i++){
            if(ev.type!=700)continue;
            Quitting=true;
            timer.Stop();
            if(Shutdown!=null)Shutdown();
            return 0;
        }
        Verify(update(ref set,32,1),"UpdateActionState");
        int mask=0, key=0;
        bool held=down[3]&&down[4],padEdge=false;
        for(int i=0;i<handles.Length;i++){
            if(handles[i]==0)continue;
            Data data;
            Verify(read(handles[i],out data,24,0),"GetDigitalActionData");
            if(data.active!=0)mask|=1<<i;
            bool pressed=data.active!=0&&data.state!=0;
            if(pressed&&!down[i]&&data.changed!=0){
                if(i<3)key=i+1;
                else padEdge=true;
            }
            down[i]=pressed;
        }
        // Index uses force-derived clicks, which SteamVR does not expose as raw chord buttons.
        const int padMask=(1<<3)|(1<<4);
        if((mask&padMask)==padMask)mask|=1;
        mask&=~padMask;
        if(key==0&&!held&&padEdge&&down[3]&&down[4])key=1;
        if(mask!=lastMask){
            Console.WriteLine(FrameBindingSwitch.T("InputMask"),(mask&1)!=0,(mask&2)!=0,(mask&4)!=0);
            lastMask=mask;
        }
        return key;
    }
    public int Mask {get{return lastMask;}}
    // IVRSystem_026. Only inspect devices assigned to hands.
    delegate uint RoleIndex(int role);
    delegate byte Connected(uint index);
    delegate uint ReadString(uint index,int property,[Out] byte[] value,uint size,out int error);
    RoleIndex handIndex;
    Connected connected;
    ReadString readString;
    public string HandType(int role){
        if(!Listening||handIndex==null||Quitting)return null;
        uint index=handIndex(role);
        if(index>=64||connected(index)==0)return null;
        var data=new byte[128];
        int error;
        uint length=readString(index,7000,data,(uint)data.Length,out error); // Prop_ControllerType_String
        if(error!=0||length<2||length>data.Length)return null;
        string value=Encoding.UTF8.GetString(data,0,(int)length-1);
        return FrameBindingSwitch.ValidDevice(value)?value:null;
    }
    bool temporaryManifest;
    public bool AutoLaunch(bool? enabled){
        var apps=Table("IVRApplications_008");
        if(enabled.HasValue){
            if(temporaryManifest){
                Verify(Fn<Add>(apps,0)(Str(ManifestFile),0),"AddApplicationManifest");
                temporaryManifest=false;
            }
            Verify(Fn<Add>(apps,17)(Str(Key),(byte)(enabled.Value?1:0)),"SetApplicationAutoLaunch");
        }
        return Fn<Flag>(apps,18)(Str(Key))!=0;
    }
    public bool Listening {get{return timer.Enabled;}}
    EventHandler tick;
    public void Start(Action<int> action){
        remaining=0;
        if(started){VR_ShutdownInternal();started=false;}
        if(tick!=null)timer.Tick-=tick;
        if(Marshal.SizeOf(typeof(Data))!=24||Marshal.SizeOf(typeof(Active))!=32)throw new Exception("OpenVR ABI");
        string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"SteamInput");
        string path=Path.Combine(dir,"actions.json");
        string manifest=Path.Combine(dir,"frameswitch.vrmanifest");
        int error;
        VR_InitInternal(out error,2); // VRApplication_Overlay
        Verify(error,"VR_Init");started=true;
        var apps=Table("IVRApplications_008");
        temporaryManifest=Fn<Flag>(apps,2)(Str(Key))==0;
        if(temporaryManifest)Verify(Fn<Add>(apps,0)(Str(manifest),1),"AddApplicationManifest");
        Verify(Fn<Identify>(apps,11)(Process.GetCurrentProcess().Id,Str(Key)),"IdentifyApplication");
        var system=Table("IVRSystem_026");
        handIndex=Fn<RoleIndex>(system,18);
        connected=Fn<Connected>(system,21);
        readString=Fn<ReadString>(system,28);
        readEvent=Fn<ReadEvent>(system,30);
        acknowledge=Fn<Acknowledge>(system,47);
        var input=Table("IVRInput_010");
        Verify(Fn<Manifest>(input,0)(Str(path)),"SetActionManifestPath");
        Verify(Fn<Lookup>(input,1)(Str("/actions/main"),out set.set),"GetActionSetHandle");
        Array.Clear(down,0,down.Length);
        for(int i=0;i<handles.Length;i++){
            int result=Fn<Lookup>(input,2)(Str("/actions/main/in/"+names[i]),out handles[i]);
            if(i<3)Verify(result,names[i]);
            else if(result!=0)handles[i]=0;
        }
        // IVRInput_010 slot 21. Keep input usable with an older manifest.
        feedback=0;
        vibrate=Fn<Lookup>(input,2)(Str("/actions/main/out/feedback"),out feedback)==0?Fn<Vibrate>(input,21):null;
        update=Fn<Update>(input,4);read=Fn<Digital>(input,5);
        Console.WriteLine(FrameBindingSwitch.T("SetupHelp"));
        if(action==null)return;
        tick=delegate {
            try{
                int key=Poll();
                if(key!=0)action(key);
                if(FeedbackEnabled&&!Quitting&&remaining>0&&pulseClock.ElapsedMilliseconds>=130){remaining--;Pulse(false);}
            }
            catch(Exception e){timer.Stop();Console.WriteLine(FrameBindingSwitch.T("InputStopped")+e.Message);}
        };
        timer.Tick+=tick;
        timer.Start();
    }
    public void Dispose(){timer.Dispose();if(started){VR_ShutdownInternal();started=false;}}
}
