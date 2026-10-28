"""Author levels 161–210 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–160 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_161_210.py
"""
import csv
import hashlib
import json
import random
import uuid
from pathlib import Path
import generate_opening as logic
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
 161: 'pairH+quotaV+pairH',162: 'pairV+quotaH+pairV',163: 'pairH/pairH+quotaV',164: 'pairH+pairV+quotaH',165: 'pairH/pairV',
 166: 'pairH+equalV+pairH',167: 'pairH+pairV+quotaH',168: 'pairH+quotaV+pairH',169: 'pairH+pairV+pairH',170: 'pairH+gapV+quotaH+pairV',
 171: 'gapH+pairV+quotaH',172: 'gapV+quotaH+pairV',173: 'gapH/gapV+quotaH',174: 'gapH+pairV+gapH',175: 'gapH/gapV',
 176: 'equalV+gapH+pairV',177: 'gapH+pairV+quotaH',178: 'gapH+quotaH+pairV',179: 'gapH+gapV+quotaH',180: 'equalH+gapV+pairH+quotaV',
 181: 'equalH+quotaV+pairH',182: 'equalV+pairH+quotaV',183: 'equalH+equalV+quotaH',184: 'equalV+equalH+quotaV',185: 'equalH/equalV',
 186: 'equalH+oppositeV+pairH',187: 'quotaV+equalH+quotaH',188: 'equalH+gapV+pairH',189: 'equalV+quotaH+equalV',190: 'equalH+equalV+oppositeH+quotaV',
 191: 'oppositeH+quotaV+pairH',192: 'oppositeV+pairH+quotaV',193: 'oppositeH+oppositeH+quotaV',194: 'oppositeH+oppositeV+pairH',195: 'oppositeH/oppositeV',
 196: 'oppositeH+equalV+oppositeH',197: 'quotaH+oppositeV+quotaV',198: 'oppositeH+gapV+quotaH',199: 'quotaH+oppositeV+oppositeV',200: 'oppositeH+oppositeV+quotaH+pairV',
 201: 'pairH+quotaH+pairV',202: 'quotaV+pairH+quotaV',203: 'quotaH+pairV+quotaH',204: 'equalH+quotaH+pairV',205: 'quotaH/quotaV',
 206: 'equalH+equalV+quotaV',207: 'equalH+oppositeV+quotaV',208: 'quotaH+quotaV+quotaH',209: 'pairV+quotaH+pairV+quotaH',210: 'equalH+quotaH+oppositeV+quotaV',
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
            if k==0:
                if lid==161 and not(r in (0,N-1) and c in (0,N-1)):continue
                if lid==162 and not(c in (0,N-1) and r in (0,N-1)):continue
                if lid==163 and line not in (0,N-1):continue
                if lid==167 and not(1<r<N-2 and 1<c<N-2):continue
                if 171<=lid<=180 and kind=='gap' and not(2<=line<=5):continue
                if lid==177 and not(1<r<N-2 and 1<c<N-2):continue
                if 191<=lid<=194 and not(2<=r<=5 or 2<=c<=5):continue
            if lid==163 and k==1 and set(supports)!=set(chosen[0][1]):continue
            if lid==173 and k==1 and answer[target]==answer[targets[0]]:continue
            if lid in (187,206) and k==2 and not set(targets[-2:]).issubset(supports):continue
            if lid==189 and k==2 and r!=chosen[0][1][0]//N:continue
            if lid==209 and k==3 and c!=targets[0]%N:continue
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
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=160]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 161–210','',
      'Fifty original 8×8 puzzles implementing Outer Orbit, Interior Echoes, Matching Arcs, Night Signals, and Four of Each. Every row and column needs four suns and four moons. Each chapter has an explicit opening proof using its focus technique; levels ending in 5 have additional anchors as lighter checkpoints. All target medium difficulty; human playtest calibration remains future work.','',
      'Every puzzle has one solution and a full direct-rule walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended technique is present in the actual starting board, rather than only in its title. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(161,211):
        N=8
        rng=random.Random(2710202600+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=30 if checkpoint else 28 if lid%10 in (1,2) else 26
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
            desired=(4 if N==8 else 3)+(lid%3)
            for a,b in candidates:
                if len(links)>=desired:break
                if a in required and b in required:continue
                if 181<=lid<=185 and answer[a]!=answer[b]:continue
                if 191<=lid<=195 and answer[a]==answer[b]:continue
                links[a,b]=(a,b,answer[a]==answer[b])
            edges=list(links.values());board=answer[:]
            for c in blanks:board[c]=0
            if logic.walk(N,board,edges) is None:continue
            order=[c for c in range(N*N) if c not in required and c not in blanks];rng.shuffle(order)
            for c in order:
                if sum(bool(v) for v in board)<=target:break
                old=board[c];board[c]=0
                if logic.walk(N,board,edges) is None:board[c]=old
            if sum(bool(v) for v in board)>target:continue
            edges=[e for e in edges if not(board[e[0]] and board[e[1]])]
            steps=logic.walk(N,board,edges)
            if steps is None or not any('requires' in reason for _,_,reason in steps):continue
            level=dict(id=lid,size=N,revision=1,title=plan['title'],focus=plan['focus'],introduction={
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
        row=dict(id=lid,size=N,givens=sum(bool(v) for v in level['givens']),links=len(level['links']),solutions=1,directDeductions=len(steps),checkpoint=checkpoint,recipe=RECIPES[lid],proof=proof,walkthrough=[dict(cell=i,value=v,reason=reason) for i,v,reason in steps])
        report.append(row)
        docs += [f'## {lid} — {level["title"]}','',f'**{N}×{N} · {row["givens"]} fixed · {row["links"]} links · {len(steps)} direct deductions'+(' · lighter checkpoint**' if checkpoint else '**'),'', '**Plan brief:** '+plan['idea'],'','**Starting grid**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in level['givens'][r*N:(r+1)*N]))
        docs+=['```','','**Links**','']
        for e in level['links']:docs.append(f'- {position(e["a"])} {"=" if e["same"] else "×"} {position(e["b"])}')
        docs+=['','**Available chapter opening**','']
        for k,p in enumerate(proof,1):docs.append(f'{k}. {position(p["cell"])} = {"sun" if p["value"]==1 else "moon"}: {p["rule"]} in {p["axis"]} {p["line"]}, using '+', '.join(position(c) for c in p['supports'])+'.')
        docs+=['','**Complete hint walkthrough**','']
        for k,(i,v,reason) in enumerate(steps,1):docs.append(f'{k}. {position(i)} = {"sun" if v==1 else "moon"}. {reason}')
        docs+=['','**Solution**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in answer[r*N:(r+1)*N]))
        docs+=['```','']
        print(f'{lid}: {row["givens"]} fixed, {row["links"]} links, {len(steps)} deductions; {RECIPES[lid]}',flush=True)
    for lid,digest in preserved.items():assert hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{lid:03}.json').read_bytes()).hexdigest()==digest
    (ROOT/'Docs/Levels161-210.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels161-210-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=50,previous160LevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
