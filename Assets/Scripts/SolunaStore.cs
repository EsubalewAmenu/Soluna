using System;
using UnityEngine;

namespace Soluna
{
    [Serializable]
    public sealed class SolunaStore
    {
        public string iosAppId="",privacyPolicyUrl="",supportUrl="";
        public static SolunaStore Load()
        {
            var asset=Resources.Load<TextAsset>("SolunaStore");
            return asset==null?new SolunaStore():JsonUtility.FromJson<SolunaStore>(asset.text)??new SolunaStore();
        }
        public static bool IsWebUrl(string value)=>Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme==Uri.UriSchemeHttps;
        public static string IosUrl(string appId)=>!string.IsNullOrEmpty(appId)&&System.Text.RegularExpressions.Regex.IsMatch(appId,@"^\d+$")?"https://apps.apple.com/app/id"+appId:"";
    }
}
