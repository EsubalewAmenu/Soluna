"""Independent linked-component budgets and anchored path proofs for levels 261+."""
from collections import deque
import generate_opening as direct
import soluna_line_logic as lines


def components(n, board, links):
    graph = [[] for _ in board]
    for a, b, same in links:
        graph[a].append((b, 0 if same else 1))
        graph[b].append((a, 0 if same else 1))
    groups, membership, parity = [], [-1]*len(board), [0]*len(board)
    for root in range(len(board)):
        if membership[root] >= 0:
            continue
        group, queue = [], deque([root])
        membership[root] = len(groups)
        while queue:
            cell = queue.popleft()
            group.append(cell)
            for other, flip in graph[cell]:
                expected = parity[cell] ^ flip
                if membership[other] >= 0:
                    if parity[other] != expected:
                        return None
                else:
                    membership[other] = len(groups)
                    parity[other] = expected
                    queue.append(other)
        options = [v for v in (1, 2) if all(not board[i] or board[i] == (3-v if parity[i] else v) for i in group)]
        if not options:
            return None
        groups.append((group, options))
    return graph, groups, membership, parity


def path_deduction(n, board, links):
    info = components(n, board, links)
    if info is None:
        return None
    graph = info[0]
    for anchor, symbol in enumerate(board):
        if not symbol:
            continue
        queue, paths = deque([anchor]), {anchor: [anchor]}
        while queue:
            cell = queue.popleft()
            for other, _ in graph[cell]:
                if other in paths:
                    continue
                paths[other] = paths[cell]+[other]
                queue.append(other)
                path = paths[other]
                if board[other] or len(path) < 3:
                    continue
                flips = sum(not next(s for a, b, s in links if {a, b} == {x, y}) for x, y in zip(path, path[1:]))
                value = 3-symbol if flips % 2 else symbol
                return other, value, f'Follow the linked path from R{anchor//n+1}C{anchor%n+1}. Its {flips} opposite signs make the endpoint '+('opposite.' if flips % 2 else 'match.'), dict(kind='path', path=path, oppositeSigns=flips)
    return None


def budget(n, board, links):
    if direct.violation(n, board, links):
        return None
    info = components(n, board, links)
    if info is None:
        return None
    _, groups, membership, parity = info
    for axis in range(2):
        for line in range(n):
            indices = [line*n+p if axis == 0 else p*n+line for p in range(n)]
            roots = list(dict.fromkeys(membership[i] for i in indices))
            reserved = [g for g in roots if len(groups[g][1]) == 2 and sum(membership[i] == g for i in indices) >= 2]
            if not reserved:
                continue
            masks, assignments, assignment = [set() for _ in indices], [], {}
            def visit(k, suns):
                if suns > n//2:
                    return
                if k == len(roots):
                    if suns != n//2:
                        return
                    pattern = [3-assignment[membership[i]] if parity[i] else assignment[membership[i]] for i in indices]
                    assignments.append(pattern)
                    for p, v in enumerate(pattern):
                        masks[p].add(v)
                    return
                g = roots[k]
                for value in groups[g][1]:
                    assignment[g] = value
                    count = sum((3-value if parity[i] else value) == 1 for i in indices if membership[i] == g)
                    visit(k+1, suns+count)
            visit(0, 0)
            for p, i in enumerate(indices):
                if not board[i] and len(masks[p]) == 1:
                    value = next(iter(masks[p]))
                    members = [j for j in indices if membership[j] in reserved]
                    reason = f'Linked groups in {"row" if axis == 0 else "column"} {line+1} must fit {n//2} suns and {n//2} moons. Count only their cells in this line.'
                    return i, value, reason, dict(kind='budget', axis=axis, line=line, members=members, patterns=assignments)
    return None


def walk(n, initial, links, focus=''):
    board, steps = initial[:], []
    while 0 in board:
        found = path_deduction(n, board, links) if focus == 'parity' else None
        if found is None:
            for i, v in enumerate(board):
                if v:
                    continue
                options = direct.candidates(n, board, links, i)
                if len(options) == 1:
                    value = options[0]
                    board[i] = 3-value
                    reason = direct.violation(n, board, links)[1]
                    board[i] = 0
                    found = (i, value, reason, None)
                    break
        if found is None:
            found = budget(n, board, links)
        if found is None:
            found = lines.consensus(n, board, links)
        if found is None:
            return None
        cell, value, reason, detail = found
        board[cell] = value
        steps.append((cell, value, reason, detail))
    return steps
