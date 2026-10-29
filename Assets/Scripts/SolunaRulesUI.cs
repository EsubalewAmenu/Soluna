using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private RectTransform RuleCard(Transform panel,string title,float y,float height)
        {
            var card=Box(title,panel,new Vector2(820,height),new Vector2(0,y));Surface(card,Color.white,22);
            Label(title,card,26,new Vector2(740,45),new Vector2(0,height/2-33),Accent,TextAnchor.MiddleLeft);return card;
        }
        private void RuleSymbol(Transform parent,int value,Vector2 position,float size,Color? tint=null)
        {
            var rect=Box(value==1?"Example sun":"Example moon",parent,new Vector2(size,size),position);
            var graphic=rect.gameObject.AddComponent<CelestialGraphic>();graphic.Moon=value==2;SolunaTheme.Bind(graphic,tint??(value==1?SolunaTheme.Sun:SolunaTheme.Moon),true);
        }
        private void ShowHowToPlay()
        {
            if(ads.Busy)return;
            var modal=Modal("How to play",new Vector2(900,1280));var panel=modal.transform.Find("Panel");
            Label("Find the balance",panel,43,new Vector2(800,70),new Vector2(0,558),Accent);
            var balance=RuleCard(panel,"1. Equal suns and moons in EVERY line",375,235);
            Label("6 × 6: three of each. 8 × 8: four suns and four moons.\n4 × 4: two of each. Check rows AND columns.",balance,21,new Vector2(620,65),new Vector2(-65,30),Ink,TextAnchor.MiddleLeft);
            for(int i=0;i<6;i++)
            {
                RuleSymbol(balance,i%2+1,new Vector2(-300+i*85,-40),62);
                RuleSymbol(balance,i%2+1,new Vector2(345,80-i*28),32);
            }
            Label("A balanced row",balance,19,new Vector2(500,30),new Vector2(-90,-94),Muted);
            Label("Column",balance,16,new Vector2(100,25),new Vector2(345,-102),Muted);
            var triples=RuleCard(panel,"2. No three identical symbols together",155,170);
            Label("Check horizontally AND vertically. Two together are fine.",triples,21,new Vector2(740,40),new Vector2(0,16),Ink,TextAnchor.MiddleLeft);
            for(int i=0;i<3;i++){RuleSymbol(triples,1,new Vector2(-300+i*65,-43),58,new Color(.79f,.22f,.30f));RuleSymbol(triples,i==2?2:1,new Vector2(100+i*65,-43),58);}
            Label("×",triples,33,new Vector2(45,45),new Vector2(-80,-43),new Color(.79f,.22f,.30f));Icon(SolunaIconGraphic.Kind.Check,triples,new Vector2(330,-43),32,new Color(.16f,.53f,.41f));
            var signs=RuleCard(panel,"3. Follow the signs between cells",-40,170);
            Label("= means the same symbol. × means different symbols.",signs,22,new Vector2(740,40),new Vector2(0,16),Ink,TextAnchor.MiddleLeft);
            RuleSymbol(signs,1,new Vector2(-300,-43),61);RuleSymbol(signs,1,new Vector2(-160,-43),61);
            Label("=",signs,38,new Vector2(65,55),new Vector2(-230,-43),Ink);
            RuleSymbol(signs,1,new Vector2(130,-43),61);RuleSymbol(signs,2,new Vector2(270,-43),61);
            Label("×",signs,38,new Vector2(65,55),new Vector2(200,-43),Ink);
            var controls=RuleCard(panel,"4. Tap to choose. Fixed clues stay.",-235,170);
            RuleSymbol(controls,1,new Vector2(-290,-30),57);RuleSymbol(controls,2,new Vector2(-150,-30),57);
            Label("→",controls,27,new Vector2(50,45),new Vector2(-220,-30),Ink);Label("→",controls,27,new Vector2(50,45),new Vector2(-80,-30),Ink);
            var empty=Box("Example empty cell",controls,new Vector2(46,46),new Vector2(-10,-30));Surface(empty,SolunaTheme.Subtle,8);
            Label("empty",controls,16,new Vector2(90,25),new Vector2(-10,-65),Muted);
            Label("Undo a tap or a whole drag.\nCorner dots mark fixed clues.\nHints preview; you place the symbol.",controls,20,new Vector2(340,100),new Vector2(215,-28),Ink,TextAnchor.MiddleLeft);
            string tips="Take your time. A quick second tap changes sun to moon.\nError feedback waits until you pause; a hint can check immediately.";
            if(Puzzle!=null&&Puzzle.Level.id>=251)tips="Compare legal patterns when simple moves pause. Keep balanced lines\nthat fit clues, signs and crossings; shared symbols are forced.";
            if(Puzzle!=null&&Puzzle.Level.focus=="reservation")tips="Count a linked group together: = pairs use two of one symbol;\n× pairs use one of each. Count only members in the active line.";
            if(Puzzle!=null&&(Puzzle.Level.focus=="parity"||Puzzle.Level.focus=="chains"))tips="Follow a known symbol. Count opposite signs (×) along the path:\neven means matching endpoints; odd means opposite. Bends do not matter.";
            Label(tips,panel,22,new Vector2(810,100),new Vector2(0,-415),Ink);
            PanelButton(panel,"Let's play",new Vector2(650,72),new Vector2(0,-545),()=>{DismissModal(modal);},Color.white);
        }
    }
}
