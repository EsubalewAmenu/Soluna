"""Author levels 261–310 from explicit proof recipes, then carve unique no-guess boards.
Existing levels 1–260 are read for duplicate checks and never written.
python3 Tools/Authoring/generate_levels_261_310.py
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
RECIPES={261: 'equalH+quotaV', 262: 'oppositeV+pairH', 263: 'equalH+quotaV', 264: 'oppositeV+pairH', 265: 'equalH+quotaV', 266: 'oppositeV+pairH', 267: 'equalH+quotaV', 268: 'oppositeV+pairH', 269: 'equalH+quotaV', 270: 'oppositeV+pairH', 271: 'oppositeH+oppositeV+quotaH', 272: 'equalH+oppositeV+pairH', 273: 'oppositeH+equalV+oppositeH', 274: 'equalV+oppositeH+quotaV', 275: 'equalH+oppositeV', 276: 'oppositeH+equalV+quotaH', 277: 'quotaH+oppositeV+equalH', 278: 'oppositeH+equalV+gapH', 279: 'equalH+oppositeV+quotaH', 280: 'oppositeH+equalV+oppositeH+quotaV', 281: 'equalH+quotaV', 282: 'oppositeV+pairH', 283: 'equalH+quotaV', 284: 'oppositeV+pairH', 285: 'equalH+quotaV', 286: 'oppositeV+pairH', 287: 'equalH+quotaV', 288: 'oppositeV+pairH', 289: 'equalH+quotaV', 290: 'oppositeV+pairH', 291: 'pairH+quotaV+pairH', 292: 'pairV+equalH+quotaV', 293: 'gapH/pairV+quotaH', 294: 'equalH+oppositeV+pairH', 295: 'pairH/gapV', 296: 'pairH+equalV+quotaV', 297: 'equalV+gapH+pairV', 298: 'quotaH+equalV+pairH', 299: 'gapH/pairV+quotaH', 300: 'pairH+gapV+equalH+quotaV', 301: 'equalH+quotaV', 302: 'oppositeV+pairH', 303: 'equalH+quotaV', 304: 'oppositeV+pairH', 305: 'equalH+quotaV', 306: 'oppositeV+pairH', 307: 'equalH+quotaV', 308: 'oppositeV+pairH', 309: 'equalH+quotaV', 310: 'oppositeV+pairH'}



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
            if k==0 and lid==297 and not(1<r<N-2 and 1<c<N-2):continue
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
    existing=[json.loads(p.read_text()) for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')) if int(p.stem[-3:])<=260]
    seen={canonical(l) for l in existing};answers={canonical(l,True) for l in existing}
    preserved={l['id']:hashlib.sha256((ROOT/f'Assets/Resources/SolunaLevels/level_{l["id"]:03}.json').read_bytes()).hexdigest() for l in existing}
    report=[];docs=['# Soluna levels 261–310','',
      'Fifty original puzzles: Quota Reservations (261–270) teaches linked-group budgets; Measured Contrast (271–280) teaches anchored path parity; Shared Certainty (281–290) uses legal-line agreement; Return to Dusk (291–300) offers 6×6 recovery puzzles; Double Horizons (301–310) combines 8×8 line comparisons. Every chapter requires its advertised technique in the verified walkthrough. Difficulty remains provisional until human playtesting.','',
      'Every board has exactly one solution and an explained no-guess solve. Linked budgets enumerate only group orientations and the active line quota; line comparisons enumerate one line at a time. Neither hint reads the authored answer or searches full-board solutions. New boards and answers are distinct under rotation, reflection and sun/moon swapping. Earlier 260 assets are never written.','',
      'S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.','']
    for lid in range(261,311):
        N=6 if 291<=lid<=300 else 8
        rng=random.Random(2710263100+lid);logic.RNG=rng;plan=plans[lid];checkpoint=lid%10==5
        target=(15 if checkpoint else 12 if lid%10 in (1,2) else 10) if N==6 else (25 if checkpoint else 20 if lid%10==9 else 22)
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
            if 261<=lid<=270:
                # Reserve an unanchored same/opposite group for budget reasoning.
                want_same=lid not in (262,264)
                options=[(a,b) for a,b in candidates if (answer[a]==answer[b])==want_same
                         and (b-a==N if lid==263 else b-a==1)]
                if not options:continue
                a,b=options[0]
                if a in required or b in required:continue
                links[a,b]=(a,b,want_same);blanks.update((a,b))
                if lid==264:
                    second=[(x,y) for x,y in options if x//N==a//N and not {x,y}&{a,b} and x not in required and y not in required]
                    if not second:continue
                    x,y=second[0];links[x,y]=(x,y,False);blanks.update((x,y))
                if lid==267:
                    bends=[(x,y) for x,y in candidates if y-x==N and (x in (a,b) or y in (a,b)) and x not in required and y not in required]
                    if not bends:continue
                    x,y=bends[0];links[x,y]=(x,y,answer[x]==answer[y]);blanks.update((x,y))
            edges=sorted(links.values());board=answer[:]
            solve=(lambda n,b,e: advanced.walk(n,b,e,plan['focus'])) if N==8 else logic.walk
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
            if N==8:
                budgets=[step for step in steps if step[3] and step[3].get('kind')=='budget']
                paths=[step for step in steps if step[3] and step[3].get('kind')=='path']
                comparisons=[step for step in steps if step[3] and 'kind' not in step[3]]
                if plan['focus']=='reservation' and not budgets:continue
                if plan['focus']=='parity' and not paths:continue
                if plan['focus'] in ('line','consensus') and not comparisons:continue
                if lid in (269,279) and not comparisons:continue
                if lid==268 and not {0,1}.issubset({s[3]['axis'] for s in budgets}):continue
                if lid==280 and not {0,1}.issubset({s[3]['oppositeSigns']%2 for s in paths}):continue
                if lid in (261,262,263,264,267,270):
                    trial=board[:];witness=False
                    for cell,value,_,detail in steps:
                        if detail and detail.get('kind')=='budget':
                            members=detail['members'];axis=detail['axis']
                            info=advanced.components(N,trial,edges)
                            _,groups,membership,parity=info
                            active={detail['line']*N+p if axis==0 else p*N+detail['line'] for p in range(N)}
                            linked=[g for g in {membership[i] for i in members} if len(groups[g][1])==2]
                            same=any(len({parity[i] for i in members if membership[i]==g})==1 for g in linked)
                            opposite=any(len({parity[i] for i in members if membership[i]==g})==2 for g in linked)
                            if lid==261:witness|=axis==0 and same and cell in members
                            if lid==262:witness|=axis==0 and opposite and cell not in members
                            if lid==263:witness|=axis==1 and same
                            if lid==264:witness|=axis==0 and len(linked)>=2 and sum(len({parity[i] for i in members if membership[i]==g})==2 for g in linked)>=2
                            if lid==267:witness|=any(any(i not in active for i in groups[g][0]) for g in linked)
                            if lid==270:witness|=same and opposite
                        trial[cell]=value
                    if not witness:continue
                if comparisons and max(len(step[3]['patterns']) for step in comparisons)>6:continue
                if lid in (281,282) and len(comparisons[0][3]['patterns'])<2:continue
                if lid in (281,301) and comparisons[0][3]['axis']!=0:continue
                if lid in (282,302) and comparisons[0][3]['axis']!=1:continue
                if lid in (285,305) and len(comparisons)!=1:continue
                if lid in (286,290,307,310) and len(comparisons)<2:continue
                if lid in (288,308) and not any(a[3]['axis']==1 and b[3]['axis']==0 for a,b in zip(comparisons,comparisons[1:])):continue
                if lid in (283,304,310):
                    trial=board[:];signed=False
                    for cell,value,_,detail in steps:
                        if detail and 'kind' not in detail:
                            axis,line=detail['axis'],detail['line']
                            indices={line*N+p if axis==0 else p*N+line for p in range(N)}
                            if any(a in indices and b in indices for a,b,_ in edges):
                                signed|=len(lines.line_patterns(N,trial,[],axis,line))>len(detail['patterns'])
                        trial[cell]=value
                    if not signed:continue
            elif not any('requires' in reason for _,_,reason in steps):continue
            level=dict(id=lid,size=N,revision=1,title=plan['title'],focus=plan['focus'],introduction={
               'reservation':'Count linked blanks together. A matching pair uses two of one symbol; an opposite pair uses one of each. Count only group cells in the active line.',
               'parity':'Follow a linked path from a known symbol. Each × flips the symbol; = keeps it. An even number of × signs means the endpoints match.',
               'consensus':'Compare the legal patterns for a row or column. Keep only patterns matching every clue and sign; place symbols shared by all remaining patterns.',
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
        if N==6:steps=[(*step,None) for step in steps]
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
    (ROOT/'Docs/Levels261-310.md').write_text('\n'.join(docs))
    (ROOT/'Docs/levels261-310-validation.json').write_text(json.dumps(dict(status='PASS',newLevels=50,previous260LevelsUnchanged=True,canonicalPuzzleDuplicates=0,canonicalNewAnswerDuplicates=0,levels=report),indent=2)+'\n')

if __name__=='__main__':generate()
