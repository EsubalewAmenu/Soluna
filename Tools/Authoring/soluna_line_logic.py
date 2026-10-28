"""Independent, explained single-line consensus; no full-board search for hints."""
import itertools
from functools import lru_cache
import generate_opening as direct


@lru_cache(None)
def balanced_patterns(n):
    return tuple(p for p in itertools.product((1, 2), repeat=n)
                 if p.count(1) == n//2 and all(not(p[i] == p[i+1] == p[i+2]) for i in range(n-2)))


def line_patterns(n, board, links, axis, line):
    indices = [line*n+p if axis == 0 else p*n+line for p in range(n)]
    result = []
    for pattern in balanced_patterns(n):
        if any(board[i] and board[i] != v for i, v in zip(indices, pattern)):
            continue
        trial = board[:]
        for i, v in zip(indices, pattern):
            trial[i] = v
        if not direct.violation(n, trial, links):
            result.append(pattern)
    return result


def consensus(n, board, links):
    if direct.violation(n, board, links):
        return None
    deduction = None
    for axis in range(2):
        for line in range(n):
            indices = [line*n+p if axis == 0 else p*n+line for p in range(n)]
            if all(board[i] for i in indices):
                continue
            patterns = line_patterns(n, board, links, axis, line)
            if not patterns:
                return None
            if deduction is not None:
                continue
            for p, i in enumerate(indices):
                if board[i] == 0 and len({v[p] for v in patterns}) == 1:
                    value = patterns[0][p]
                    name = f'{"row" if axis == 0 else "column"} {line+1}'
                    deduction = (i, value, f'All legal patterns for {name} agree here ({len(patterns)} remaining). '
                            'Balance, triples, clues, links and crossing cells filter the patterns.',
                            dict(axis=axis, line=line, patterns=[list(v) for v in patterns]))
                    break
    return deduction


def walk(n, initial, links):
    board = initial[:]
    steps = []
    while 0 in board:
        found = None
        for i, v in enumerate(board):
            if v:
                continue
            opts = direct.candidates(n, board, links, i)
            if len(opts) == 1:
                value = opts[0]
                board[i] = 3-value
                reason = direct.violation(n, board, links)[1]
                board[i] = 0
                found = (i, value, reason, None)
                break
        if found is None:
            found = consensus(n, board, links)
        if found is None:
            return None
        i, value, reason, details = found
        board[i] = value
        steps.append((i, value, reason, details))
    return steps
