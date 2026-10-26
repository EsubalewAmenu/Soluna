"""Deterministic original Tango boards, uniqueness proof and direct-rule walkthroughs.
Run from the project root: python3 Tools/Authoring/generate_opening.py
No downloaded puzzles or external dependencies.
"""
import itertools
import json
import random
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
RNG = random.Random(26102026)


def units(n):
    return [[r*n+c for c in range(n)] for r in range(n)] + [[r*n+c for r in range(n)] for c in range(n)]


def violation(n, board, links):
    for a,b,same in links:
        if board[a] and board[b] and (board[a]==board[b]) != same:
            return 'link', '= requires matching symbols.' if same else '× requires opposite symbols.'
    for k, line in enumerate(units(n)):
        vals = [board[i] for i in line]
        name = f'{"Row" if k<n else "Column"} {k%n+1}'
        for j in range(n-2):
            if vals[j] and vals[j]==vals[j+1]==vals[j+2]:
                return ('gap' if board[line[j]]==board[line[j+2]] else 'triple'), f'{name} cannot contain three identical symbols together.'
        if any(vals.count(v)>n//2 for v in (1,2)):
            return 'balance', f'{name} needs {n//2} suns and {n//2} moons.'
    return None


def candidates(n, board, links, i):
    result=[]
    for v in (1,2):
        board[i]=v
        if not violation(n,board,links):result.append(v)
    board[i]=0
    return result


def walk(n, initial, links):
    board=initial[:]; steps=[]
    while 0 in board:
        found=False
        for i,v in enumerate(board):
            if v:continue
            opts=candidates(n,board,links,i)
            if len(opts)!=1:continue
            value=opts[0];board[i]=3-value;reason=violation(n,board,links)[1];board[i]=value
            steps.append((i,value,reason));found=True;break
        if not found:return None
    return steps


def count(n, initial, links, limit=2):
    board=initial[:]
    def search():
        if violation(n,board,links):return 0
        best=None;options=None
        for i,v in enumerate(board):
            if v:continue
            opts=candidates(n,board,links,i)
            if not opts:return 0
            if options is None or len(opts)<len(options):best,options=i,opts
            if len(opts)==1:break
        if best is None:return 1
        total=0
        for v in options:
            board[best]=v;total+=search();board[best]=0
            if total>=limit:break
        return total
    return search()


def solution(n):
    patterns=[list(p) for p in itertools.product((1,2),repeat=n) if p.count(1)==n//2 and all(not(p[i]==p[i+1]==p[i+2]) for i in range(n-2))]
    board=[]
    def search():
        if len(board)==n*n:return True
        choices=patterns[:];RNG.shuffle(choices)
        for row in choices:
            trial=board+row+[0]*(n*n-len(board)-n)
            if violation(n,trial,[]):continue
            board.extend(row)
            if search():return True
            del board[-n:]
        return False
    assert search()
    return board

SPECS=[
    (4,'A Little Balance','balance',0,9,'Fill each row and column with two suns and two moons. Tap a blank for sun, again for moon.'),
    (4,'Two Is Enough','pairs',0,7,'Two identical neighbors force the opposite symbol beside them. Check rows and columns.'),
    (4,'Between the Twins','gaps',0,6,'Matching symbols with one space between them force the opposite symbol into that gap.'),
    (4,'Equal Partners','equals',2,5,'An = sign joins matching symbols. Use a fixed clue to carry its symbol across the link.'),
    (6,'Room for Three','balance',0,16,'A bigger board, the same balance: every row and column needs three suns and three moons.'),
    (6,'Opposite Company','different',3,13,'A × sign joins opposite symbols. Follow a link, then look for a newly completed pair or count.'),
    (6,'Follow the Thread','chains',5,12,'Follow horizontal and vertical links. Use each result to check the crossing line.'),
    (6,'Mind the Middle','gaps',4,11,'Look inside lines as well as at their ends. A pair or a gap can unlock a crossing column.'),
    (6,'Across and Down','mixed',5,10,'Move between rows and columns. Balance, no triples, and both link types all help.'),
    (6,'Sunset Symphony','review',6,9,'Bring every rule together. Solve this opening finale one justified move at a time.'),
]


def generate():
    out=ROOT/'Assets/Resources/TangoLevels';out.mkdir(exist_ok=True)
    doc=['# Opening 10 levels — Tango (working title)','',
         'Recommended final name: **Soluna**. This is a creative suggestion; store and trademark availability has not been checked.','',
         'Original authored puzzles using the rules described by [LinkedIn Help](https://www.linkedin.com/help/linkedin/answer/a6861672/). No boards were copied. Every row and column has equal numbers of sun and moon; triples are forbidden; = matches and × differs. Identical rows are allowed: there is no extra binary-puzzle uniqueness-of-rows rule.','',
         'Campaign target: 500. This build ships only levels 1–10. Difficulty labels are provisional design targets, not playtest measurements. Levels 1–4 use 4×4; levels 5–10 use 6×6. Each board has exactly one solution and a complete direct-rule solve; no guessing or hidden solution lookup is needed.','',
         'Legend: S = sun, M = moon, . = editable blank. Coordinates are one-based. All shown starting symbols are immutable. Each level includes a reproducible walkthrough, not just an intended answer.','']
    report=[];seen=set()
    for lid,(n,title,focus,nlinks,target,intro) in enumerate(SPECS,1):
        best=None
        for attempt in range(36):
            answer=solution(n)
            if tuple(answer) in seen:continue
            edges=[(r*n+c,r*n+c+1) for r in range(n) for c in range(n-1)]+[(r*n+c,(r+1)*n+c) for r in range(n-1) for c in range(n)]
            RNG.shuffle(edges)
            if focus=='equals':edges=[e for e in edges if answer[e[0]]==answer[e[1]]]
            if focus=='different':edges=[e for e in edges if answer[e[0]]!=answer[e[1]]]
            links=[(a,b,answer[a]==answer[b]) for a,b in edges[:nlinks]]
            if nlinks>=4 and (not any(t[2] for t in links) or all(t[2] for t in links)):continue
            givens=answer[:];order=list(range(n*n));RNG.shuffle(order)
            for cell in order:
                if sum(v!=0 for v in givens)<=target:break
                old=givens[cell];givens[cell]=0
                if walk(n,givens,links) is None:givens[cell]=old
            steps=walk(n,givens,links)
            # Links must teach something: at least one direct hint actually depends on a sign.
            if nlinks and not any('requires' in reason for _,_,reason in steps):continue
            if lid==1 and not any('needs' in reason for _,_,reason in steps):continue
            if lid in (2,3) and not any('three identical' in reason for _,_,reason in steps):continue
            # A visible pair/gap supports the teaching focus before any moves.
            if lid in (2,3):
                pattern=False
                for line in units(n):
                    vals=[givens[i] for i in line]
                    for j in range(n-2):
                        a,b,c=vals[j:j+3]
                        pattern |= ((a==b!=0 and c==0) or (a==0 and b==c!=0)) if lid==2 else (a==c!=0 and b==0)
                if not pattern:continue
            score=sum(v!=0 for v in givens)
            if best is None or score<best[0]:best=(score,answer,givens,links,steps)
            if score<=target:break
        assert best is not None,lid
        score,answer,givens,links,steps=best
        assert count(n,givens,links)==1
        assert tuple(answer) not in seen;seen.add(tuple(answer))
        level=dict(id=lid,size=n,revision=1,title=title,focus=focus,introduction=intro,givens=givens,solution=answer,links=[dict(a=a,b=b,same=same) for a,b,same in links])
        (out/f'level_{lid:03}.json').write_text(json.dumps(level,indent=2)+'\n')
        difficulty='Guided easy' if lid<5 else 'Easy' if lid<8 else 'Easy–moderate'
        doc.extend([f'## {lid:02} — {title}', '', f'**{n}×{n} · {difficulty} · {score} givens · {len(links)} links · {len(steps)} deductions**','',f'**Learning goal:** {intro}','', '**Starting grid**','', '```'])
        for row in range(n):doc.append(' '.join('.SM'[v] for v in givens[row*n:(row+1)*n]))
        doc.extend(['```',''])
        if links:
            doc.extend(['**Links**',''])
            for a,b,same in links:doc.append(f'- R{a//n+1}C{a%n+1} {"=" if same else "×"} R{b//n+1}C{b%n+1}')
            doc.append('')
        doc.extend(['**Logical walkthrough**',''])
        for k,(i,value,reason) in enumerate(steps,1):doc.append(f'{k}. R{i//n+1}C{i%n+1} = {"sun" if value==1 else "moon"}. {reason}')
        doc.extend(['','**Solution**','','```'])
        for row in range(n):doc.append(' '.join('.SM'[v] for v in answer[row*n:(row+1)*n]))
        doc.extend(['```',''])
        report.append(dict(id=lid,size=n,givens=score,links=len(links),solutions=1,directDeductions=len(steps)))
        print(f'Level {lid}: {n}x{n}, {score} givens, {len(links)} links, {len(steps)} direct deductions, unique',flush=True)
    (ROOT/'Docs/OpeningLevels.md').write_text('\n'.join(doc))
    (ROOT/'Docs/opening-validation.json').write_text(json.dumps(report,indent=2)+'\n')

if __name__=='__main__':generate()
