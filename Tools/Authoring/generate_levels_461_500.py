"""Author levels 461–500 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–460 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_461_500.py
"""
import csv
import hashlib
import json
import random
import uuid
from pathlib import Path
import generate_opening as logic
import soluna_line_logic as lines
import soluna_group_logic as advanced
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
RECIPES={461: 'pairH+quotaV+pairH', 462: 'pairV+equalH+quotaV', 463: 'gapH/pairV+quotaH', 464: 'equalH+oppositeV+pairH', 465: 'pairH/gapV', 466: 'pairH+equalV+quotaV', 467: 'equalV+gapH+pairV', 468: 'quotaH+equalV+pairH', 469: 'gapH/pairV+quotaH', 470: 'pairH+gapV+equalH+quotaV', 471: 'pairH+quotaV+pairH', 472: 'pairV+equalH+quotaV', 473: 'gapH/pairV+quotaH', 474: 'equalH+oppositeV+pairH', 475: 'pairH/gapV', 476: 'pairH+equalV+quotaV', 477: 'equalV+gapH+pairV', 478: 'quotaH+equalV+pairH', 479: 'gapH/pairV+quotaH', 480: 'pairH+gapV+equalH+quotaV', 481: 'oppositeH+oppositeV+quotaH', 482: 'equalH+oppositeV+pairH', 483: 'oppositeH+equalV+oppositeH', 484: 'equalV+oppositeH+quotaV', 485: 'equalH+oppositeV', 486: 'oppositeH+equalV+quotaH', 487: 'quotaH+oppositeV+equalH', 488: 'oppositeH+equalV+gapH', 489: 'equalH+oppositeV+quotaH', 490: 'oppositeH+equalV+oppositeH+quotaV', 491: 'pairH+quotaV+pairH', 492: 'pairV+equalH+quotaV', 493: 'gapH/pairV+quotaH', 494: 'equalH+quotaV', 495: 'pairH/gapV', 496: 'equalH+quotaV', 497: 'oppositeH+equalV', 498: 'oppositeV+pairH', 499: 'equalH+oppositeV+gapH', 500: 'pairH+gapV+equalH+quotaV'}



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
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=460]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 461–500','',
      'The final forty puzzles complete the 500-level campaign: Gentle Crescent (461–470) offers compact 6×6 recovery boards; Solar Assembly (471–480) weaves direct proof routes and line comparisons; Lunar Assembly (481–490) uses matching and opposite path endpoints; Perfect Balance (491–500) combines established techniques, ending with a path, linked-group budget, line agreement and direct balance cascade. Checkpoints have extra anchors. Difficulty remains provisional until human playtesting.','',
      'Every board has exactly one solution and an explained no-guess solve. Linked budgets enumerate only group orientations and the active line quota; line comparisons enumerate one line at a time. Neither hint reads the authored answer or searches full-board solutions. New boards and answers are distinct under rotation, reflection and sun/moon swapping. Earlier 460 assets are never written.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(461,501):
        N=6 if lid<=470 else 8
        rng=random.Random(2710465000+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=(15 if checkpoint else 12 if lid%10 in (1,2) else 10) if N==6 else (24 if checkpoint else 19 if lid%10==9 else 21)
        found=None
        for attempt in range(5000):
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
            desired=(9 if N==8 else 5)+(lid%3)
            for a,b in candidates:
                if len(links)>=desired:break
                if a in required and b in required:continue
                links[a,b]=(a,b,answer[a]==answer[b])
            edges=sorted(links.values());board=answer[:]
            solve=lambda n,b,e: advanced.walk(n,b,e,'parity' if plan['focus']=='finale' else plan['focus'])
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
            budgets=[step for step in steps if step[3] and step[3].get('kind')=='budget']
            paths=[step for step in steps if step[3] and step[3].get('kind')=='path']
            comparisons=[step for step in steps if step[3] and 'kind' not in step[3]]
            if N==6 and any(step[3] for step in steps):continue
            if 471<=lid<=480 and not comparisons:continue
            if plan['focus']=='parity' and not paths:continue
            if plan['focus']=='finale' and not comparisons:continue
            if lid in (496,497,499,500) and not budgets:continue
            if lid in (497,499,500) and not paths:continue
            if lid==481 and not any(s[3]['oppositeSigns']%2==0 for s in paths):continue
            if lid in (482,497) and not any(s[3]['oppositeSigns']%2==1 for s in paths):continue
            if lid==489 and not comparisons:continue
            if lid==490 and not {0,1}.issubset({s[3]['oppositeSigns']%2 for s in paths}):continue
            if comparisons and max(len(step[3]['patterns']) for step in comparisons)>6:continue
            if lid==495 and len(comparisons)!=1:continue
            if lid==498 and not any(a[3]['axis']==0 and b[3]['axis']==1 and c[3]['axis']==0 for a,b,c in zip(comparisons,comparisons[1:],comparisons[2:])):continue
            if lid in (496,497,500):
                trial=board[:];witness=False
                for cell,value,_,detail in steps:
                    if detail and detail.get('kind')=='budget':
                        _,groups,membership,parity=advanced.components(N,trial,edges)
                        members=detail['members']
                        matching=any(len(groups[g][1])==2 and len([i for i in members if membership[i]==g])>=2 and len({parity[i] for i in members if membership[i]==g})==1 for g in {membership[i] for i in members})
                        witness|=(detail['axis']==1 if lid==497 else matching)
                    trial[cell]=value
                if not witness:continue
            level=dict(id=lid,size=N,revision=1,title=plan['title'],focus=plan['focus'],introduction={
               'finale':'Bring the Soluna techniques together: follow anchored paths, count unresolved linked groups, compare legal line patterns, and finish each line in balance.',
               'reservation':'Count linked blanks together. A matching pair uses two of one symbol; an opposite pair uses one of each. Count only group cells in the active line.',
               'parity':'Follow a linked path from a known symbol. Each × flips the symbol; = keeps it. An even number of × signs means the endpoints match.',
               'consensus':'Compare the legal patterns for a row or column. Keep only patterns matching every clue and sign; place symbols shared by all remaining patterns.',
               'mixed':('A compact review: use pairs, gaps, links and three of each symbol per line.' if N==6 else 'Weave together links, gaps and four-of-each counts. When direct moves pause, compare legal line patterns.'),
               'chains':'Follow the mixed linked path from a known symbol. Each × flips the symbol; = keeps it. Use the endpoint in the crossing line.',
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
        row=dict(id=lid,size=N,givens=sum(bool(v) for v in level['givens']),links=len(level['links']),solutions=1,directDeductions=sum(detail is None for _,_,_,detail in steps),lineDeductions=sum(detail is not None and 'kind' not in detail for _,_,_,detail in steps),budgetDeductions=sum(detail is not None and detail.get('kind')=='budget' for _,_,_,detail in steps),pathDeductions=sum(detail is not None and detail.get('kind')=='path' for _,_,_,detail in steps),checkpoint=checkpoint,recipe=RECIPES[lid],proof=proof,walkthrough=[dict(cell=i,value=v,reason=reason,comparison=detail) for i,v,reason,detail in steps])
        report.append(row)
        docs += [f'## {lid} — {level["title"]}','',f'**{N}×{N} · {row["givens"]} fixed · {row["links"]} links · {len(steps)} explained deductions'+(' · lighter checkpoint**' if checkpoint else '**'),'', '**Plan brief:** '+plan['idea'],'','**Starting grid**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in level['givens'][r*N:(r+1)*N]))
        docs+=['```','','**Links**','']
        for e in level['links']:docs.append(f'- {position(e["a"])} {"=" if e["same"] else "×"} {position(e["b"])}')
        docs+=['','**Available chapter opening**','']
        for k,p in enumerate(proof,1):docs.append(f'{k}. {position(p["cell"])} = {"sun" if p["value"]==1 else "moon"}: {p["rule"]} in {p["axis"]} {p["line"]}, using '+', '.join(position(c) for c in p['supports'])+'.')
        docs+=['','**Complete hint walkthrough**','']
        for k,(i,v,reason,detail) in enumerate(steps,1):docs.append(f'{k}. {position(i)} = {"sun" if v==1 else "moon"}. {reason}'+(' Patterns: '+', '.join(''.join('.SM'[v] for v in pattern) for pattern in detail['patterns'])+'.' if detail and 'patterns' in detail else ' Path: '+', '.join(position(i) for i in detail['path'])+'.' if detail else ''))
        docs+=['','**Solution**','','```']
        for r in range(N):docs.append(' '.join('.SM'[v] for v in answer[r*N:(r+1)*N]))
        docs+=['```','']
        print(f'{lid}: {row["givens"]} fixed, {row["links"]} links, {len(steps)} deductions; {RECIPES[lid]}',flush=True)
    for lid,digest in preserved.items():assert hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{lid:03}.json').read_bytes()).hexdigest()==digest
    (ROOT/'Docs/Levels461-500.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels461-500-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=40,previous460LevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
