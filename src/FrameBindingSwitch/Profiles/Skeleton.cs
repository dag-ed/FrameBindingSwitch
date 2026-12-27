using System;
using Obj = System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    // Match VRChat's trigger pull per hand. Never replace an existing touch or duplicate an activator.
    static void SupplementIndex(Obj cfg){
        foreach(var pair in (Obj)cfg["bindings"]){
            string set=pair.Key.ToLowerInvariant();
            if(set!="/actions/global"&&set!="/actions/action_menu"&&set!="/actions/one_hand")continue;
            object raw;
            var group=(Obj)pair.Value;
            if(!group.TryGetValue("sources",out raw)||!(raw is System.Collections.IList))continue;
            string output=set+"/in/gesture_activator_index";
            foreach(string hand in new[]{"left","right"}){
                string prefix="/user/hand/"+hand+"/input/";
                Obj target=null;
                bool assigned=false;
                foreach(Obj source in (System.Collections.IList)raw){
                    object path,inputs,mode;
                    if(!source.TryGetValue("path",out path)||!(path is string)||
                       !((string)path).StartsWith(prefix,StringComparison.OrdinalIgnoreCase)||
                       !source.TryGetValue("inputs",out inputs)||!(inputs is Obj))continue;
                    var map=(Obj)inputs;
                    bool trigger=String.Equals((string)path,prefix+"trigger",StringComparison.OrdinalIgnoreCase);
                    foreach(var input in map){
                        string key=input.Key.ToLowerInvariant();
                        if(trigger&&key=="touch")assigned=true;
                        object value;
                        var binding=input.Value as Obj;
                        if(binding==null||!binding.TryGetValue("output",out value))continue;
                        if(String.Equals(value as string,output,StringComparison.OrdinalIgnoreCase))assigned=true;
                        if(trigger&&key=="pull"&&source.TryGetValue("mode",out mode)&&
                           String.Equals(mode as string,"trigger",StringComparison.OrdinalIgnoreCase)&&
                           String.Equals(value as string,set+"/in/gesture_trigger_axis",StringComparison.OrdinalIgnoreCase))target=map;
                    }
                }
                if(!assigned&&target!=null)target["touch"]=new Obj{{"output",output}};
            }
        }
    }

    // Resolve only from the target's own bindings. A disabled action has no
    // recoverable name unless we know its mapping (VRChat Global).
    static int Inspect(Obj cfg,bool? enable){
        Check((string)cfg["controller_type"]==Device && (string)cfg["app_key"]==App,T("DeviceMismatch"));
        int count=0,on=0;
        foreach(var pair in (Obj)cfg["bindings"]){
            Obj group=(Obj)pair.Value;
            object bones;
            if(!group.TryGetValue("skeleton",out bones)||bones==null)continue;
            foreach(Obj bone in (System.Collections.IEnumerable)bones){
                string path=(string)bone["path"];
                string side=path.EndsWith("/left")?"left":"right";
                Check(path=="/user/hand/"+side+"/input/skeleton/"+side,T("UnknownSkeleton"));
                string output=(string)bone["output"];
                bool active=!String.IsNullOrEmpty(output)&&output!="none";
                if(active){
                    Check(output.StartsWith(pair.Key+"/in/",StringComparison.OrdinalIgnoreCase),T("UnknownOutput"));
                    on++;
                }else if(App==DefaultApp&&pair.Key=="/actions/global"){
                    output=pair.Key+"/in/skeleton"+side+"hand";
                }else continue;
                count++;
                if(enable.HasValue)bone["output"]=enable.Value?output:"none";
            }
        }
        Check(count>0,T("MissingSkeleton"));
        return on==0?0:on==count?1:2;
    }
}
