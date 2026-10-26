using System;
using UnityEngine;

namespace Tango
{
    [Serializable]
    public sealed class TangoStore
    {
        public string iosAppId="",privacyPolicyUrl="",supportUrl="";
        public static TangoStore Load()
        {
            var asset=Resources.Load<TextAsset>("TangoStore");
            return asset==null?new TangoStore():JsonUtility.FromJson<TangoStore>(asset.text)??new TangoStore();
        }
        public static bool IsWebUrl(string value)=>Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps;
        public static string IosUrl(string appId)=>!string.IsNullOrEmpty(appId)&&System.Text.RegularExpressions.Regex.IsMatch(appId,@"^\d+$")?"https://apps.apple.com/app/id"+appId:"";
    }
}
