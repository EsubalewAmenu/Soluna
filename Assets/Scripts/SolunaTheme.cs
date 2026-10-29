using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    // Shared semantic colors used by home, gameplay, and every overlay.
    public static class SolunaTheme
    {
        public static bool Dark {get=>PlayerPrefs.GetInt("Soluna.Settings.Dark",0)==1;set{PlayerPrefs.SetInt("Soluna.Settings.Dark",value?1:0);PlayerPrefs.Save();}}
        public static readonly Color Background=new Color(.97f,.96f,.99f);
        public static readonly Color Surface=Color.white;
        public static readonly Color Text=new Color(.16f,.14f,.24f);
        public static readonly Color Secondary=new Color(.40f,.38f,.48f);
        public static readonly Color Primary=new Color(.40f,.28f,.67f);
        public static readonly Color Subtle=new Color(.91f,.89f,.96f);
        public static readonly Color Sun=new Color(.76f,.43f,.045f);
        public static readonly Color Moon=new Color(.36f,.36f,.72f);
        public static Color Resolve(Color color,bool text=false)
        {
            if(!Dark)return color;
            if(color==Background)return new Color(.065f,.075f,.12f);
            if(color==Surface)return text?Color.white:new Color(.12f,.135f,.20f);
            if(color==Text)return new Color(.94f,.93f,.98f);
            if(color==Secondary)return new Color(.69f,.70f,.79f);
            if(color==Primary)return text?new Color(.76f,.68f,1):new Color(.47f,.35f,.75f);
            if(color==Subtle)return new Color(.18f,.19f,.28f);
            if(color==Sun)return new Color(1,.73f,.29f);
            if(color==Moon)return new Color(.70f,.73f,1);
            // Semantic warning and success colors remain legible on both surfaces.
            if(text&&color.r>.65f&&color.g<.3f)return new Color(1,.43f,.49f);
            return color;
        }
        public static void Bind(Graphic graphic,Color color,bool text=false)
        {
            var binding=graphic.GetComponent<SolunaThemeColor>();
            if(binding==null)binding=graphic.gameObject.AddComponent<SolunaThemeColor>();
            binding.Graphic=graphic;binding.Source=color;binding.IsText=text;binding.Apply();
        }
    }
}
