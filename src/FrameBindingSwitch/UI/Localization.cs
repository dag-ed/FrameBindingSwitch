using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;

partial class FrameBindingSwitch {
    // Snapshot the WPF resources as strings so background SteamVR calls can read them.
    static readonly Dictionary<string,string> english=ReadStrings("en");
    static readonly Dictionary<string,string> japanese=ReadStrings("ja");
    static volatile Dictionary<string,string> strings=ResolveLanguage("auto",CultureInfo.CurrentUICulture)=="ja"?japanese:english;

    static Dictionary<string,string> ReadStrings(string language){
        var result=new Dictionary<string,string>();
        using(var stream=typeof(FrameBindingSwitch).Assembly.GetManifestResourceStream("Strings-"+language+".xaml")){
            var resources=(ResourceDictionary)XamlReader.Load(stream);
            foreach(string key in resources.Keys)result.Add(key,(string)resources[key]);
        }
        return result;
    }
    static string ResolveLanguage(string preference,CultureInfo system){
        if(preference=="ja"||preference=="en")return preference;
        return system.TwoLetterISOLanguageName=="ja"?"ja":"en";
    }
    static void UseLanguage(string preference){
        strings=ResolveLanguage(preference,CultureInfo.CurrentUICulture)=="ja"?japanese:english;
    }
    internal static string T(string key){
        string value;
        return strings.TryGetValue(key,out value)?value:english[key];
    }
}
