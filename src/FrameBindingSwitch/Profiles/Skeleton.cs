using System;
using Obj = System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    // Resolve only from the target's own bindings. A disabled action has no
    // recoverable name unless we know its mapping (VRChat Global).
    static int Inspect(Obj cfg,bool? enable){
        Check((string)cfg["controller_type"]==Device && (string)cfg["app_key"]==App,"アプリまたはコントローラーが一致しません。");
        int count=0,on=0;
        foreach(var pair in (Obj)cfg["bindings"]){
            Obj group=(Obj)pair.Value;
            object bones;
            if(!group.TryGetValue("skeleton",out bones)||bones==null)continue;
            foreach(Obj bone in (System.Collections.IEnumerable)bones){
                string path=(string)bone["path"];
                string side=path.EndsWith("/left")?"left":"right";
                Check(path=="/user/hand/"+side+"/input/skeleton/"+side,"未対応の Skeleton 入力です。");
                string output=(string)bone["output"];
                bool active=!String.IsNullOrEmpty(output)&&output!="none";
                if(active){
                    Check(output.StartsWith(pair.Key+"/in/",StringComparison.OrdinalIgnoreCase),"Skeleton の出力先を確認できません。");
                    on++;
                }else if(App==DefaultApp&&pair.Key=="/actions/global"){
                    output=pair.Key+"/in/skeleton"+side+"hand";
                }else continue;
                count++;
                if(enable.HasValue)bone["output"]=enable.Value?output:"none";
            }
        }
        Check(count>0,"有効な Skeleton 割り当てがありません。既存のバインドを登録してください。");
        return on==0?0:on==count?1:2;
    }
}
