"""Author levels 11–60 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–10 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_11_60.py
"""
import csv
import hashlib
import itertools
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
 11:'pairH+quotaV',12:'pairV+quotaH',13:'pairH/pairH',14:'pairH+pairV+pairH',15:'pairH/pairV',
 16:'pairH+oppositeV+pairH',17:'pairH+gapV',18:'pairV+quotaH',19:'pairH+pairV+pairH',20:'pairH/pairV+gapH+quotaV',
 21:'gapH+pairV',22:'gapV+quotaH',23:'gapH/gapV',24:'gapH+pairV',25:'gapH/gapV',
 26:'equalV+gapH',27:'gapH+pairV',28:'gapH+quotaV',29:'gapH+gapV',30:'equalH+gapV+pairH',
 31:'equalH+quotaV',32:'equalV+pairH',33:'equalH+equalV',34:'equalH+equalV+quotaH',35:'equalH/equalV',
 36:'equalH+oppositeV',37:'equalH+equalV+quotaH',38:'equalV+gapH',39:'equalH+quotaV+pairH',40:'equalH+equalV+oppositeH+quotaV',
 41:'oppositeH+quotaV',42:'oppositeV+pairH',43:'oppositeH+oppositeH',44:'oppositeH+oppositeV+pairH',45:'oppositeH/oppositeV',
 46:'oppositeH+equalV+oppositeH',47:'oppositeH+quotaV',48:'oppositeV+gapH',49:'quotaH+oppositeV+oppositeH',50:'oppositeH+oppositeV+quotaH',
 51:'pairH+quotaV',52:'quotaV+pairH',53:'quotaH+pairV',54:'equalH+quotaV',55:'quotaH/quotaV',
 56:'equalH+equalV+quotaH',57:'oppositeH+quotaV',58:'quotaH+quotaV+quotaH',59:'pairH+quotaV+pairH+quotaV',60:'quotaH+gapV+oppositeH',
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
                if lid==11 and not(target//N in (0,N-1) and target%N in (0,N-1)):continue
                if lid==17 and not(0<target%N<N-1):continue
                if lid in (21,27) and target//N not in (2,3):continue
                if lid==27 and not(0<target%N<N-1):continue
                if lid==41 and not(target%N in (0,1,N-2,N-1)):continue
            if lid==13 and k==1 and (set(supports)!=set(chosen[0][1]) or target==targets[0]):continue
            if lid==23 and k==1 and answer[target]==answer[targets[0]]:continue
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
    plans={int(r['id']):r for r in csv.DictReader((ROOT/'Docs/Soluna500LevelIdeas.csv').open())}
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=10]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 11–60','',
      'Fifty original 6×6 puzzles implementing Dawn Lines, Quiet Gaps, Equal Footing, Opposite Shores, and Count the Light. Each row and column requires three suns and three moons. Difficulty remains an easy consolidation arc; levels ending in 5 have more fixed clues as recovery puzzles. Human playtest calibration remains future work.','',
      'Every puzzle has one solution and a full direct-rule walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended technique is present in the actual starting board, rather than only in its title. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(11,61):
        rng=random.Random(2610202600+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=17 if checkpoint else 15 if lid%10 in (1,2) else 14 if lid<=40 else 13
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
            desired=2+(lid%3)
            for a,b in candidates:
                if len(links)>=desired:break
                if a in required and b in required:continue
                if 31<=lid<=35 and answer[a]!=answer[b]:continue
                if 41<=lid<=45 and answer[a]==answer[b]:continue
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
               'pairs':'Start with a matching pair. Its neighbor must be the opposite symbol; then check the crossing line.',
               'gaps':'Matching symbols with a one-cell gap force the opposite symbol between them. Look across and down.',
               'equals':'Follow = signs to matching symbols. Use the result to open a pair, a gap, or a three-of-each count.',
               'opposites':'Follow × signs to the opposite symbol. Each new endpoint can unlock a crossing line.',
               'quota':'Each row and column needs three suns and three moons. Reach a quota, then fill the other symbol.',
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
        docs += [f'## {lid} — {level["title"]}','',f'**6×6 · {row["givens"]} fixed · {row["links"]} links · {len(steps)} direct deductions'+(' · lighter checkpoint**' if checkpoint else '**'),'', '**Plan brief:** '+plan['idea'],'','**Starting grid**','','```']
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
    (ROOT/'Docs/Levels11-60.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels11-60-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=50,originalLevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
