"""Create the 500-row Soluna design catalog; never creates runtime puzzle assets."""
import csv
import json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]

# Each chapter has a distinct spatial premise and learning objective.
# IDs 11-500 are implementation briefs, not claims of authored/verified puzzles.
CHAPTERS=[
 ('Dawn Lines','pairs','6','Easy','top and bottom edges','Extend visible pairs toward the edge before crossing into columns.'),
 ('Quiet Gaps','gaps','6','Easy','the two middle rows','Use separated twins to force a middle symbol, then resolve the intersecting count.'),
 ('Equal Footing','equals','6','Easy','short horizontal link paths','Carry one known symbol across = signs without confusing them with an alternating pattern.'),
 ('Opposite Shores','opposites','6','Easy','left and right border columns','Transfer a known symbol across × signs and finish the border quotas.'),
 ('Count the Light','quota','6','Easy','alternating dense and sparse rows','Reach a three-symbol quota with deductions, then fill the remaining opposite symbols.'),
 ('Crossroads','cross','6','Easy–medium','four central intersections','Let a finished row unlock a column which sends a deduction back into another row.'),
 ('Corner Lanterns','mixed','6','Easy–medium','four corners with a sparse center','Start in a corner and carry facts inward rather than treating corners as independent puzzles.'),
 ('Paired Bridges','chains','6','Easy–medium','two-cell bridges between clue clusters','Combine matching and opposite links across a short bend.'),
 ('Evening Review','mixed','6','Easy–medium','offset clue clusters around the perimeter','Review every opening rule with several visible entry points and a gentle chapter finale.'),
 ('Vertical Rhythm','pairs','6','Medium','staggered pairs in outer and inner columns','Find vertical pairs before scanning rows, reducing reliance on the top-left clue.'),
 ('Hidden Windows','gaps','6','Medium','three-cell windows spread across all six rows','Connect a gap completion to a neighboring pair without inferring any diagonal rule.'),
 ('Equal Turns','equals','6','Medium','L-shaped paths of = signs','Follow matching symbols around a corner while checking the quotas of both crossing lines.'),
 ('Alternating Trails','opposites','6','Medium','zigzag paths of × signs','Track odd and even numbers of opposite links, starting from a visible anchor.'),
 ('The Last Third','quota','6','Medium','rows one symbol short of their quota','Use a third sun or moon reached by a link to finish the remaining cells in its line.'),
 ('Wider Horizon','transition','8','Medium','an 8×8 board with generous anchors','Introduce four suns and four moons per line while keeping deductions short and visible.'),
 ('Outer Orbit','pairs','8','Medium','the outer ring of an 8×8 board','Use perimeter pairs to open several interior rows without guessing the center.'),
 ('Interior Echoes','gaps','8','Medium','gaps in the central four rows','Recognize separated twins on a wider board and transfer their results through columns.'),
 ('Matching Arcs','equals','8','Medium','disjoint arcs of horizontal and vertical = links','Carry anchored matching symbols through a larger board without assuming visual symmetry.'),
 ('Night Signals','opposites','8','Medium','short × paths crossing the central axes','Use opposite links as local facts, then check four-of-each balance in the crossing lines.'),
 ('Four of Each','quota','8','Medium','near-complete quotas in widely separated lines','Complete four-of-each counts even when a line has several disconnected blank segments.'),
 ('Compact Interlude','mixed','6','Medium recovery','a compact 6×6 board with distributed clues','Return to the smaller grid to consolidate wider-board skills at a calmer pace.'),
 ('Bent Constellations','chains','8','Medium–hard','bent mixed-link paths joining row and column anchors','Read a mixed =/× chain, then use the forced endpoint in an otherwise sparse line.'),
 ('Open Courtyard','cross','8','Medium–hard','an open center framed by clue-bearing rows','Route deductions from the frame into the center through intersecting row and column constraints.'),
 ('Twin Harbors','mixed','8','Medium–hard','two offset clue clusters joined by three corridors','Let a quota finish a bridge, then reopen the opposite cluster through a second corridor.'),
 ('Candidate Lines','line','8','Medium–hard','rows with a small number of legal completions','Use balance and triple restrictions to compare legal completions of a line and retain forced cells.'),
 ('Quota Reservations','reservation','8','Medium–hard','two linked blanks inside a nearly saturated row','Reason about a pair consuming two equal symbols or one of each before either value is known.'),
 ('Measured Contrast','parity','8','Medium–hard','an anchored path with alternating link types','Deduce a distant endpoint from link parity, then use an intermediate quota to propagate backward.'),
 ('Shared Certainty','consensus','8','Hard','crossing lines with two or three legal patterns','Place only symbols common to every remaining legal pattern of a line.'),
 ('Return to Dusk','mixed','6','Medium recovery','small separated clue clusters on 6×6','Provide a shorter recovery puzzle while retaining a compact multi-rule deduction sequence.'),
 ('Double Horizons','line','8','Hard','paired horizontal bands with crossing vertical checks','Reduce legal line patterns using completed crossing cells without requiring different rows.'),
 ('Silent Reservations','reservation','8','Hard','mixed-link pairs in sparse middle rows','Use a same-link pair as a two-symbol reservation and an opposite-link pair as a balanced reservation.'),
 ('Long Lanterns','chains','8','Hard','longer mixed-link paths with two widely spaced anchors','Connect remote anchors through explained link deductions while preventing a single chain from filling the board.'),
 ('Broken Symmetry','mixed','8','Hard','an almost symmetric clue layout with one deliberate offset','Teach that only explicit rules prove a placement; visual symmetry cannot establish a symbol.'),
 ('Narrow Passage','consensus','8','Hard','a central lane bounded by nearly completed lines','Use pattern consensus to force the lane, then release ordinary pair and gap moves on either side.'),
 ('Three Exchanges','cross','8','Hard','three intersecting corridors through a sparse board','Exchange facts between three crossing lines, with a new direct deduction after each exchange.'),
 ('Shorter Night','mixed','6','Medium–hard recovery','a compact board emphasizing clear anchors','Keep expert tools familiar on a small board, with fewer dependent steps and no new technique.'),
 ('Linked Balance','reservation','8','Hard','several short link groups sharing quota-heavy lines','Count the contribution of linked groups, then anchor one group through an intersecting column.'),
 ('Endpoint Truth','parity','8','Hard','two nonintersecting mixed-link routes meeting one row','Use separately anchored endpoint relations and a row count to open the remaining central cells.'),
 ('Pattern Exchange','consensus','8','Hard','sparse rows alternating with sparse columns','Use forced common cells in row patterns to remove column patterns, then reverse the direction.'),
 ('Starlit Weave','mixed','8','Hard','a woven layout of short links and unlinked gaps','Alternate link propagation, line-pattern consensus, and direct gap completions in one readable route.'),
 ('Small Eclipse','line','6','Hard recovery','a 6×6 layout with few but well-placed anchors','Offer a compact expert challenge centered on line patterns rather than long move sequences.'),
 ('Distant Accord','chains','8','Expert','well-separated clue islands connected by sparse link paths','Bridge distant information without speculative placements; every path must yield an explained fact.'),
 ('Balanced Shadows','reservation','8','Expert','multiple quota reservations in rows and columns','Resolve competing same and opposite groups by combining line quotas with crossing-line deductions.'),
 ('Few Clear Stars','consensus','8','Expert','sparse but deliberately distributed anchors','Make clue placement do the work: require an obvious first deduction despite a sparse visual layout.'),
 ('Crossing Proofs','line','8','Expert','interdependent row and column pattern sets','Interleave line-domain reductions with direct placements while giving an explicit reason for each reduction.'),
 ('Gentle Crescent','mixed','6','Medium–hard recovery','a compact recovery layout with several entry points','Give a calm checkpoint before the final three chapters; combine familiar rules without added depth.'),
 ('Solar Assembly','mixed','8','Expert','three complementary clue clusters feeding the center','Review direct rules, linked-group reservations, and pattern consensus in a staged final chapter.'),
 ('Lunar Assembly','parity','8','Expert','remote endpoint relations feeding quota bottlenecks','Combine mixed-link parity and line-domain reasoning, then finish with an ordinary balance cascade.'),
 ('Perfect Balance','finale','8','Expert finale','a central sun-and-moon motif built only from real clues','Close the campaign with a legible proof chain, several fair entry points, and a satisfying final balance.'),
]
assert len(CHAPTERS)==49

# Every row supplies a different local deduction task inside its chapter premise.
PATTERNS={
 'pairs':[
  ('Rim Pair','Place one adjacent matching pair beside an editable edge cell; its forced opposite opens the first crossing column.'),
  ('Vertical Answer','Transpose the opening into a column; the forced opposite completes a row quota.'),
  ('Two Sides','Leave both outer neighbors of an anchored pair blank so one local fact yields two justified placements.'),
  ('Staggered Pairs','Offset two pairs by one row; resolving the first establishes a new pair at the second intersection.'),
  ('Breathing Space','Use extra anchors and two independent pairs for a short consolidation puzzle.'),
  ('Pair and Sign','Let one pair result cross a single mixed link and start a perpendicular pair.'),
  ('Interior Pair','Place the useful pair away from the rim; distinguish its two forbidden extensions from unrelated blank cells.'),
  ('Count After Pair','Make the pair result reach the symbol quota in its crossing line, producing the next batch of opposites.'),
  ('Switchback Pair','Send a pair deduction through a row, into a column, and back into the original band.'),
  ('Pair Review','Combine horizontal and vertical pairs with one gap and one quota finish; require a readable final cascade.'),
 ],
 'gaps':[
  ('Open Window','Show equal symbols separated by one blank; filling that gap creates the first column deduction.'),
  ('Tall Window','Use the vertical form of the separated-twins pattern; finish the crossing row by count.'),
  ('Twin Windows','Provide two separated gaps with different forced symbols; join their deductions through a crossing line.'),
  ('Window and Pair','Make a gap completion create an adjacent pair in a perpendicular line.'),
  ('Clear Window','Add enough anchors for several immediately visible gaps and a short recovery solve.'),
  ('Signed Window','Use one link result as the missing endpoint of a separated-twins pattern.'),
  ('Inside the Band','Put the useful gap in the interior and leave harmless blanks at both line ends.'),
  ('Window Quota','Fill a gap to reach the line quota; finish the remaining opposite symbols without assuming a pattern.'),
  ('Crossed Windows','Let one row gap establish the endpoint of a vertical gap two columns away.'),
  ('Window Review','Combine row and column gaps, a linked endpoint, and a pair extension for the chapter finish.'),
 ],
 'equals':[
  ('First Echo','Anchor one = edge with a given; copy its symbol, then use the crossing line balance.'),
  ('Upright Echo','Use a vertical = link so the transferred symbol starts a horizontal pair deduction.'),
  ('Bent Echo','Carry a known symbol across two = links around an elbow; explain each transfer separately.'),
  ('Distant Echo','Join two clue neighborhoods with a short = path whose endpoint finishes a quota.'),
  ('Clear Echo','Use several single anchored = links and plentiful direct moves for consolidation.'),
  ('Echo and Contrast','Add one × edge after an = edge; require the learner to change the symbol only at ×.'),
  ('Echo Limit','Anchor an = pair from a crossing column, then use its two matching symbols to complete the remaining line quota.'),
  ('Echo Window','Transfer a symbol with = so it becomes the far endpoint of a separated-twins pattern.'),
  ('Echo Return','Let the last = transfer complete a column which supplies an anchor back to the first row.'),
  ('Echo Review','Combine a bent matching path, an opposite edge, and crossing quotas without redundant fixed-to-fixed links.'),
 ],
 'opposites':[
  ('First Contrast','Anchor one × edge; place its opposite and use that result to finish a crossing count.'),
  ('Vertical Contrast','Move the opening × edge into a column and make its endpoint complete a horizontal pair.'),
  ('Two Contrasts','Use two consecutive × edges; establish that the endpoint matches the initial anchor.'),
  ('Bent Contrast','Bend the opposite chain across a row-column intersection; let its endpoint force an unlinked neighbor.'),
  ('Clear Contrast','Provide several anchored single × links and short direct cascades for a calmer puzzle.'),
  ('Mixed Signal','Insert one = edge between two × edges; follow the actual signs rather than visual alternation.'),
  ('Contrast Quota','Anchor one member of an opposite-linked pair, place its partner, and count the known sun and moon toward the line quota.'),
  ('Contrast Window','Make the opposite endpoint create a gap pattern in a perpendicular line.'),
  ('Contrast Return','Resolve a chain endpoint by a crossing quota, then propagate backward to its unfilled start.'),
  ('Contrast Review','Combine a straight chain, a bend, and a balanced linked pair with a short finish.'),
 ],
 'quota':[
  ('One to Quota','Leave a line one symbol short of its quota and force that symbol through a visible pair.'),
  ('Vertical Ledger','Use a column as the first completed quota; its opposites unlock two separate rows.'),
  ('Split Blanks','Separate a saturated line’s blanks into distant segments to teach counting across the whole line.'),
  ('Link to Quota','Use an anchored link to provide the last required symbol before filling all remaining opposites.'),
  ('Clear Ledger','Supply two near-complete lines with independent entry moves for a shorter consolidation.'),
  ('Paired Contribution','Let a known matching linked pair contribute two symbols to one quota.'),
  ('Balanced Contribution','Resolve an opposite-linked pair from a crossing anchor, then count its known sun and moon toward the line quota.'),
  ('Crossed Ledgers','Complete one row quota to reach a column quota, then finish a second row.'),
  ('Return Ledger','Start and finish in the same line after collecting count deductions from two crossing columns.'),
  ('Quota Review','Mix split blanks, a known pair contribution, and a balanced linked pair; avoid counting as a speed test.'),
 ],
 'cross':[
  ('First Crossing','Put the visible entry in a row and its next forced placement in a column two steps away.'),
  ('Turn the Route','Reverse the route: begin vertically and use the resulting row to unlock a distant column.'),
  ('Two Crossings','Require two row-column transfers before a new ordinary pair becomes visible.'),
  ('Side Crossing','Place the useful crossing off center so visual symmetry cannot stand in for logic.'),
  ('Open Crossing','Use two independent entry moves that meet in one central line for a gentler checkpoint.'),
  ('Signed Crossing','Route a transfer through a single = or × edge before continuing along an unlinked line.'),
  ('Gap Crossing','Make one crossing result establish a separated-twins endpoint in the next line.'),
  ('Quota Crossing','Use a line quota as the bridge between two otherwise separate pair deductions.'),
  ('Returning Route','Bring a deduction back into its starting band after three justified line exchanges.'),
  ('Crossing Review','Combine linked and unlinked transfers in a route that clearly opens the last unsolved cluster.'),
 ],
 'chains':[
  ('Anchored Thread','Start a short mixed-link path at a given and let its endpoint create an ordinary pair.'),
  ('Upright Thread','Orient the path mainly vertically; make a row quota determine its final endpoint.'),
  ('Turning Thread','Use a single elbow in the path; explain each symbol transfer without skipping the corner.'),
  ('Two Threads','Give two separately anchored paths that contribute complementary symbols to one line.'),
  ('Short Thread','Use shorter paths and extra anchors for a mid-chapter recovery.'),
  ('Thread and Window','Make a path endpoint establish a gap deduction outside the linked group.'),
  ('Backward Thread','Determine the unanchored end from a crossing quota and carry its value backward along the path.'),
  ('Interrupted Thread','Separate two short paths with an unlinked cell; require a direct rule to cross that gap.'),
  ('Meeting Threads','Let the two path endpoints fill the last useful quota slots before a final direct cascade.'),
  ('Thread Review','Combine a bent path, a backward transfer, and an unlinked bridge; keep every path locally readable.'),
 ],
 'transition':[
  ('Four Lights','Introduce four of each symbol with a heavily anchored first row and short follow-up counts.'),
  ('Tall Horizon','Demonstrate four-of-each balance in a column, keeping other deductions close to the opening.'),
  ('Longer Window','Use familiar pairs and gaps inside an eight-cell line; avoid implying that symbols must alternate.'),
  ('Split Horizon','Separate the four required symbols across a whole row to teach scanning beyond a local cluster.'),
  ('Room to Breathe','Offer a particularly well-anchored wider board with several valid first deductions.'),
  ('Wide Equal','Add short anchored = links to a wide board; follow them with ordinary four-symbol quota finishes.'),
  ('Wide Contrast','Introduce × edges on the wider board while preserving a simple direct opening.'),
  ('Wide Crossing','Use one short row-column-row route to connect two well-clued bands.'),
  ('Wide Interior','Open the center through two completed border quotas rather than sparse trial placement.'),
  ('Horizon Review','Combine all familiar direct rules on 8×8 with a short, explained final cascade.'),
 ],
 'line':[
  ('Pattern Agreement','After direct moves run out, enumerate legal patterns for one line and place a symbol shared by every pattern.'),
  ('Column Agreement','Apply legal-pattern agreement to a column instead of a row; show the discarded patterns’ rule violations.'),
  ('One Crossing Filter','Use a forced crossing cell to remove patterns from a neighboring line, yielding a new common symbol.'),
  ('Signed Filter','Include an internal = or × edge in the line-pattern filter alongside quota and triple constraints.'),
  ('Clear Agreement','Provide extra anchors so only one short pattern comparison is needed before direct moves resume.'),
  ('Two Shared Cells','Select a line whose legal patterns agree at two separated cells; expose each placement with its explanation.'),
  ('Band Filter','Pass a common-cell deduction between two lines in one band before opening a perpendicular band.'),
  ('Return Filter','Let column filtering force a row value that was unresolved in the first comparison.'),
  ('Sparse Agreement','Use fewer anchors while preserving a small, human-readable set of candidate patterns at the key step.'),
  ('Pattern Review','Combine a signed line filter and a crossing filter, then finish with ordinary quota and gap moves.'),
 ],
 'reservation':[
  ('Matching Budget','Place an unresolved = pair in a line whose remaining quota excludes one of the pair’s two possible symbols.'),
  ('Balanced Budget','Treat an unresolved × pair as exactly one of each symbol; use the remaining quota outside the pair.'),
  ('Vertical Budget','Move the same-pair budget deduction into a column and transfer the result into a row.'),
  ('Two Group Budget','Combine two disjoint opposite pairs with one known symbol to constrain the remaining cells of their line.'),
  ('Clear Budget','Use abundant anchors and one visible linked-group count for a shorter consolidation.'),
  ('Budget and Gap','Use a group count to establish a separated-twins endpoint outside the linked group.'),
  ('Bent Group Budget','Count only the group members lying in the active line; do not count the entire bent path toward one quota.'),
  ('Crossed Budgets','Let a row reservation resolve a column group which returns a new symbol to the row.'),
  ('Budget to Patterns','After a linked-group count, filter the remaining legal patterns to expose a forced cell.'),
  ('Budget Review','Combine a same pair, an opposite pair, and a crossing quota; explain group membership explicitly.'),
 ],
 'parity':[
  ('Endpoint Match','Use an anchored path containing an even number of × edges to establish a matching endpoint.'),
  ('Endpoint Contrast','Use an anchored path containing an odd number of × edges to establish an opposite endpoint.'),
  ('Bending Parity','Bend the path twice; retain the relation by counting × edges rather than turns or visual distance.'),
  ('Equal in the Path','Insert = edges in the path without changing parity; make the endpoint finish a quota.'),
  ('Clear Endpoint','Use a shorter anchored route and visible endpoint pair for a less demanding checkpoint.'),
  ('Two Endpoint Counts','Feed two independently proven endpoints into the same quota-heavy line.'),
  ('Backward Endpoint','Fix a distant endpoint from a quota and propagate the established relation back to its start.'),
  ('Endpoint Window','Use the proven remote symbol as one endpoint of a gap in a different line.'),
  ('Parity and Patterns','Follow an endpoint proof with a small legal-pattern comparison in its crossing line.'),
  ('Endpoint Review','Combine one matching and one opposite endpoint relation, a backward transfer, and a direct finish.'),
 ],
 'consensus':[
  ('Common First Cell','Choose a target line with only a few legal patterns and identify one symbol common to every option.'),
  ('Common Column Cell','Use column-pattern agreement at the first key step, then return to ordinary row deductions.'),
  ('Linked Consensus','Filter candidate patterns with an explicit link before finding the common cell.'),
  ('Quota Consensus','Remove patterns that exceed the remaining count, then use their agreed cell in a crossing line.'),
  ('Clear Consensus','Use extra clues so one compact comparison unlocks a long direct cascade.'),
  ('Two-Line Consensus','Let one common row cell remove column patterns, making a second common cell visible.'),
  ('Separated Consensus','Put two common cells far apart in one line to test whole-line reasoning rather than local pattern copying.'),
  ('Returning Consensus','Revisit the original line after a perpendicular deduction removes another candidate pattern.'),
  ('Sparse Consensus','Spread anchors so the useful comparison remains small despite a sparse overall board.'),
  ('Consensus Review','Alternate two explained pattern comparisons with direct link, pair, and quota placements.'),
 ],
 'mixed':[
  ('First Light','Provide a visible pair or gap at the chapter’s main landmark, then let a crossing quota advance the solve.'),
  ('Other Direction','Begin in a column and require an anchored link before the next row deduction.'),
  ('Two Entrances','Offer two independent valid openings that converge into a shared central count.'),
  ('Bent Connection','Use a mixed-link elbow to carry a direct deduction between two separate clue clusters.'),
  ('Quiet Checkpoint','Increase anchors and shorten the longest dependency chain while reviewing the same chapter skills.'),
  ('Separated Counts','Distribute the useful quota across a full line; complete it only after a pair and a link have been resolved.'),
  ('Interior Window','Open an interior gap from an indirect endpoint, then use its result in a perpendicular line.'),
  ('Backward Connection','Establish a link endpoint from a count and use it to propagate back toward an unsolved edge.'),
  ('Meeting Proofs','Combine two short independent proof routes at the center before releasing a direct cascade.'),
  ('Chapter Harmony','Review every technique from the chapter with several fair entry moves and a clear final balance.'),
 ],
 'finale':[
  ('Solar Opening','Use a clearly visible pair to start the motif, then join the first matching-link group to a row quota.'),
  ('Lunar Opening','Use a vertical gap and opposite-link path as an alternate opening into the motif.'),
  ('Two Halves','Let separate clue islands resolve independently until their endpoint counts meet in the center.'),
  ('Central Agreement','Require one small line-pattern comparison at the center, then return to direct placements.'),
  ('Final Breathing Space','Offer a shorter review with extra anchors before the last five expert puzzles.'),
  ('Solar Proof','Combine a matching-group reservation with a crossing line’s common-pattern cell.'),
  ('Lunar Proof','Use an odd-parity mixed-link endpoint and a column reservation to unlock the opposite half.'),
  ('Shared Orbit','Pass pattern consensus from a row into a column and back, giving a readable explanation at each step.'),
  ('Penultimate Balance','Review remote links, quota reservations, and direct gaps in two routes that converge near completion.'),
  ('Soluna Complete','Close with every established technique, multiple provable opening moves, and a final row-column balance cascade.'),
 ],
}


def build():
    rows=[]
    implemented={}
    for p in sorted((ROOT/'Assets/Resources/SolunaLevels').glob('*.json')):
        level=json.loads(p.read_text());implemented[level['id']]=level
        if level['id']>10:continue
        rows.append(dict(id=level['id'],title=level['title'],chapter='Opening lessons',size=f"{level['size']}×{level['size']}",difficulty='Guided easy' if level['id']<=4 else 'Easy' if level['id']<=7 else 'Easy–medium',focus=level['focus'],idea=level['introduction'],layout='See the exact grid and walkthrough in OpeningLevels.md.',givens=str(sum(bool(v) for v in level['givens'])),links=str(len(level['links'])),proof='Verified unique; direct-rule walkthrough passes.',status='Implemented'))
    for chapter_index,(name,focus,size,tier,landmark,goal) in enumerate(CHAPTERS):
        n=int(size)
        for step,(subtitle,idea) in enumerate(PATTERNS[focus]):
            lid=11+chapter_index*10+step
            recovery=step==4
            difficulty=tier if not recovery else tier+' · lighter checkpoint'
            if n==6:
                givens=(12,17) if lid<101 else (9,14) if lid<291 else (7,12)
                links=(2,5) if lid<101 else (3,7)
            else:
                givens=(26,34) if lid<161 else (20,28) if lid<251 else (16,24) if lid<401 else (14,22)
                links=(3,7) if lid<251 else (5,10)
            if recovery:givens=(givens[0]+3,givens[1]+3)
            proof='Unique + full explained solve; no guessing.'
            if focus in ('line','consensus','reservation','parity') or lid>=251:proof+=' Implement/test the required hint deductions before shipping.'
            rows.append(dict(id=lid,title=name+' — '+subtitle,chapter=name,size=f'{n}×{n}',difficulty=difficulty,focus=focus,idea=idea,layout=landmark.capitalize()+'. '+goal,givens=f'{givens[0]}–{givens[1]} target',links=f'{links[0]}–{links[1]} target',proof=proof,status='Planned'))
    for row in rows:
        if row['id'] not in implemented:continue
        level=implemented[row['id']]
        row.update(title=level['title'],givens=str(sum(bool(v) for v in level['givens'])),links=str(len(level['links'])),
                   proof=('Verified unique; explained linked-group/path/line walkthrough and runtime checks.' if level['id']>=261 else 'Verified unique; direct-rule and legal-line walkthrough and runtime checks.' if level['id']>=251 else 'Verified unique; complete direct-rule walkthrough and runtime checks.'),status='Implemented')
    shipped=len(implemented)
    assert len(rows)==500 and [r['id'] for r in rows]==list(range(1,501))
    assert len({r['title'] for r in rows})==500
    assert sum(r['status']=='Planned' for r in rows)==500-shipped
    # Keep ordering and intended checkpoint pacing explicit and easy to update one level at a time.
    fields=list(rows[0])
    with (ROOT/'Docs/Soluna500LevelIdeas.csv').open('w',newline='') as f:
        writer=csv.DictWriter(f,fieldnames=fields,lineterminator="\n");writer.writeheader();writer.writerows(rows)
    lines=['# Soluna — 500-level design table','',
        ('**All 500 campaign puzzles are implemented.** Every row corresponds to a playable board with a unique solution and a complete explained walkthrough. Difficulty labels remain provisional pending human playtesting.' if shipped==500 else f'**{shipped} implemented puzzles + {500-shipped} future level ideas.** IDs 1–{shipped} are playable; IDs {shipped+1}–500 are design briefs only. Future rows are not puzzle files and have not yet been proved unique or playtested. Implement them individually in ID order.'),'',
        '## Campaign design commitments','',
        '- Preserve the same four rules throughout: equal counts in every row and column; no three identical consecutive symbols; = matches; × differs. There are no diagonal rules, colored regions, or distinct-row requirements.',
        '- All difficulty labels and clue budgets for unimplemented levels are targets. Adjust clue placement and density until the intended proof works; fewer givens alone do not define difficulty.',
        '- Every fifth puzzle in each ten-level chapter is a lighter checkpoint. Compact 6×6 recovery chapters recur between larger-board phases. Later 8×8 puzzles need mobile readability and touch-target review before shipping.',
        '- Teach new deductions with visible anchors before combining them. Avoid ambiguous signs, redundant fixed-to-fixed links, unanchored polarity ambiguity, or decorative symmetry masquerading as a clue.',
        '- Acceptance for every new board: exactly one solution; valid stored answer and immutable clues; a complete explained solve without guessing; no duplicate puzzle under rotation, reflection, or global sun/moon swap; human difficulty review; hint parity with the required techniques; Undo/Clear/save/UI smoke checks.',
        '- The current hint engine supports direct placements, single-line pattern agreement, linked-group quota budgets and anchored path parity. Extend and test further deductions when future chapters require them. Do not silently use the answer or trial-and-error search as a teaching hint.',
        '- Ads, Undo, Clear, and earned hint credits must never determine whether a puzzle is logically solvable. Every shipped puzzle must be finishable without buying or watching anything.','',
        '## Chapter map','',
        '| Levels | Chapter | Grid | Target difficulty | Design purpose |','|---|---|---|---|---|',
        '| 1–10 | Opening lessons | 4×4 → 6×6 | Guided easy → easy–medium | Implemented; balance, pairs, gaps, links, crossing deductions. |']
    for i,(name,focus,size,tier,landmark,goal) in enumerate(CHAPTERS):lines.append(f'| {11+i*10}–{20+i*10} | {name} | {size}×{size} | {tier} | {goal} |')
    lines+=['','## Level table','','Givens and link counts are exact for implemented rows and flexible targets for future rows. “Proof / implementation gate” is an acceptance requirement, not a claim that a planned board already exists. Detailed grids and steps are in [OpeningLevels.md](OpeningLevels.md), [Levels11-60.md](Levels11-60.md), [Levels61-110.md](Levels61-110.md), [Levels111-160.md](Levels111-160.md), [Levels161-210.md](Levels161-210.md), [Levels211-260.md](Levels211-260.md), [Levels261-310.md](Levels261-310.md), [Levels311-360.md](Levels311-360.md), [Levels361-410.md](Levels361-410.md), [Levels411-460.md](Levels411-460.md), and [Levels461-500.md](Levels461-500.md).','',
        '| ID | Level idea | Grid | Target difficulty | Focus | Puzzle brief | Spatial premise | Givens | Links | Proof / implementation gate | Status |',
        '|---:|---|---|---|---|---|---|---|---|---|---|']
    for r in rows:lines.append('| '+' | '.join(str(r[k]).replace('|','/') for k in ['id','title','size','difficulty','focus','idea','layout','givens','links','proof','status'])+' |')
    if shipped==500:
        lines+=['','## Completed campaign','','All 500 boards are implemented. Continue human difficulty review and device testing; keep existing puzzle revisions stable to preserve saved progress. Exact boards, solutions and logical walkthroughs are linked above.','']
    else:lines+=['','## Implementing the next level','',
        'Start at the next Planned row. Design the exact givens and links, author the solution, verify uniqueness and a no-guess walkthrough, then add one JSON file with the next consecutive ID. Expand any required hint technique first. Run regression checks on all shipped boards, inspect the new board on a phone-sized view, and update that row to Implemented with its actual clue counts. Do not create placeholder playable levels for the remaining ideas.','']
    (ROOT/'Docs/Soluna500LevelIdeas.md').write_text('\n'.join(lines))
    print(f'Wrote 500 design rows: {shipped} implemented, {500-shipped} planned.')

if __name__=='__main__':build()
