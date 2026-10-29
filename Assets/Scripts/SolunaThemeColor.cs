using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed class SolunaThemeColor:MonoBehaviour
    {
        public Graphic Graphic;public Color Source;public bool IsText;
        public void Apply(){if(Graphic!=null)Graphic.color=SolunaTheme.Resolve(Source,IsText);}
    }
}
