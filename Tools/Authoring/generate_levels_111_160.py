"""Author levels 111–160 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–110 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_111_160.py
"""
import csv
import hashlib
import json
import random
import uuid
from pathlib import Path
import generate_opening as logic
ROOT=Path(__file__).resolve().parents[2]
N=6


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
 111:'gapH+pairV+quotaH',112:'gapV+quotaH+pairV',113:'gapH/gapV+quotaH',114:'gapH+pairV+gapH',115:'gapH/gapV',
 116:'equalV+gapH+pairV',117:'gapH+pairV+quotaH',118:'gapV+quotaH+pairV',119:'gapH+gapV+quotaH',120:'equalH+gapV+pairH+quotaV',
 121:'equalH+quotaV+pairH',122:'equalV+pairH+quotaV',123:'equalH+equalV+quotaH',124:'equalV+equalH+quotaV',125:'equalH/equalV',
 126:'equalH+oppositeV+pairH',127:'equalV+equalH+quotaV',128:'equalH+gapV+pairH',129:'equalV+quotaH+pairV',130:'equalH+equalV+oppositeH+quotaV',
 131:'oppositeH+quotaV+pairH',132:'oppositeV+pairH+quotaV',133:'oppositeH+oppositeH+quotaV',134:'oppositeH+oppositeV+pairH',135:'oppositeH/oppositeV',
 136:'oppositeH+equalV+oppositeH',137:'oppositeV+quotaH+pairV',138:'oppositeH+gapV+quotaH',139:'quotaH+oppositeV+oppositeH',140:'oppositeH+oppositeV+quotaH+pairV',
 141:'pairH+quotaV+pairH',142:'quotaV+pairH+quotaV',143:'quotaH+pairV+quotaH',144:'equalH+quotaV+pairH',145:'quotaH/quotaV',
 146:'equalH+equalV+quotaH',147:'oppositeV+quotaH+pairV',148:'quotaH+quotaV+quotaH',149:'pairV+quotaH+pairV+quotaH',150:'quotaH+gapV+oppositeH',
 151:'quotaH+pairV',152:'quotaV+pairH',153:'gapH+pairV+quotaH',154:'quotaH+gapV+pairH',155:'quotaH/quotaV',
 156:'equalH+quotaV+pairH',157:'oppositeV+pairH+quotaV',158:'pairH+quotaV+pairH',159:'quotaV+pairH+gapV',160:'equalH+gapV+pairH+quotaV',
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
            if k==0:
                r,c=divmod(target,N)
                if lid==117 and not(0<r<N-1 and 0<c<N-1):continue
                if 131<=lid<=140 and lid not in (135,139) and not(r in (0,1,N-2,N-1) or c in (0,1,N-2,N-1)):continue
                if lid==151 and line!=0:continue
                if lid==152 and line!=0:continue
                if lid==159 and c not in (0,N-1):continue
            if lid==113 and k==1 and answer[target]==answer[targets[0]]:continue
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
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=110]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 111–160','',
      'Fifty original puzzles implementing Hidden Windows, Equal Turns, Alternating Trails, The Last Third, and Wider Horizon. Levels 111–150 are 6×6 with three of each symbol per line. Levels 151–160 introduce 8×8 with four of each, generous anchors, and familiar direct rules. All target medium difficulty; levels ending in 5 are lighter checkpoints. Human playtest calibration remains future work.','',
      'Every puzzle has one solution and a full direct-rule walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended technique is present in the actual starting board, rather than only in its title. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(111,161):
        N=8 if lid>=151 else 6
        rng=random.Random(2610202800+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=(36 if checkpoint else 34 if lid<=152 else 30) if N==8 else (16 if checkpoint else 13 if lid%10 in (1,2) else 11)
        found=None
        for attempt in range(1600):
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
                if 121<=lid<=125 and answer[a]!=answer[b]:continue
                if 131<=lid<=135 and answer[a]==answer[b]:continue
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
               'gaps':'Look for matching symbols with a one-cell gap. Fill the opposite symbol, then check the crossing line.',
               'equals':'Follow matching symbols around = link turns. At each endpoint, check pairs and the line count.',
               'opposites':'Follow × paths to opposite symbols. Two × steps return to the same symbol; check each crossing line.',
               'quota':'Each six-cell line needs three suns and three moons. Use a pair or link to reach that count.',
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
    (ROOT/'Docs/Levels111-160.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels111-160-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=50,originalLevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
