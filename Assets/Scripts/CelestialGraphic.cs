using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    // Geometry keeps both symbols legible without relying on platform emoji fonts.
    [ExecuteAlways,RequireComponent(typeof(CanvasRenderer))]
    public sealed class CelestialGraphic : MaskableGraphic
    {
        [SerializeField] private bool moon;
        public bool Moon {get=>moon;set{if(moon==value)return;moon=value;SetVerticesDirty();}}
        public CelestialGraphic(){useLegacyMeshGeneration=false;}
        protected override void Awake(){base.Awake();raycastTarget=false;}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;Vector2 center=r.center;float radius=Mathf.Min(r.width,r.height)*.34f;
            if(moon)
            {
                // Two arcs meet at the tips of a crescent; each strip is a convex quad.
                const int segments=48;
                for(int i=0;i<segments;i++)
                {
                    // A concave crescent between an outer left arc and a bowed inner arc.
                    float t=(float)i/segments,u=(float)(i+1)/segments;
                    Vector2 p=MoonPoint(t,radius,false),q=MoonPoint(u,radius,false),s=MoonPoint(u,radius,true),v=MoonPoint(t,radius,true);
                    Quad(vh,center+p,center+q,center+s,center+v);
                }
            }
            else
            {
                const int segments=48;int start=vh.currentVertCount;vh.AddVert(center,color,Vector2.zero);
                for(int i=0;i<=segments;i++){float a=2*Mathf.PI*i/segments;vh.AddVert(center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius*.72f,color,Vector2.zero);}
                for(int i=0;i<segments;i++)vh.AddTriangle(start,start+i+1,start+i+2);
                for(int i=0;i<8;i++)
                {
                    float a=i*Mathf.PI/4;Vector2 direction=new Vector2(Mathf.Cos(a),Mathf.Sin(a)),side=new Vector2(-direction.y,direction.x)*radius*.07f;
                    Quad(vh,center+direction*radius*.88f-side,center+direction*radius*1.20f-side,center+direction*radius*1.20f+side,center+direction*radius*.88f+side);
                }
            }
        }
        public static Vector2 MoonPoint(float t,float r,bool inner)
        {
            // Intersect two circles at the same tips. The inner arc curves INTO
            // the disc, leaving an open crescent rather than a filled half-disc.
            float tipY=Mathf.Sqrt(.75f),offset=.65f;
            float innerRadius=Mathf.Sqrt(.15f*.15f+.75f);
            float start=inner?Mathf.Atan2(tipY,-.15f):Mathf.PI/3;
            float angle=Mathf.Lerp(start,2*Mathf.PI-start,t);
            float radius=inner?innerRadius:1;
            return new Vector2((inner?offset:0)+Mathf.Cos(angle)*radius+.23f,Mathf.Sin(angle)*radius)*r;
        }
        private void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d)
        {int i=vh.currentVertCount;vh.AddVert(a,color,Vector2.zero);vh.AddVert(b,color,Vector2.zero);vh.AddVert(c,color,Vector2.zero);vh.AddVert(d,color,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);}
    }
}
