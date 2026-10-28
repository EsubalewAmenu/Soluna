"""Create an original vector feature graphic using an actual Soluna board.

Render the SVG to a 1024x500 RGB PNG with sharp; the SVG remains editable.
"""
import json
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Docs/StoreListing/GooglePlay"


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    level = json.loads((ROOT / "Assets/Resources/SolunaLevels/level_031.json").read_text())
    svg = ['<svg xmlns="http://www.w3.org/2000/svg" width="1024" height="500" viewBox="0 0 1024 500">',
           '<rect width="1024" height="500" fill="#2d2748"/>',
           '<circle cx="105" cy="510" r="260" fill="none" stroke="#49415f" stroke-width="1.5"/>',
           '<circle cx="105" cy="510" r="310" fill="none" stroke="#49415f" stroke-width="1.5"/>',
           '<g font-family="Helvetica,Arial,sans-serif">',
           '<text x="64" y="178" font-size="84" letter-spacing="-3" fill="#faf8f0">Soluna</text>',
           '<text x="68" y="225" font-size="22" letter-spacing="3" fill="#f6b53f">SUN &amp; MOON LOGIC</text>',
           '<text x="68" y="305" font-size="31" fill="#faf8f0">Find your balance.</text>',
           '<text x="68" y="347" font-size="20" fill="#d0c9e5">Simple rules. Thoughtful puzzles.</text>']
    x0, y0, cell = 572, 52, 66
    svg.append(f'<rect x="{x0-8}" y="{y0-8}" width="412" height="412" rx="15" fill="#66508a"/>')
    for i, value in enumerate(level["givens"]):
        x, y = x0 + (i % 6)*cell, y0 + (i // 6)*cell
        fill = '#e7e3ee' if value else '#faf8f0'
        svg.append(f'<rect x="{x}" y="{y}" width="{cell}" height="{cell}" fill="{fill}" stroke="#2d2748" stroke-width="1.6"/>')
        cx, cy = x+cell/2, y+cell/2
        if value == 1:
            svg.append(f'<circle cx="{cx}" cy="{cy}" r="10" fill="#df8614"/>')
            for ray in range(8):
                a = ray*math.pi/4
                svg.append(f'<path d="M {cx+14*math.cos(a):.2f} {cy+14*math.sin(a):.2f} L {cx+19*math.cos(a):.2f} {cy+19*math.sin(a):.2f}" stroke="#df8614" stroke-width="2.4"/>')
        elif value == 2:
            svg.append(f'<path d="M {cx+3} {cy-17} C {cx-20} {cy-17} {cx-20} {cy+17} {cx+3} {cy+17} C {cx+6} {cy+12} {cx+6} {cy-12} {cx+3} {cy-17} Z" fill="#4653a6"/>')
    for link in level["links"]:
        a, b = link["a"], link["b"]
        cx = x0 + ((a%6+b%6)/2+.5)*cell
        cy = y0 + ((a//6+b//6)/2+.5)*cell
        svg.append(f'<rect x="{cx-11}" y="{cy-12}" width="22" height="24" fill="#faf8f0"/>')
        svg.append(f'<text x="{cx}" y="{cy+7}" text-anchor="middle" font-size="23" fill="#2d2748">{"=" if link["same"] else "×"}</text>')
    svg.append('</g></svg>')
    (OUT / 'feature-graphic.svg').write_text('\n'.join(svg))
    print(OUT / 'feature-graphic.svg')


if __name__ == '__main__':
    main()
