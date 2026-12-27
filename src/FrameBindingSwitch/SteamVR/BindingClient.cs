using System;
using System.IO;
using System.Net;
using System.Threading;
using Obj = System.Collections.Generic.Dictionary<string,object>;

partial class FrameBindingSwitch {
    const string Host="http://localhost:27062";
    static string Request(string path,string body=null){
        var req=(HttpWebRequest)WebRequest.Create(Host+"/input/"+path);
        req.ServicePoint.Expect100Continue=false;req.Proxy=null; req.AllowAutoRedirect=false; req.Timeout=2500; req.ReadWriteTimeout=2500;
        req.Referer=Host+"/dashboard/controllerbinding.html";
        req.Headers["Origin"]=Host;
        if(body!=null){
            req.Method="POST";req.ContentType="application/json";
            byte[] data=utf.GetBytes(body); req.ContentLength=data.Length;
            using(var stream=req.GetRequestStream())stream.Write(data,0,data.Length);
        }
        using(var res=(HttpWebResponse)req.GetResponse())
        using(var reader=new StreamReader(res.GetResponseStream(),utf)){
            Check(res.StatusCode==HttpStatusCode.OK,"HTTP "+res.StatusCode);
            return reader.ReadToEnd();
        }
    }
    static string Current(){
#if TEST_RUNNER
        if(test){if(mockRead!=null)mockRead();return mockUrl;}
#endif
        return BindingFor(Parse(Request("getactions.json?app_key="+App)));
    }
    static string BindingFor(Obj actions){
        object map;
        Check(actions.TryGetValue("current_binding_url",out map)&&map is Obj&&((Obj)map).ContainsKey(Device),
              String.Format(T("DeviceUnavailable"),DeviceName(Device)));
        string url=(string)((Obj)map)[Device];
        Check(!String.IsNullOrWhiteSpace(url),T("EmptyUrl"));
        return url;
    }
    static Obj ReadConfig(string url){
#if TEST_RUNNER
        if(test&&!url.StartsWith(Url(home+Path.DirectorySeparatorChar),StringComparison.OrdinalIgnoreCase))return Parse(mockJson);
#endif
        Uri u;
        if(Uri.TryCreate(url,UriKind.Absolute,out u)&&u.IsFile&&!u.IsUnc&&File.Exists(u.LocalPath))
            return Parse(File.ReadAllText(u.LocalPath));
        var result=Parse(Request("loadbindingfromurl.json?binding_url="+Uri.EscapeDataString(url)+"&controller_type="+Device+"&app_key="+App));
        Check(result.ContainsKey("binding_config")&&result["binding_config"] is Obj,T("BindingLoadFailed"));
        return (Obj)result["binding_config"];
    }
    static bool Own(string url){return Same(url,normal)||Same(url,fingers);}
    static void Select(string url){
        var body=json.Serialize(new {app_key=App,controller_type=Device,url=url});
#if TEST_RUNNER
        if(test){
            var request=Parse(body);
            Check((string)request["controller_type"]==Device&&(string)request["app_key"]==App,"selection target");
            mockUrl=(string)request["url"];
        }
        else
#endif
        {
            var reply=Request("selectconfig.action",body).Trim();
            if(reply.StartsWith("{")){
                var obj=Parse(reply);
                Check(!obj.ContainsKey("success")||!object.Equals(obj["success"],false),T("BindingRejected")+reply);
            }
        }
        for(int i=0;i<25;i++){
            if(!test)Thread.Sleep(120);
            if(Same(Current(),url))return;
        }
        throw new Exception(T("NotConfirmed"));
    }
}
