using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    // Vector icons stay sharp and consistent on Android and iOS, without emoji fonts.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SolunaIconGraphic : MaskableGraphic
    {
        public enum Kind { Home,Settings,Undo,Clear,Hint,Book,Key,Arrow,Check }
        public Kind kind;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            switch(kind)
            {
                case Kind.Home: Path(vh,new[]{P(-.43f,-.02f),P(0,.38f),P(.43f,-.02f)});Path(vh,new[]{P(-.3f,.04f),P(-.3f,-.35f),P(-.1f,-.35f),P(-.1f,-.1f),P(.1f,-.1f),P(.1f,-.35f),P(.3f,-.35f),P(.3f,.04f)});break;
                case Kind.Settings: Ring(vh,Vector2.zero,.27f);Ring(vh,Vector2.zero,.09f);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Line(vh,P(Mathf.Cos(a)*.26f,Mathf.Sin(a)*.26f),P(Mathf.Cos(a)*.4f,Mathf.Sin(a)*.4f));}break;
                case Kind.Undo: Arc(vh,Vector2.zero,.32f,-60,200);Path(vh,new[]{P(-.38f,.34f),P(-.38f,.04f),P(-.09f,.07f)});break;
                case Kind.Clear: Path(vh,new[]{P(-.38f,-.1f),P(.06f,.35f),P(.39f,.02f),P(.02f,-.35f),P(-.15f,-.35f),P(-.38f,-.1f)});Line(vh,P(-.16f,.12f),P(.17f,-.21f));Line(vh,P(-.1f,-.4f),P(.4f,-.4f));break;
                case Kind.Hint: Arc(vh,P(0,.1f),.26f,-35,215);Path(vh,new[]{P(-.21f,-.05f),P(-.13f,-.2f),P(.13f,-.2f),P(.21f,-.05f)});Line(vh,P(-.12f,-.32f),P(.12f,-.32f));Line(vh,P(-.07f,-.42f),P(.07f,-.42f));break;
                case Kind.Book: Path(vh,new[]{P(0,-.32f),P(-.37f,-.22f),P(-.37f,.34f),P(0,.23f),P(.37f,.34f),P(.37f,-.22f),P(0,-.32f),P(0,.23f)});break;
                case Kind.Key: Ring(vh,P(-.16f,.14f),.2f);Path(vh,new[]{P(-.01f,-.01f),P(.35f,-.37f),P(.45f,-.27f)});Line(vh,P(.19f,-.21f),P(.28f,-.12f));break;
                case Kind.Arrow: Path(vh,new[]{P(-.2f,.35f),P(.15f,0),P(-.2f,-.35f)});break;
                case Kind.Check: Path(vh,new[]{P(-.36f,0),P(-.1f,-.27f),P(.38f,.32f)});break;
            }
        }
        Vector2 P(float x,float y)=>rectTransform.rect.center+new Vector2(x*rectTransform.rect.width,y*rectTransform.rect.height);
        void Ring(VertexHelper vh,Vector2 center,float radius)=>Arc(vh,center,radius,0,360);
        void Arc(VertexHelper vh,Vector2 center,float radius,float from,float to)
        {
            // Centers are already in rect coordinates; zero means the rect center.
            if(center==Vector2.zero)center=rectTransform.rect.center;
            float scale=Mathf.Min(rectTransform.rect.width,rectTransform.rect.height);
            for(int i=0;i<32;i++){float a=Mathf.Lerp(from,to,i/32f)*Mathf.Deg2Rad,b=Mathf.Lerp(from,to,(i+1)/32f)*Mathf.Deg2Rad;Line(vh,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius*scale,center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*radius*scale);}
        }
        void Path(VertexHelper vh,Vector2[] points){for(int i=1;i<points.Length;i++)Line(vh,points[i-1],points[i]);}
        void Line(VertexHelper vh,Vector2 a,Vector2 b)
        {
            Vector2 d=(b-a).normalized,side=new Vector2(-d.y,d.x)*Mathf.Min(rectTransform.rect.width,rectTransform.rect.height)*.035f;
            int n=vh.currentVertCount;foreach(var p in new[]{a-side,b-side,b+side,a+side})vh.AddVert(p,color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
        }
    }
}
