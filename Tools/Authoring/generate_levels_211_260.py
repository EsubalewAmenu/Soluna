"""Author levels 211–260 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–210 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_211_260.py
"""
import csv
import hashlib
import json
import random
import uuid
from pathlib import Path
import generate_opening as logic
import soluna_line_logic as advanced
ROOT=Path(__file__).resolve().parents[2]
N=8


def canonical(level, answer_only=False):
    n=level['size']; forms=[]
    for turn in range(4):
        for mirror in (False,True):
            def transform(i):
                r,c=divmod(i,n)
                if mirror:c=n-1-c
                for _ in range(turn):r,c=c,n-1-r
                return r*n+c
            for swap in (False,True):
                board=[0]*(n*n)
                for i,v in enumerate(level['solution'] if answer_only else level['givens']):board[transform(i)]=3-v if swap and v else v
                edges=() if answer_only else tuple(sorted((min(transform(e['a']),transform(e['b'])),max(transform(e['a']),transform(e['b'])),e['same']) for e in level['links']))
                forms.append((n,tuple(board),edges))
    return min(forms)


def rules(answer):
    atoms=[]
    for axis,line in enumerate(logic.units(N)):
        direction='row' if axis<N else 'column';line_number=axis%N
        for p in range(N-2):
            a,b,c=line[p:p+3]
            if answer[a]==answer[b]!=answer[c]:atoms.append((c,(a,b),'pair',direction,line_number))
            if answer[a]!=answer[b]==answer[c]:atoms.append((a,(b,c),'pair',direction,line_number))
            if answer[a]==answer[c]!=answer[b]:atoms.append((b,(a,c),'gap',direction,line_number))
        for target in line:
            supports=tuple(c for c in line if answer[c]!=answer[target])
            atoms.append((target,supports,'quota',direction,line_number))
    for r in range(N):
        for c in range(N):
            a=r*N+c
            for b in (a+1 if c<N-1 else -1,a+N if r<N-1 else -1):
                if b<0:continue
                kind='equal' if answer[a]==answer[b] else 'opposite';direction='row' if a//N==b//N else 'column'
                atoms.extend([(b,(a,),kind,direction,r if direction=='row' else c),(a,(b,),kind,direction,r if direction=='row' else c)])
    return atoms

# A primitive can be followed by a dependent primitive on its crossing line.
# + = dependent next deduction; / = independent entry. H/V set the axis.
RECIPES={
 211: 'pairH+quotaV+pairH',212: 'pairV+equalH+quotaV',213: 'gapH/pairV+quotaH',214: 'equalH+oppositeV+pairH',215: 'pairH/gapV',
 216: 'pairH+equalV+quotaV',217: 'equalV+gapH+pairV',218: 'quotaH+equalV+pairH',219: 'gapH/pairV+quotaH',220: 'pairH+gapV+equalH+quotaV',
 221: 'equalH+oppositeV+pairH',222: 'equalV+oppositeV+quotaH',223: 'oppositeH+equalV+pairH',224: 'equalH/oppositeV+quotaH',225: 'equalH+oppositeV',
 226: 'equalH+oppositeV+gapH',227: 'quotaH+equalV+oppositeH',228: 'equalH+pairV+oppositeH',229: 'equalH/oppositeV+quotaH',230: 'equalH+oppositeV+pairH+quotaV',
 231: 'pairH+quotaV+pairH',232: 'pairV+quotaH+pairV',233: 'quotaH+quotaV+pairH',234: 'gapH+pairV+quotaH',235: 'pairH/pairV',
 236: 'pairH+equalV+quotaH',237: 'pairV+gapH+quotaV',238: 'pairH+quotaV+pairH',239: 'pairH+quotaV+pairH+quotaV',240: 'equalH+quotaV+gapH+pairV',
 241: 'gapH+quotaV+pairH',242: 'pairV+oppositeH+quotaV',243: 'gapH/pairV+quotaH',244: 'equalH+oppositeV+pairH',245: 'pairH/gapV',
 246: 'pairH+equalV+quotaV',247: 'equalV+gapH+pairV',248: 'quotaH+equalV+pairH',249: 'gapH/pairV+quotaH',250: 'pairH+gapV+equalH+quotaV',
 251: 'equalH+quotaV',252: 'oppositeV+pairH',253: 'equalH+quotaV',254: 'oppositeV+pairH',255: 'equalH+quotaV',
 256: 'oppositeV+pairH',257: 'equalH+quotaV',258: 'oppositeV+pairH',259: 'equalH+quotaV',260: 'oppositeV+pairH',
}


def parse(recipe):
    import re
    parts=re.split(r'([+/])',recipe)
    return [(parts[i][:-1], 'row' if parts[i][-1]=='H' else 'column', i>0 and parts[i-1]=='+') for i in range(0,len(parts),2)]


def choose_recipe(lid,answer,rng):
    atoms=rules(answer); givens=set();targets=[];chosen=[]
    def visit(k):
        if k==len(spec):return True
        kind,axis,dependent=spec[k]
        choices=[a for a in atoms if a[2]==kind and a[3]==axis and a[0] not in givens and a[0] not in targets]
        rng.shuffle(choices)
        for atom in choices:
            target,supports,_,direction,line=atom
            if dependent and targets[-1] not in supports:continue
            r,c=divmod(target,N)
            if k==0 and lid in (217,247) and not(1<r<N-2 and 1<c<N-2):continue
            if k==0 and 231<=lid<=240 and not(r in (0,1,N-2,N-1) or c in (0,1,N-2,N-1)):continue
            new=set(supports)-set(targets)-givens
            givens.update(new);targets.append(target);chosen.append(atom)
            if visit(k+1):return True
            chosen.pop();targets.pop();givens.difference_update(new)
        return False
    spec=parse(RECIPES[lid])
    if not visit(0):return None
    return givens,set(targets),chosen


def recipe_proof(level,chosen):
    board=level['givens'][:];proof=[]
    for target,supports,kind,axis,line in chosen:
        assert board[target]==0 and all(board[s]!=0 for s in supports)
        opts=logic.candidates(N,board,[(e['a'],e['b'],e['same']) for e in level['links']],target)
        assert opts==[level['solution'][target]],(level['id'],target,opts)
        board[target]=level['solution'][target]
        proof.append(dict(cell=target,value=board[target],rule=kind,axis=axis,line=line+1,supports=list(supports)))
    return proof


def position(i):return f'R{i//N+1}C{i%N+1}'


def generate():
    global N
    plans={int(r['id']):r for r in csv.DictReader((ROOT/'Docs/Soluna500LevelIdeas.csv').open())}
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=210]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 211–260','',
      'Fifty original puzzles: Compact Interlude (211–220) revisits 6×6; Bent Constellations, Open Courtyard and Twin Harbors (221–250) use 8×8 mixed rules; Candidate Lines (251–260) introduces legal-line agreement. Every Candidate Lines puzzle needs at least one explained pattern comparison after direct moves stall. Recovery checkpoints have more anchors. Difficulty remains provisional until human playtesting.','',
      'Every puzzle has one solution and a full explained walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended opening is present in the actual board. Candidate Lines additionally requires a line-consensus step in the complete solve. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(211,261):
        N=6 if lid<=220 else 8
        rng=random.Random(2710212600+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=(16 if checkpoint else 13 if lid%10 in (1,2) else 12) if N==6 else (28 if checkpoint else 26 if lid%10 in (1,2) else 24)
        if lid>=251:target=25 if checkpoint else 20 if lid==259 else 22
        found=None
        for attempt in range(2200):
            answer=logic.solution(N);shell=dict(size=N,solution=answer,givens=answer,links=[])
            if canonical(shell,True) in answers:continue
            recipe=choose_recipe(lid,answer,rng)
            if recipe is None:continue
            required,blanks,chosen=recipe
            links={}
            for c,support,kind,_,_ in chosen:
                if kind in ('equal','opposite'):
                    a,b=sorted((c,support[0]));links[a,b]=(a,b,answer[a]==answer[b])
            candidates=[(r*N+c,r*N+c+1) for r in range(N) for c in range(N-1)]+[(r*N+c,(r+1)*N+c) for r in range(N-1) for c in range(N)]
            rng.shuffle(candidates)
            desired=(7 if lid>=251 else 5 if N==8 else 4)+(lid%3)
            for a,b in candidates:
                if len(links)>=desired:break
                if a in required and b in required:continue
                
                
                links[a,b]=(a,b,answer[a]==answer[b])
            edges=list(links.values());board=answer[:]
            solve=advanced.walk if lid>=251 else logic.walk
            for c in blanks:board[c]=0
            if solve(N,board,edges) is None:continue
            order=[c for c in range(N*N) if c not in required and c not in blanks];rng.shuffle(order)
            for c in order:
                if sum(bool(v) for v in board)<=target:break
                old=board[c];board[c]=0
                if solve(N,board,edges) is None:board[c]=old
            if sum(bool(v) for v in board)>target:continue
            edges=[e for e in edges if not(board[e[0]] and board[e[1]])]
            steps=solve(N,board,edges)
            if steps is None:continue
            if lid>=251:
                comparisons=[step for step in steps if step[3] is not None]
                if not comparisons:continue
                if max(len(step[3]['patterns']) for step in comparisons)>6:continue
                if lid==251 and comparisons[0][3]['axis']!=0:continue
                if lid==252 and comparisons[0][3]['axis']!=1:continue
                if lid==255 and len(comparisons)!=1:continue
                if lid==257 and len(comparisons)<2:continue
                if lid==258 and not any(a[3]['axis']==1 and b[3]['axis']==0 for a,b in zip(comparisons,comparisons[1:])):continue
                if lid==260 and len(comparisons)<2:continue
                # The signed-filter briefs must really eliminate patterns with an
                # internal sign, rather than merely display decorative links.
                if lid in (254,260):
                    trial=board[:];signed=False
                    for cell,value,_,detail in steps:
                        if detail:
                            axis,line=detail['axis'],detail['line']
                            indices={line*N+p if axis==0 else p*N+line for p in range(N)}
                            if any(a in indices and b in indices for a,b,_ in edges):
                                plain=advanced.line_patterns(N,trial,[],axis,line)
                                signed|=len(plain)>len(detail['patterns'])
                        trial[cell]=value
                    if not signed:continue
            elif not any('requires' in reason for _,_,reason in steps):continue
            level=dict(id=lid,size=N,revision=1,title=plan['title'],focus=plan['focus'],introduction={
               'mixed':'Combine pairs, gaps and links. Each line needs '+('three' if N==6 else 'four')+' suns and moons; follow one fact into its crossing line.',
               'chains':'Follow the actual = and × signs around each bend. Use each endpoint to check the next pair, gap or count.',
               'cross':'Let a border deduction unlock its crossing line, then carry the result into the open center.',
               'line':'When simple moves pause, compare legal patterns for one row or column. Place a symbol only where all patterns agree.',
               'pairs':'Find matching neighbors along a row or column. Place the opposite beside the pair, then check the crossing line.',
               'gaps':'Look for matching symbols with a one-cell gap. Fill the opposite symbol, then check the crossing line.',
               'equals':'Follow matching symbols around = link turns. At each endpoint, check pairs and the line count.',
               'opposites':'Follow × paths to opposite symbols. Two × steps return to the same symbol; check each crossing line.',
               'quota':'Each eight-cell line needs four suns and four moons. Count the whole line, including symbols on both sides of blank segments.',
               'transition':'A wider board, the same rules: four suns and four moons in every row and column. Start with the clearest line.',
            }[plan['focus']],givens=board,solution=answer,links=[dict(a=a,b=b,same=same) for a,b,same in sorted(edges)])
            signature=canonical(level)
            if signature in seen:continue
            if logic.count(N,board,edges)!=1:continue
            proof=recipe_proof(level,chosen)
            found=(level,steps,proof,signature);break
        if found is None:raise RuntimeError(f'Unable to author level {lid}')
        level,steps,proof,signature=found;seen.add(signature);answers.add(canonical(level,True))
        asset=ROOT/f'Assets/Resources/SolunaLevels/level_{lid:03}.json';asset.write_text(json.dumps(level,indent=2)+'\n')
        meta=Path(str(asset)+'.meta')
        if not meta.exists():meta.write_text(f'fileFormatVersion: 2\nguid: {uuid.uuid5(uuid.NAMESPACE_URL,"soluna-level-"+str(lid)).hex}\nTextScriptImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
        if lid<251:steps=[(*step,None) for step in steps]
        row=dict(id=lid,size=N,givens=sum(bool(v) for v in level['givens']),links=len(level['links']),solutions=1,directDeductions=sum(detail is None for _,_,_,detail in steps),lineDeductions=sum(detail is not None for _,_,_,detail in steps),checkpoint=checkpoint,recipe=RECIPES[lid],proof=proof,walkthrough=[dict(cell=i,value=v,reason=reason,comparison=detail) for i,v,reason,detail in steps])
        report.append(row)
        docs += [f'## {lid} — {level["title"]}','',f'**{N}×{N} · {row["givens"]} fixed · {row["links"]} links · {len(steps)} explained deductions'+(' · lighter checkpoint**' if checkpoint else '**'),'', '**Plan brief:** '+plan['idea'],'','**Starting grid**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in level['givens'][r*N:(r+1)*N]))
        docs+=['```','','**Links**','']
        for e in level['links']:docs.append(f'- {position(e["a"])} {"=" if e["same"] else "×"} {position(e["b"])}')
        docs+=['','**Available chapter opening**','']
        for k,p in enumerate(proof,1):docs.append(f'{k}. {position(p["cell"])} = {"sun" if p["value"]==1 else "moon"}: {p["rule"]} in {p["axis"]} {p["line"]}, using '+', '.join(position(c) for c in p['supports'])+'.')
        docs+=['','**Complete hint walkthrough**','']
        for k,(i,v,reason,detail) in enumerate(steps,1):docs.append(f'{k}. {position(i)} = {"sun" if v==1 else "moon"}. {reason}'+(' Patterns: '+', '.join(''.join('.SM'[v] for v in pattern) for pattern in detail['patterns'])+'.' if detail else ''))
        docs+=['','**Solution**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in answer[r*N:(r+1)*N]))
        docs+=['```','']
        print(f'{lid}: {row["givens"]} fixed, {row["links"]} links, {len(steps)} deductions; {RECIPES[lid]}',flush=True)
    for lid,digest in preserved.items():assert hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{lid:03}.json').read_bytes()).hexdigest()==digest
    (ROOT/'Docs/Levels211-260.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels211-260-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=50,previous210LevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
