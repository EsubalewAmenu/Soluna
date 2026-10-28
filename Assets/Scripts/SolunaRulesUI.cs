using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private void ShowHowToPlay()
        {
            if(ads.Busy)return;
            var modal=Modal("How to play",new Vector2(900,1180));var panel=modal.transform.Find("Panel");
            Label("Sun, moon, balance",panel,45,new Vector2(790,80),new Vector2(0,490),Accent);
            Label("1. Fill every cell with a sun or a moon.\nTap to cycle: sun → moon → empty.",panel,30,new Vector2(790,105),new Vector2(0,360),Ink,TextAnchor.MiddleLeft);
            Label("2. Balance every row AND column.\n4 × 4: two of each. 6 × 6: three of each.\n8 × 8: four suns and four moons.",panel,28,new Vector2(790,105),new Vector2(0,230),Ink,TextAnchor.MiddleLeft);
            Label("3. Never place three identical symbols\nin a row, horizontally or vertically.",panel,30,new Vector2(790,105),new Vector2(0,100),Ink,TextAnchor.MiddleLeft);
            Label("4. Follow the signs between cells.\n= means the same. × means different.",panel,30,new Vector2(790,105),new Vector2(0,-30),Ink,TextAnchor.MiddleLeft);
            string tips=Puzzle!=null&&Puzzle.Level.id>=251?
                "Compare legal patterns when simple moves pause.\nKeep balanced lines with no triples that fit clues and links.\nIf every pattern agrees at a cell, that symbol is forced.\nFIXED clues stay. Undo and Clear remain available.\nHint explains a move; the faded symbol is a preview.":
                "FIXED symbols are clues and cannot change.\nDrag to paint the next symbol from your starting cell.\nUndo reverses a tap, a whole drag, or Clear.\nClear keeps the fixed clues.\nHint explains a move; the faded symbol is a preview.";
            if(Puzzle!=null&&Puzzle.Level.focus=="reservation")tips=
                "Count a linked group as a whole.\nA matching pair uses two suns OR two moons.\nAn opposite pair reserves one sun and one moon.\nCount only members lying in the row or column you check.\nHint explains the count; Undo and Clear stay available.";
            if(Puzzle!=null&&(Puzzle.Level.focus=="parity"||(Puzzle.Level.id>=311&&Puzzle.Level.focus=="chains")))tips=
                "Start a linked path at a known sun or moon.\nCount opposite signs (×); matching signs (=) do not flip.\nEven × count: endpoints match. Odd × count: they differ.\nBends do not change the relationship.\nHint shows the path; Undo and Clear stay available.";
            Label(tips,panel,26,new Vector2(790,240),new Vector2(0,-240),Ink);
            PanelButton(panel,"Let's play",new Vector2(650,75),new Vector2(0,-470),()=>Destroy(modal),Color.white);
        }
    }
}
