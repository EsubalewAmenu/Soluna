# Soluna levels 11–60

Fifty original 6×6 puzzles implementing Dawn Lines, Quiet Gaps, Equal Footing, Opposite Shores, and Count the Light. Each row and column requires three suns and three moons. Difficulty remains an easy consolidation arc; levels ending in 5 have more fixed clues as recovery puzzles. Human playtest calibration remains future work.

Every puzzle has one solution and a full direct-rule walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended technique is present in the actual starting board, rather than only in its title. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.

S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.

## 11 — Dawn Lines — Rim Pair

**6×6 · 15 fixed · 3 links · 21 direct deductions**

**Plan brief:** Place one adjacent matching pair beside an editable edge cell; its forced opposite opens the first crossing column.

**Starting grid**

```
. S S . S M
. M . . . M
. M . M . .
M . M . . S
S . . . . .
M M . . M .
```

**Links**

- R3C4 = R3C5
- R3C5 × R4C5
- R5C5 = R5C6

**Available chapter opening**

1. R1C1 = moon: pair in row 1, using R1C2, R1C3.
2. R2C1 = sun: quota in column 1, using R1C1, R4C1, R6C1.

**Complete hint walkthrough**

1. R1C1 = moon. Row 1 cannot contain three identical symbols together.
2. R1C4 = moon. Row 1 cannot contain three identical symbols together.
3. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
4. R2C4 = sun. Column 4 cannot contain three identical symbols together.
5. R3C1 = sun. Column 1 needs 3 suns and 3 moons.
6. R3C3 = sun. Row 3 cannot contain three identical symbols together.
7. R2C3 = moon. Column 3 cannot contain three identical symbols together.
8. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
9. R3C5 = moon. = requires matching symbols.
10. R3C6 = sun. Row 3 cannot contain three identical symbols together.
11. R4C2 = sun. Row 4 cannot contain three identical symbols together.
12. R4C5 = sun. × requires opposite symbols.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
15. R5C3 = moon. Row 5 cannot contain three identical symbols together.
16. R5C4 = sun. Column 4 cannot contain three identical symbols together.
17. R5C5 = moon. Row 5 needs 3 suns and 3 moons.
18. R5C6 = moon. = requires matching symbols.
19. R6C3 = sun. Row 6 cannot contain three identical symbols together.
20. R6C4 = sun. Row 6 needs 3 suns and 3 moons.
21. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M S M
S M M S S M
S M S M M S
M S M M S S
S S M S M M
M M S S M S
```

## 12 — Dawn Lines — Vertical Answer

**6×6 · 15 fixed · 2 links · 21 direct deductions**

**Plan brief:** Transpose the opening into a column; the forced opposite completes a row quota.

**Starting grid**

```
. . . . . .
. M . . S .
. . . S S M
. . M . M S
. S . M S .
. S M S . S
```

**Links**

- R2C6 = R3C6
- R3C3 × R3C4

**Available chapter opening**

1. R4C2 = moon: pair in column 2, using R5C2, R6C2.
2. R4C4 = sun: quota in row 4, using R4C2, R4C3, R4C5.

**Complete hint walkthrough**

1. R1C5 = moon. Column 5 cannot contain three identical symbols together.
2. R2C6 = moon. = requires matching symbols.
3. R1C6 = sun. Column 6 cannot contain three identical symbols together.
4. R3C3 = moon. × requires opposite symbols.
5. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
6. R2C3 = sun. Column 3 cannot contain three identical symbols together.
7. R2C4 = moon. Row 2 cannot contain three identical symbols together.
8. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
9. R4C2 = moon. Column 2 cannot contain three identical symbols together.
10. R3C2 = sun. Column 2 cannot contain three identical symbols together.
11. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
12. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
13. R4C1 = sun. Row 4 cannot contain three identical symbols together.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
16. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
17. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
18. R5C3 = sun. Column 3 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Row 6 needs 3 suns and 3 moons.
21. R6C5 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M S M M S
S M S M S M
M S M S S M
S M M S M S
M S S M S M
M S M S M S
```

## 13 — Dawn Lines — Two Sides

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Leave both outer neighbors of an anchored pair blank so one local fact yields two justified placements.

**Starting grid**

```
. . M M . S
. . . . . .
. . . . M M
M . . S M .
. M S . . S
S M . S . .
```

**Links**

- R2C1 = R2C2
- R5C1 = R5C2
- R6C4 × R6C5

**Available chapter opening**

1. R1C2 = sun: pair in row 1, using R1C3, R1C4.
2. R1C5 = sun: pair in row 1, using R1C3, R1C4.

**Complete hint walkthrough**

1. R1C2 = sun. Row 1 cannot contain three identical symbols together.
2. R1C5 = sun. Row 1 cannot contain three identical symbols together.
3. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
4. R2C5 = sun. Column 5 cannot contain three identical symbols together.
5. R3C4 = sun. Row 3 cannot contain three identical symbols together.
6. R2C4 = moon. Column 4 cannot contain three identical symbols together.
7. R4C2 = sun. Column 2 cannot contain three identical symbols together.
8. R4C3 = moon. Row 4 cannot contain three identical symbols together.
9. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
10. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
11. R5C1 = moon. = requires matching symbols.
12. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
13. R2C2 = sun. = requires matching symbols.
14. R2C3 = moon. Row 2 cannot contain three identical symbols together.
15. R3C1 = sun. Column 1 cannot contain three identical symbols together.
16. R3C2 = moon. Column 2 cannot contain three identical symbols together.
17. R3C3 = sun. Row 3 needs 3 suns and 3 moons.
18. R5C4 = moon. Column 4 cannot contain three identical symbols together.
19. R5C5 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
21. R6C5 = moon. × requires opposite symbols.
22. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
S S M M S M
S M S S M M
M S M S M S
M M S M S S
S M S S M M
```

## 14 — Dawn Lines — Staggered Pairs

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Offset two pairs by one row; resolving the first establishes a new pair at the second intersection.

**Starting grid**

```
. . . M M .
. M S . . .
. S . M . S
. M S . . .
M S . . . .
M . M . . M
```

**Links**

- R4C4 × R4C5
- R4C4 × R5C4
- R5C5 = R6C5

**Available chapter opening**

1. R1C3 = sun: pair in row 1, using R1C4, R1C5.
2. R3C3 = moon: pair in column 3, using R1C3, R2C3.
3. R3C5 = sun: pair in row 3, using R3C3, R3C4.

**Complete hint walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R1C6 = sun. Row 1 cannot contain three identical symbols together.
3. R2C4 = sun. Column 4 cannot contain three identical symbols together.
4. R2C5 = moon. Row 2 cannot contain three identical symbols together.
5. R2C6 = moon. Column 6 cannot contain three identical symbols together.
6. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C3 = moon. Column 3 cannot contain three identical symbols together.
8. R3C5 = sun. Row 3 cannot contain three identical symbols together.
9. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
10. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
11. R1C2 = moon. Row 1 cannot contain three identical symbols together.
12. R4C1 = sun. Column 1 cannot contain three identical symbols together.
13. R5C3 = moon. Column 3 needs 3 suns and 3 moons.
14. R6C2 = sun. Row 6 cannot contain three identical symbols together.
15. R6C4 = sun. Row 6 needs 3 suns and 3 moons.
16. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
17. R5C5 = sun. = requires matching symbols.
18. R4C5 = moon. Column 5 cannot contain three identical symbols together.
19. R4C4 = sun. × requires opposite symbols.
20. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
21. R5C4 = moon. × requires opposite symbols.
22. R5C6 = sun. Row 5 needs 3 suns and 3 moons.

**Solution**

```
S M S M M S
S M S S M M
M S M M S S
S M S S M M
M S M M S S
M S M S S M
```

## 15 — Dawn Lines — Breathing Space

**6×6 · 17 fixed · 1 links · 19 direct deductions · lighter checkpoint**

**Plan brief:** Use extra anchors and two independent pairs for a short consolidation puzzle.

**Starting grid**

```
. . . M S S
S . . . M M
. M S . . S
. S . . . M
. M . S S M
. . S S . .
```

**Links**

- R4C4 × R4C5

**Available chapter opening**

1. R6C5 = moon: pair in row 6, using R6C3, R6C4.
2. R6C6 = sun: pair in column 6, using R4C6, R5C6.

**Complete hint walkthrough**

1. R2C4 = sun. Row 2 cannot contain three identical symbols together.
2. R3C4 = moon. Column 4 needs 3 suns and 3 moons.
3. R4C4 = moon. Column 4 cannot contain three identical symbols together.
4. R4C5 = sun. × requires opposite symbols.
5. R3C5 = moon. Column 5 cannot contain three identical symbols together.
6. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
7. R1C1 = moon. Column 1 cannot contain three identical symbols together.
8. R4C1 = moon. Column 1 cannot contain three identical symbols together.
9. R4C3 = sun. Row 4 needs 3 suns and 3 moons.
10. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
11. R1C2 = sun. Row 1 cannot contain three identical symbols together.
12. R2C3 = moon. Column 3 cannot contain three identical symbols together.
13. R2C2 = sun. Row 2 needs 3 suns and 3 moons.
14. R5C3 = moon. Row 5 cannot contain three identical symbols together.
15. R5C1 = sun. Row 5 cannot contain three identical symbols together.
16. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
17. R6C2 = moon. Row 6 cannot contain three identical symbols together.
18. R6C5 = moon. Row 6 cannot contain three identical symbols together.
19. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
S S M S M M
S M S M M S
M S S M S M
S M M S S M
M M S S M S
```

## 16 — Dawn Lines — Pair and Sign

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Let one pair result cross a single mixed link and start a perpendicular pair.

**Starting grid**

```
S S . S . .
. . S . . S
. S . . S .
. . . S S .
. M M S . .
M M . . . .
```

**Links**

- R1C2 × R2C2
- R3C3 × R4C3
- R3C4 × R3C5

**Available chapter opening**

1. R4C3 = moon: pair in row 4, using R4C4, R4C5.
2. R3C3 = sun: opposite in column 3, using R4C3.
3. R3C4 = moon: pair in row 3, using R3C2, R3C3.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R1C5 = moon. Row 1 needs 3 suns and 3 moons.
3. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
4. R2C2 = moon. × requires opposite symbols.
5. R2C4 = moon. Column 4 needs 3 suns and 3 moons.
6. R2C5 = moon. Column 5 cannot contain three identical symbols together.
7. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
8. R3C1 = moon. Column 1 cannot contain three identical symbols together.
9. R3C4 = moon. × requires opposite symbols.
10. R4C2 = sun. Column 2 cannot contain three identical symbols together.
11. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
12. R4C3 = moon. Row 4 cannot contain three identical symbols together.
13. R3C3 = sun. × requires opposite symbols.
14. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
15. R4C6 = moon. Row 4 cannot contain three identical symbols together.
16. R5C1 = sun. Row 5 cannot contain three identical symbols together.
17. R5C5 = moon. Column 5 cannot contain three identical symbols together.
18. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C3 = sun. Row 6 cannot contain three identical symbols together.
20. R6C4 = moon. Column 4 cannot contain three identical symbols together.
21. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M S M M S
M S S M S M
M S M S S M
S M M S M S
M M S M S S
```

## 17 — Dawn Lines — Interior Pair

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Place the useful pair away from the rim; distinguish its two forbidden extensions from unrelated blank cells.

**Starting grid**

```
S S . . S .
. . . M . .
. . . . M .
. S M . S S
. . . . S M
. M S S . .
```

**Links**

- R2C1 × R2C2
- R3C4 × R3C5
- R5C1 × R6C1

**Available chapter opening**

1. R4C4 = moon: pair in row 4, using R4C5, R4C6.
2. R3C4 = sun: gap in column 4, using R2C4, R4C4.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
3. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
4. R2C5 = moon. Column 5 needs 3 suns and 3 moons.
5. R2C3 = sun. Row 2 cannot contain three identical symbols together.
6. R2C6 = sun. Row 2 cannot contain three identical symbols together.
7. R3C4 = sun. × requires opposite symbols.
8. R3C6 = moon. Column 6 cannot contain three identical symbols together.
9. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
10. R4C4 = moon. Row 4 cannot contain three identical symbols together.
11. R5C4 = sun. Column 4 needs 3 suns and 3 moons.
12. R5C3 = moon. Row 5 cannot contain three identical symbols together.
13. R3C3 = sun. Column 3 cannot contain three identical symbols together.
14. R3C2 = moon. Row 3 cannot contain three identical symbols together.
15. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
16. R2C1 = moon. Column 1 cannot contain three identical symbols together.
17. R2C2 = sun. × requires opposite symbols.
18. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
19. R5C1 = sun. Row 5 cannot contain three identical symbols together.
20. R6C1 = moon. × requires opposite symbols.
21. R6C5 = moon. Row 6 cannot contain three identical symbols together.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
M S S M M S
S M S S M M
M S M M S S
S M M S S M
M M S S M S
```

## 18 — Dawn Lines — Count After Pair

**6×6 · 14 fixed · 1 links · 22 direct deductions**

**Plan brief:** Make the pair result reach the symbol quota in its crossing line, producing the next batch of opposites.

**Starting grid**

```
S S M . S .
. . . . . M
M . . . M S
. . . S S .
. M . S . .
. . S . . S
```

**Links**

- R5C1 × R5C2

**Available chapter opening**

1. R3C4 = moon: pair in column 4, using R4C4, R5C4.
2. R3C3 = sun: quota in row 3, using R3C1, R3C4, R3C5.

**Complete hint walkthrough**

1. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
2. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
3. R3C4 = moon. Column 4 cannot contain three identical symbols together.
4. R2C4 = sun. Column 4 cannot contain three identical symbols together.
5. R3C2 = sun. Row 3 needs 3 suns and 3 moons.
6. R2C2 = moon. Column 2 cannot contain three identical symbols together.
7. R3C3 = sun. Row 3 cannot contain three identical symbols together.
8. R4C3 = moon. Row 4 cannot contain three identical symbols together.
9. R4C6 = moon. Row 4 cannot contain three identical symbols together.
10. R5C1 = sun. × requires opposite symbols.
11. R5C6 = sun. Column 6 needs 3 suns and 3 moons.
12. R5C3 = moon. Row 5 needs 3 suns and 3 moons.
13. R2C3 = sun. Column 3 needs 3 suns and 3 moons.
14. R2C5 = moon. Row 2 cannot contain three identical symbols together.
15. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
16. R4C1 = moon. Column 1 needs 3 suns and 3 moons.
17. R4C2 = sun. Row 4 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
21. R6C4 = moon. Column 4 cannot contain three identical symbols together.
22. R6C5 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
S M S S M M
M S S M M S
M S M S S M
S M M S M S
M M S M S S
```

## 19 — Dawn Lines — Switchback Pair

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Send a pair deduction through a row, into a column, and back into the original band.

**Starting grid**

```
. . M . . .
M S . . . .
M S S . . M
. . . M M .
. . . . S .
M S . M . M
```

**Links**

- R1C1 × R2C1
- R5C3 × R5C4
- R6C5 × R6C6

**Available chapter opening**

1. R3C4 = moon: pair in row 3, using R3C2, R3C3.
2. R5C4 = sun: pair in column 4, using R3C4, R4C4.
3. R5C6 = moon: pair in row 5, using R5C4, R5C5.

**Complete hint walkthrough**

1. R1C1 = sun. × requires opposite symbols.
2. R1C2 = moon. Column 2 cannot contain three identical symbols together.
3. R1C4 = sun. Row 1 cannot contain three identical symbols together.
4. R3C4 = moon. Row 3 cannot contain three identical symbols together.
5. R2C4 = sun. Column 4 cannot contain three identical symbols together.
6. R2C3 = moon. Row 2 cannot contain three identical symbols together.
7. R3C5 = sun. Row 3 cannot contain three identical symbols together.
8. R4C1 = sun. Column 1 cannot contain three identical symbols together.
9. R4C2 = moon. Column 2 cannot contain three identical symbols together.
10. R4C3 = sun. Row 4 cannot contain three identical symbols together.
11. R4C6 = sun. Row 4 cannot contain three identical symbols together.
12. R5C1 = sun. Column 1 needs 3 suns and 3 moons.
13. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
14. R5C3 = moon. Column 3 cannot contain three identical symbols together.
15. R5C4 = sun. × requires opposite symbols.
16. R5C6 = moon. Row 5 cannot contain three identical symbols together.
17. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
18. R1C5 = moon. Row 1 cannot contain three identical symbols together.
19. R2C6 = sun. Column 6 needs 3 suns and 3 moons.
20. R2C5 = moon. Row 2 cannot contain three identical symbols together.
21. R6C3 = sun. Row 6 needs 3 suns and 3 moons.
22. R6C5 = sun. × requires opposite symbols.

**Solution**

```
S M M S M S
M S M S M S
M S S M S M
S M S M M S
S M M S S M
M S S M S M
```

## 20 — Dawn Lines — Pair Review

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Combine horizontal and vertical pairs with one gap and one quota finish; require a readable final cascade.

**Starting grid**

```
. . . M . .
. . M . M .
M S M M . .
. . . M M S
M S . . . .
M . . . M .
```

**Links**

- R1C4 × R1C5
- R2C4 × R2C5
- R3C3 × R4C3
- R3C5 × R4C5

**Available chapter opening**

1. R4C3 = sun: pair in row 4, using R4C4, R4C5.
2. R5C4 = sun: pair in column 4, using R3C4, R4C4.
3. R5C3 = moon: gap in row 5, using R5C2, R5C4.
4. R6C3 = sun: quota in column 3, using R2C3, R3C3, R5C3.

**Complete hint walkthrough**

1. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
2. R1C3 = sun. Column 3 cannot contain three identical symbols together.
3. R1C2 = moon. Row 1 cannot contain three identical symbols together.
4. R1C5 = sun. × requires opposite symbols.
5. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
6. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
7. R2C4 = sun. × requires opposite symbols.
8. R3C5 = sun. × requires opposite symbols.
9. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
10. R2C6 = moon. Column 6 cannot contain three identical symbols together.
11. R2C2 = sun. Row 2 needs 3 suns and 3 moons.
12. R4C1 = sun. Column 1 cannot contain three identical symbols together.
13. R4C2 = moon. Column 2 cannot contain three identical symbols together.
14. R4C3 = sun. × requires opposite symbols.
15. R5C4 = sun. Column 4 cannot contain three identical symbols together.
16. R5C3 = moon. Row 5 cannot contain three identical symbols together.
17. R5C5 = sun. Column 5 cannot contain three identical symbols together.
18. R5C6 = moon. Row 5 cannot contain three identical symbols together.
19. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
20. R6C3 = sun. Row 6 cannot contain three identical symbols together.
21. R6C4 = sun. Row 6 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S M S M
S S M S M M
M S M M S S
S M S M M S
M S M S S M
M M S S M S
```

## 21 — Quiet Gaps — Open Window

**6×6 · 15 fixed · 2 links · 21 direct deductions**

**Plan brief:** Show equal symbols separated by one blank; filling that gap creates the first column deduction.

**Starting grid**

```
. . M . . S
M M S M . .
S . S . M M
M S M . M .
. S . . . .
. . . . . .
```

**Links**

- R1C5 = R1C6
- R5C4 × R5C5

**Available chapter opening**

1. R3C2 = moon: gap in row 3, using R3C1, R3C3.
2. R1C2 = sun: pair in column 2, using R2C2, R3C2.

**Complete hint walkthrough**

1. R1C5 = sun. = requires matching symbols.
2. R1C4 = moon. Row 1 cannot contain three identical symbols together.
3. R1C2 = sun. Row 1 cannot contain three identical symbols together.
4. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
5. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
6. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C2 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = sun. Row 3 cannot contain three identical symbols together.
9. R4C4 = sun. Row 4 cannot contain three identical symbols together.
10. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
11. R5C1 = sun. Column 1 needs 3 suns and 3 moons.
12. R5C3 = moon. Row 5 cannot contain three identical symbols together.
13. R5C4 = moon. Column 4 cannot contain three identical symbols together.
14. R5C5 = sun. × requires opposite symbols.
15. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
16. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
17. R6C2 = moon. Column 2 cannot contain three identical symbols together.
18. R6C3 = sun. Column 3 cannot contain three identical symbols together.
19. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
20. R6C5 = moon. Row 6 cannot contain three identical symbols together.
21. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
M M S M S S
S M S S M M
M S M S M S
S S M M S M
S M S S M M
```

## 22 — Quiet Gaps — Tall Window

**6×6 · 15 fixed · 2 links · 21 direct deductions**

**Plan brief:** Use the vertical form of the separated-twins pattern; finish the crossing row by count.

**Starting grid**

```
S . . . S .
M . M . . S
. . S . . S
M S S . . .
S M . . . M
. M S . . .
```

**Links**

- R2C3 × R2C4
- R5C5 × R5C6

**Available chapter opening**

1. R3C1 = sun: gap in column 1, using R2C1, R4C1.
2. R3C5 = moon: quota in row 3, using R3C1, R3C3, R3C6.

**Complete hint walkthrough**

1. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
2. R1C6 = moon. Column 6 cannot contain three identical symbols together.
3. R2C2 = sun. Row 2 cannot contain three identical symbols together.
4. R2C4 = sun. × requires opposite symbols.
5. R2C5 = moon. Row 2 cannot contain three identical symbols together.
6. R3C1 = sun. Column 1 cannot contain three identical symbols together.
7. R3C2 = moon. Row 3 cannot contain three identical symbols together.
8. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
9. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
10. R3C4 = moon. Row 3 needs 3 suns and 3 moons.
11. R3C5 = moon. Row 3 needs 3 suns and 3 moons.
12. R4C4 = moon. Row 4 cannot contain three identical symbols together.
13. R4C5 = sun. Column 5 cannot contain three identical symbols together.
14. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
15. R5C3 = moon. Column 3 cannot contain three identical symbols together.
16. R5C4 = sun. Row 5 cannot contain three identical symbols together.
17. R5C5 = sun. × requires opposite symbols.
18. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
19. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
20. R6C5 = moon. Row 6 cannot contain three identical symbols together.
21. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
M S M S M S
S M S M M S
M S S M S M
S M M S S M
M M S S M S
```

## 23 — Quiet Gaps — Twin Windows

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Provide two separated gaps with different forced symbols; join their deductions through a crossing line.

**Starting grid**

```
. M . M . .
. . S . . .
. S . S . S
. M . S M .
. M S . . .
M S . . M .
```

**Links**

- R2C1 × R2C2
- R3C5 = R4C5
- R6C3 × R6C4
- R6C5 × R6C6

**Available chapter opening**

1. R3C5 = moon: gap in row 3, using R3C4, R3C6.
2. R5C5 = sun: gap in column 5, using R4C5, R6C5.

**Complete hint walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R2C2 = sun. Column 2 needs 3 suns and 3 moons.
3. R2C1 = moon. × requires opposite symbols.
4. R2C4 = moon. Row 2 cannot contain three identical symbols together.
5. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
6. R1C1 = sun. Column 1 cannot contain three identical symbols together.
7. R3C3 = moon. Row 3 cannot contain three identical symbols together.
8. R3C5 = moon. = requires matching symbols.
9. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
10. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
11. R2C5 = sun. Column 5 cannot contain three identical symbols together.
12. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
13. R4C1 = sun. Column 1 cannot contain three identical symbols together.
14. R4C3 = moon. Column 3 needs 3 suns and 3 moons.
15. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
16. R5C1 = sun. Column 1 needs 3 suns and 3 moons.
17. R5C4 = moon. Column 4 cannot contain three identical symbols together.
18. R5C5 = sun. Column 5 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
21. R6C4 = sun. × requires opposite symbols.
22. R6C6 = sun. × requires opposite symbols.

**Solution**

```
S M S M S M
M S S M S M
M S M S M S
S M M S M S
S M S M S M
M S M S M S
```

## 24 — Quiet Gaps — Window and Pair

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Make a gap completion create an adjacent pair in a perpendicular line.

**Starting grid**

```
. . S . S .
. M . M S M
. M M . . .
M . . . . .
S . . S M M
M . . . . .
```

**Links**

- R1C5 × R1C6
- R6C2 × R6C3

**Available chapter opening**

1. R1C4 = moon: gap in row 1, using R1C3, R1C5.
2. R3C4 = sun: pair in column 4, using R1C4, R2C4.

**Complete hint walkthrough**

1. R1C2 = sun. Column 2 cannot contain three identical symbols together.
2. R1C1 = moon. Row 1 cannot contain three identical symbols together.
3. R1C4 = moon. Row 1 cannot contain three identical symbols together.
4. R1C6 = moon. × requires opposite symbols.
5. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
6. R2C3 = sun. Row 2 cannot contain three identical symbols together.
7. R3C1 = sun. Row 3 cannot contain three identical symbols together.
8. R3C4 = sun. Row 3 cannot contain three identical symbols together.
9. R3C5 = moon. Column 5 cannot contain three identical symbols together.
10. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
11. R4C2 = sun. Column 2 cannot contain three identical symbols together.
12. R4C4 = moon. Column 4 cannot contain three identical symbols together.
13. R4C5 = sun. Column 5 cannot contain three identical symbols together.
14. R4C6 = sun. Column 6 needs 3 suns and 3 moons.
15. R4C3 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C3 = sun. Column 3 cannot contain three identical symbols together.
17. R5C2 = moon. Row 5 cannot contain three identical symbols together.
18. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
19. R6C3 = moon. × requires opposite symbols.
20. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
21. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M S M
S M S M S M
S M M S M S
M S M M S S
S M S S M M
M S M S M S
```

## 25 — Quiet Gaps — Clear Window

**6×6 · 17 fixed · 3 links · 19 direct deductions · lighter checkpoint**

**Plan brief:** Add enough anchors for several immediately visible gaps and a short recovery solve.

**Starting grid**

```
. S . S . S
. . . S . .
. S M . . M
. S M . . M
M . S S . S
. M S . S .
```

**Links**

- R1C5 × R1C6
- R4C4 × R4C5
- R4C5 × R4C6

**Available chapter opening**

1. R1C5 = moon: gap in row 1, using R1C4, R1C6.
2. R2C2 = moon: gap in column 2, using R1C2, R3C2.

**Complete hint walkthrough**

1. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
2. R1C3 = moon. Row 1 cannot contain three identical symbols together.
3. R1C5 = moon. × requires opposite symbols.
4. R2C2 = moon. Column 2 cannot contain three identical symbols together.
5. R2C3 = sun. Column 3 cannot contain three identical symbols together.
6. R2C5 = moon. Row 2 cannot contain three identical symbols together.
7. R2C6 = sun. Column 6 cannot contain three identical symbols together.
8. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
9. R3C1 = sun. Column 1 cannot contain three identical symbols together.
10. R3C4 = moon. Column 4 cannot contain three identical symbols together.
11. R3C5 = sun. Row 3 cannot contain three identical symbols together.
12. R4C1 = sun. Column 1 needs 3 suns and 3 moons.
13. R4C4 = moon. Column 4 needs 3 suns and 3 moons.
14. R4C5 = sun. × requires opposite symbols.
15. R5C2 = moon. Row 5 cannot contain three identical symbols together.
16. R5C5 = moon. Row 5 cannot contain three identical symbols together.
17. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
18. R6C4 = moon. Row 6 cannot contain three identical symbols together.
19. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S M S
M M S S M S
S S M M S M
S S M M S M
M M S S M S
S M S M S M
```

## 26 — Quiet Gaps — Signed Window

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Use one link result as the missing endpoint of a separated-twins pattern.

**Starting grid**

```
S . . S . M
. . . . . .
. . S . S S
S . . . M S
. . . S S .
M . . . M S
```

**Links**

- R2C6 × R3C6
- R3C3 = R4C3
- R4C3 × R5C3
- R4C4 = R4C5

**Available chapter opening**

1. R4C3 = sun: equal in column 3, using R3C3.
2. R4C2 = moon: gap in row 4, using R4C1, R4C3.

**Complete hint walkthrough**

1. R2C6 = moon. × requires opposite symbols.
2. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
3. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
4. R3C4 = moon. Row 3 cannot contain three identical symbols together.
5. R4C3 = sun. = requires matching symbols.
6. R2C3 = moon. Column 3 cannot contain three identical symbols together.
7. R4C2 = moon. Row 4 cannot contain three identical symbols together.
8. R2C2 = sun. Column 2 cannot contain three identical symbols together.
9. R4C4 = moon. = requires matching symbols.
10. R2C4 = sun. Column 4 cannot contain three identical symbols together.
11. R5C2 = sun. Column 2 cannot contain three identical symbols together.
12. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
13. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
14. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
15. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
16. R1C2 = moon. Row 1 needs 3 suns and 3 moons.
17. R1C3 = moon. Row 1 cannot contain three identical symbols together.
18. R5C3 = moon. × requires opposite symbols.
19. R5C6 = moon. Row 5 cannot contain three identical symbols together.
20. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
21. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M M S S M
S S M S M M
M M S M S S
S M S M M S
M S M S S M
M S S M M S
```

## 27 — Quiet Gaps — Inside the Band

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Put the useful gap in the interior and leave harmless blanks at both line ends.

**Starting grid**

```
. . . . . .
. . S . . .
M . S . . .
. S . M . M
M . M S S M
M . . S M .
```

**Links**

- R1C4 = R2C4
- R3C2 × R3C3

**Available chapter opening**

1. R4C5 = sun: gap in row 4, using R4C4, R4C6.
2. R3C5 = moon: pair in column 5, using R4C5, R5C5.

**Complete hint walkthrough**

1. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
2. R1C3 = moon. Column 3 cannot contain three identical symbols together.
3. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
4. R2C2 = moon. Row 2 cannot contain three identical symbols together.
5. R3C2 = moon. × requires opposite symbols.
6. R1C2 = sun. Column 2 cannot contain three identical symbols together.
7. R3C6 = sun. Column 6 cannot contain three identical symbols together.
8. R4C1 = sun. Column 1 cannot contain three identical symbols together.
9. R4C3 = moon. Row 4 cannot contain three identical symbols together.
10. R4C5 = sun. Row 4 cannot contain three identical symbols together.
11. R3C5 = moon. Column 5 cannot contain three identical symbols together.
12. R3C4 = sun. Row 3 needs 3 suns and 3 moons.
13. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
14. R1C5 = sun. Row 1 cannot contain three identical symbols together.
15. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
16. R2C4 = moon. = requires matching symbols.
17. R2C5 = moon. Column 5 needs 3 suns and 3 moons.
18. R2C6 = sun. Row 2 cannot contain three identical symbols together.
19. R5C2 = sun. Row 5 cannot contain three identical symbols together.
20. R6C2 = moon. Column 2 cannot contain three identical symbols together.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
S M S M M S
M M S S M S
S S M M S M
M S M S S M
M M S S M S
```

## 28 — Quiet Gaps — Window Quota

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Fill a gap to reach the line quota; finish the remaining opposite symbols without assuming a pattern.

**Starting grid**

```
. S . S M .
S M M . . .
. . . . S S
. . . M . S
. S M . . .
. . S . S .
```

**Links**

- R1C1 = R2C1
- R1C6 = R2C6
- R6C4 × R6C5

**Available chapter opening**

1. R1C3 = moon: gap in row 1, using R1C2, R1C4.
2. R4C3 = sun: quota in column 3, using R1C3, R2C3, R5C3.

**Complete hint walkthrough**

1. R1C1 = sun. = requires matching symbols.
2. R1C3 = moon. Row 1 cannot contain three identical symbols together.
3. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
4. R2C4 = sun. Row 2 cannot contain three identical symbols together.
5. R2C6 = moon. = requires matching symbols.
6. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C3 = sun. Column 3 cannot contain three identical symbols together.
9. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
10. R3C4 = moon. Row 3 cannot contain three identical symbols together.
11. R4C2 = sun. Column 2 cannot contain three identical symbols together.
12. R4C3 = sun. Column 3 needs 3 suns and 3 moons.
13. R4C1 = moon. Row 4 cannot contain three identical symbols together.
14. R4C5 = moon. Row 4 needs 3 suns and 3 moons.
15. R5C1 = sun. Column 1 cannot contain three identical symbols together.
16. R5C4 = sun. Column 4 cannot contain three identical symbols together.
17. R5C5 = moon. Row 5 needs 3 suns and 3 moons.
18. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = moon. Column 2 cannot contain three identical symbols together.
21. R6C4 = moon. × requires opposite symbols.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M M S S M
M M S M S S
M S S M M S
S S M S M M
M M S M S S
```

## 29 — Quiet Gaps — Crossed Windows

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Let one row gap establish the endpoint of a vertical gap two columns away.

**Starting grid**

```
. S . M . M
. S . S . S
S . . . M M
. . M . S .
. . . . . .
. M S M . .
```

**Links**

- R2C5 = R3C5
- R3C6 = R4C6
- R4C3 = R4C4
- R5C2 = R6C2

**Available chapter opening**

1. R2C3 = moon: gap in row 2, using R2C2, R2C4.
2. R3C3 = sun: gap in column 3, using R2C3, R4C3.

**Complete hint walkthrough**

1. R1C5 = sun. Row 1 cannot contain three identical symbols together.
2. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
3. R2C3 = moon. Row 2 cannot contain three identical symbols together.
4. R2C5 = moon. = requires matching symbols.
5. R3C2 = moon. Column 2 cannot contain three identical symbols together.
6. R3C3 = sun. Row 3 needs 3 suns and 3 moons.
7. R3C4 = sun. Row 3 cannot contain three identical symbols together.
8. R4C4 = moon. = requires matching symbols.
9. R4C2 = sun. Row 4 cannot contain three identical symbols together.
10. R4C6 = moon. = requires matching symbols.
11. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
12. R5C1 = moon. Column 1 cannot contain three identical symbols together.
13. R5C2 = moon. = requires matching symbols.
14. R5C3 = sun. Row 5 cannot contain three identical symbols together.
15. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
16. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
17. R5C4 = sun. Column 4 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
M S M S M S
S M S S M M
S S M M S M
M M S S M S
M M S M S S
```

## 30 — Quiet Gaps — Window Review

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Combine row and column gaps, a linked endpoint, and a pair extension for the chapter finish.

**Starting grid**

```
S . . . . .
. . . S S .
. M S M S S
. S . . . .
. M . . . .
M S S . . S
```

**Links**

- R4C2 = R4C3
- R5C4 = R5C5

**Available chapter opening**

1. R4C3 = sun: equal in row 4, using R4C2.
2. R5C3 = moon: gap in column 3, using R4C3, R6C3.
3. R5C4 = sun: pair in row 5, using R5C2, R5C3.

**Complete hint walkthrough**

1. R1C5 = moon. Column 5 cannot contain three identical symbols together.
2. R2C3 = moon. Row 2 cannot contain three identical symbols together.
3. R2C6 = moon. Row 2 cannot contain three identical symbols together.
4. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
5. R4C3 = sun. = requires matching symbols.
6. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
7. R1C4 = sun. Row 1 cannot contain three identical symbols together.
8. R4C1 = moon. Row 4 cannot contain three identical symbols together.
9. R2C1 = sun. Column 1 cannot contain three identical symbols together.
10. R2C2 = moon. Row 2 needs 3 suns and 3 moons.
11. R1C2 = sun. Column 2 cannot contain three identical symbols together.
12. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R4C5 = moon. Column 5 cannot contain three identical symbols together.
15. R4C6 = sun. Row 4 cannot contain three identical symbols together.
16. R5C1 = sun. Column 1 cannot contain three identical symbols together.
17. R5C3 = moon. Column 3 cannot contain three identical symbols together.
18. R5C4 = sun. Row 5 cannot contain three identical symbols together.
19. R5C5 = sun. = requires matching symbols.
20. R5C6 = moon. Row 5 cannot contain three identical symbols together.
21. R6C4 = moon. Row 6 cannot contain three identical symbols together.
22. R6C5 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M M S S M
M M S M S S
M S S M M S
S M M S S M
M S S M M S
```

## 31 — Equal Footing — First Echo

**6×6 · 15 fixed · 3 links · 21 direct deductions**

**Plan brief:** Anchor one = edge with a given; copy its symbol, then use the crossing line balance.

**Starting grid**

```
. . . S . .
. . . . S .
S . S . . S
M S . M S .
S . . S M M
S . S . . .
```

**Links**

- R1C4 = R1C5
- R5C3 = R5C4
- R5C5 = R6C5

**Available chapter opening**

1. R5C3 = sun: equal in row 5, using R5C4.
2. R1C3 = moon: quota in column 3, using R3C3, R5C3, R6C3.

**Complete hint walkthrough**

1. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
2. R1C5 = sun. = requires matching symbols.
3. R1C3 = moon. Row 1 cannot contain three identical symbols together.
4. R1C2 = sun. Row 1 cannot contain three identical symbols together.
5. R1C6 = moon. Row 1 cannot contain three identical symbols together.
6. R2C1 = moon. Column 1 needs 3 suns and 3 moons.
7. R3C2 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = moon. Row 3 needs 3 suns and 3 moons.
9. R2C4 = sun. Column 4 cannot contain three identical symbols together.
10. R2C3 = moon. Row 2 cannot contain three identical symbols together.
11. R2C2 = sun. Row 2 cannot contain three identical symbols together.
12. R2C6 = moon. Row 2 cannot contain three identical symbols together.
13. R3C5 = moon. Row 3 needs 3 suns and 3 moons.
14. R4C6 = sun. Column 6 needs 3 suns and 3 moons.
15. R4C3 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
17. R5C3 = sun. = requires matching symbols.
18. R6C2 = moon. Row 6 cannot contain three identical symbols together.
19. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
20. R6C5 = moon. = requires matching symbols.
21. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S S M
M S M S S M
S M S M M S
M S M M S S
S M S S M M
S M S M M S
```

## 32 — Equal Footing — Upright Echo

**6×6 · 15 fixed · 3 links · 21 direct deductions**

**Plan brief:** Use a vertical = link so the transferred symbol starts a horizontal pair deduction.

**Starting grid**

```
. M . . . S
. S . . M .
S M S . . .
M M . . M .
S S M . . .
M . S . . .
```

**Links**

- R1C4 = R2C4
- R5C2 = R6C2
- R5C5 = R6C5

**Available chapter opening**

1. R6C2 = sun: equal in column 2, using R5C2.
2. R6C4 = moon: pair in row 6, using R6C2, R6C3.

**Complete hint walkthrough**

1. R3C5 = sun. Column 5 cannot contain three identical symbols together.
2. R3C4 = moon. Row 3 cannot contain three identical symbols together.
3. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
4. R4C3 = sun. Row 4 cannot contain three identical symbols together.
5. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
6. R1C1 = sun. Row 1 cannot contain three identical symbols together.
7. R1C4 = sun. Row 1 cannot contain three identical symbols together.
8. R1C5 = moon. Row 1 cannot contain three identical symbols together.
9. R2C1 = moon. Column 1 cannot contain three identical symbols together.
10. R2C3 = moon. Column 3 cannot contain three identical symbols together.
11. R2C4 = sun. = requires matching symbols.
12. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
13. R4C4 = sun. Row 4 needs 3 suns and 3 moons.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C4 = moon. Column 4 needs 3 suns and 3 moons.
16. R5C5 = sun. Row 5 cannot contain three identical symbols together.
17. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
18. R6C2 = sun. = requires matching symbols.
19. R6C4 = moon. Row 6 cannot contain three identical symbols together.
20. R6C5 = sun. = requires matching symbols.
21. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S M S
M S M S M S
S M S M S M
M M S S M S
S S M M S M
M S S M S M
```

## 33 — Equal Footing — Bent Echo

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Carry a known symbol across two = links around an elbow; explain each transfer separately.

**Starting grid**

```
. . M . S .
S . . . . .
M . S . M .
S . M S M .
M . . . . .
. M . . M S
```

**Links**

- R2C1 = R2C2
- R2C2 = R3C2

**Available chapter opening**

1. R2C2 = sun: equal in row 2, using R2C1.
2. R3C2 = sun: equal in column 2, using R2C2.

**Complete hint walkthrough**

1. R2C2 = sun. = requires matching symbols.
2. R2C3 = moon. Row 2 cannot contain three identical symbols together.
3. R2C5 = sun. Column 5 cannot contain three identical symbols together.
4. R2C4 = moon. Row 2 needs 3 suns and 3 moons.
5. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
6. R3C2 = sun. = requires matching symbols.
7. R1C2 = moon. Column 2 cannot contain three identical symbols together.
8. R1C1 = sun. Row 1 cannot contain three identical symbols together.
9. R1C4 = sun. Row 1 cannot contain three identical symbols together.
10. R1C6 = moon. Row 1 cannot contain three identical symbols together.
11. R3C4 = moon. Row 3 cannot contain three identical symbols together.
12. R3C6 = sun. Row 3 cannot contain three identical symbols together.
13. R4C2 = moon. Column 2 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C2 = sun. Column 2 cannot contain three identical symbols together.
16. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
17. R5C4 = moon. Row 5 cannot contain three identical symbols together.
18. R5C5 = sun. Column 5 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C4 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S S M
S S M M S M
M S S M M S
S M M S M S
M S S M S M
M M S S M S
```

## 34 — Equal Footing — Distant Echo

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Join two clue neighborhoods with a short = path whose endpoint finishes a quota.

**Starting grid**

```
. M M . . .
S . . . M .
. S . M . .
. . . S S .
M M . M S .
. . . . M S
```

**Links**

- R1C6 = R2C6
- R2C5 = R2C6
- R6C4 = R6C5

**Available chapter opening**

1. R2C6 = moon: equal in row 2, using R2C5.
2. R1C6 = moon: equal in column 6, using R2C6.
3. R1C1 = sun: quota in row 1, using R1C2, R1C3, R1C6.

**Complete hint walkthrough**

1. R1C1 = sun. Row 1 cannot contain three identical symbols together.
2. R1C4 = sun. Row 1 cannot contain three identical symbols together.
3. R2C6 = moon. = requires matching symbols.
4. R1C6 = moon. = requires matching symbols.
5. R1C5 = sun. Row 1 needs 3 suns and 3 moons.
6. R2C4 = sun. Row 2 cannot contain three identical symbols together.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C5 = moon. Column 5 cannot contain three identical symbols together.
9. R3C3 = sun. Row 3 cannot contain three identical symbols together.
10. R3C6 = sun. Row 3 cannot contain three identical symbols together.
11. R4C1 = sun. Column 1 cannot contain three identical symbols together.
12. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
13. R2C2 = sun. Column 2 needs 3 suns and 3 moons.
14. R2C3 = moon. Row 2 cannot contain three identical symbols together.
15. R4C3 = moon. Row 4 cannot contain three identical symbols together.
16. R4C6 = moon. Row 4 cannot contain three identical symbols together.
17. R5C3 = sun. Row 5 cannot contain three identical symbols together.
18. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = sun. Column 2 cannot contain three identical symbols together.
21. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
22. R6C4 = moon. = requires matching symbols.

**Solution**

```
S M M S S M
S S M S M M
M S S M M S
S M M S S M
M M S M S S
M S S M M S
```

## 35 — Equal Footing — Clear Echo

**6×6 · 17 fixed · 2 links · 19 direct deductions · lighter checkpoint**

**Plan brief:** Use several single anchored = links and plentiful direct moves for consolidation.

**Starting grid**

```
M M . . . .
M . . S M .
. . M . M M
S . S M . .
. . S S M .
S . . . S M
```

**Links**

- R2C3 = R3C3
- R6C1 = R6C2

**Available chapter opening**

1. R6C2 = sun: equal in row 6, using R6C1.
2. R2C3 = moon: equal in column 3, using R3C3.

**Complete hint walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R1C5 = sun. Column 5 cannot contain three identical symbols together.
3. R1C4 = moon. Row 1 cannot contain three identical symbols together.
4. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
5. R2C3 = moon. = requires matching symbols.
6. R2C2 = sun. Row 2 cannot contain three identical symbols together.
7. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
8. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
9. R3C2 = sun. Row 3 needs 3 suns and 3 moons.
10. R3C4 = sun. Row 3 cannot contain three identical symbols together.
11. R4C2 = moon. Row 4 cannot contain three identical symbols together.
12. R4C5 = sun. Column 5 cannot contain three identical symbols together.
13. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
14. R5C1 = moon. Column 1 cannot contain three identical symbols together.
15. R5C2 = moon. Row 5 cannot contain three identical symbols together.
16. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
17. R6C2 = sun. = requires matching symbols.
18. R6C3 = moon. Row 6 cannot contain three identical symbols together.
19. R6C4 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
M S M S M S
S S M S M M
S M S M S M
M M S S M S
S S M M S M
```

## 36 — Equal Footing — Echo and Contrast

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Add one × edge after an = edge; require the learner to change the symbol only at ×.

**Starting grid**

```
. S . . M .
M S M M . .
S . . . M .
. . . . . .
S M S . S M
. . . . S .
```

**Links**

- R5C4 × R6C4
- R6C4 = R6C5

**Available chapter opening**

1. R6C4 = sun: equal in row 6, using R6C5.
2. R5C4 = moon: opposite in column 4, using R6C4.

**Complete hint walkthrough**

1. R2C5 = sun. Row 2 cannot contain three identical symbols together.
2. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
3. R3C2 = moon. Column 2 cannot contain three identical symbols together.
4. R4C1 = moon. Column 1 cannot contain three identical symbols together.
5. R4C2 = sun. Column 2 cannot contain three identical symbols together.
6. R4C5 = moon. Column 5 cannot contain three identical symbols together.
7. R5C4 = moon. Row 5 cannot contain three identical symbols together.
8. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
9. R6C4 = sun. = requires matching symbols.
10. R6C3 = moon. Row 6 cannot contain three identical symbols together.
11. R6C1 = sun. Row 6 cannot contain three identical symbols together.
12. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
13. R6C6 = moon. Row 6 cannot contain three identical symbols together.
14. R4C6 = sun. Column 6 cannot contain three identical symbols together.
15. R3C6 = moon. Column 6 cannot contain three identical symbols together.
16. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
17. R3C3 = sun. Row 3 needs 3 suns and 3 moons.
18. R3C4 = sun. Row 3 cannot contain three identical symbols together.
19. R4C3 = moon. Column 3 cannot contain three identical symbols together.
20. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
21. R1C4 = moon. Row 1 cannot contain three identical symbols together.
22. R4C4 = sun. Row 4 cannot contain three identical symbols together.

**Solution**

```
M S S M M S
M S M M S S
S M S S M M
M S M S M S
S M S M S M
S M M S S M
```

## 37 — Equal Footing — Echo Limit

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Anchor an = pair from a crossing column, then use its two matching symbols to complete the remaining line quota.

**Starting grid**

```
. . S . . S
. . . M . S
S . M . S M
. . M S . S
S . . . . .
. S . S . .
```

**Links**

- R2C5 × R2C6
- R3C1 = R3C2
- R3C2 = R4C2

**Available chapter opening**

1. R3C2 = sun: equal in row 3, using R3C1.
2. R4C2 = sun: equal in column 2, using R3C2.
3. R4C5 = moon: quota in row 4, using R4C2, R4C4, R4C6.

**Complete hint walkthrough**

1. R2C3 = sun. Column 3 cannot contain three identical symbols together.
2. R2C5 = moon. × requires opposite symbols.
3. R3C2 = sun. = requires matching symbols.
4. R3C4 = moon. Row 3 needs 3 suns and 3 moons.
5. R1C4 = sun. Column 4 cannot contain three identical symbols together.
6. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
7. R1C2 = moon. Row 1 cannot contain three identical symbols together.
8. R1C5 = moon. Row 1 cannot contain three identical symbols together.
9. R4C1 = moon. Column 1 cannot contain three identical symbols together.
10. R4C2 = sun. = requires matching symbols.
11. R2C2 = moon. Column 2 cannot contain three identical symbols together.
12. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
13. R4C5 = moon. Row 4 cannot contain three identical symbols together.
14. R5C2 = moon. Column 2 cannot contain three identical symbols together.
15. R5C3 = sun. Column 3 cannot contain three identical symbols together.
16. R5C4 = moon. Column 4 cannot contain three identical symbols together.
17. R5C5 = sun. Column 5 needs 3 suns and 3 moons.
18. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C3 = moon. Row 6 cannot contain three identical symbols together.
21. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
22. R6C6 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S S M S
S M S M M S
S S M M S M
M S M S M S
S M S M S M
M S M S S M
```

## 38 — Equal Footing — Echo Window

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Transfer a symbol with = so it becomes the far endpoint of a separated-twins pattern.

**Starting grid**

```
. . M . . .
. . S M . .
. . S . M M
S . . . M S
. . S . S .
. M M S . .
```

**Links**

- R2C5 × R3C5
- R2C6 = R3C6
- R3C3 × R4C3

**Available chapter opening**

1. R2C6 = moon: equal in column 6, using R3C6.
2. R2C5 = sun: gap in row 2, using R2C4, R2C6.

**Complete hint walkthrough**

1. R2C5 = sun. × requires opposite symbols.
2. R2C6 = moon. = requires matching symbols.
3. R1C6 = sun. Column 6 cannot contain three identical symbols together.
4. R3C4 = sun. Row 3 cannot contain three identical symbols together.
5. R3C2 = moon. Row 3 cannot contain three identical symbols together.
6. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
7. R2C1 = moon. Column 1 cannot contain three identical symbols together.
8. R2C2 = sun. Row 2 needs 3 suns and 3 moons.
9. R4C3 = moon. × requires opposite symbols.
10. R4C4 = sun. Row 4 cannot contain three identical symbols together.
11. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
12. R1C2 = sun. Row 1 cannot contain three identical symbols together.
13. R1C5 = sun. Row 1 cannot contain three identical symbols together.
14. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
15. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C1 = moon. Column 1 cannot contain three identical symbols together.
17. R5C2 = sun. Column 2 cannot contain three identical symbols together.
18. R5C4 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Row 6 cannot contain three identical symbols together.
21. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
M S S M S M
S M S S M M
S M M S M S
M S S M S M
S M M S M S
```

## 39 — Equal Footing — Echo Return

**6×6 · 14 fixed · 2 links · 22 direct deductions**

**Plan brief:** Let the last = transfer complete a column which supplies an anchor back to the first row.

**Starting grid**

```
. . . . S M
S . . S M .
. M . . S .
. S M . M .
. S . . . S
. . S M . .
```

**Links**

- R2C6 × R3C6
- R5C5 = R5C6

**Available chapter opening**

1. R5C5 = sun: equal in row 5, using R5C6.
2. R6C5 = moon: quota in column 5, using R1C5, R3C5, R5C5.
3. R6C6 = sun: pair in row 6, using R6C4, R6C5.

**Complete hint walkthrough**

1. R4C4 = sun. Row 4 cannot contain three identical symbols together.
2. R3C4 = moon. Column 4 cannot contain three identical symbols together.
3. R3C3 = sun. Row 3 cannot contain three identical symbols together.
4. R5C5 = sun. = requires matching symbols.
5. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
6. R5C3 = moon. Row 5 needs 3 suns and 3 moons.
7. R5C4 = moon. Row 5 cannot contain three identical symbols together.
8. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
9. R1C3 = moon. Row 1 cannot contain three identical symbols together.
10. R2C3 = sun. Column 3 needs 3 suns and 3 moons.
11. R2C2 = moon. Row 2 cannot contain three identical symbols together.
12. R1C2 = sun. Column 2 cannot contain three identical symbols together.
13. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
14. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
15. R3C6 = sun. × requires opposite symbols.
16. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
17. R4C1 = sun. Column 1 cannot contain three identical symbols together.
18. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
19. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
20. R6C2 = moon. Row 6 cannot contain three identical symbols together.
21. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
22. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S S M
S M S S M M
M M S M S S
S S M S M M
M S M M S S
S M S M M S
```

## 40 — Equal Footing — Echo Review

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Combine a bent matching path, an opposite edge, and crossing quotas without redundant fixed-to-fixed links.

**Starting grid**

```
M S . . . M
. S . S . .
. M . . . S
. . . . . S
S . S . M .
S . . M M .
```

**Links**

- R3C1 = R3C2
- R3C1 = R4C1
- R4C1 × R4C2

**Available chapter opening**

1. R3C1 = moon: equal in row 3, using R3C2.
2. R4C1 = moon: equal in column 1, using R3C1.
3. R4C2 = sun: opposite in row 4, using R4C1.
4. R6C2 = moon: quota in column 2, using R1C2, R2C2, R4C2.

**Complete hint walkthrough**

1. R2C3 = moon. Row 2 cannot contain three identical symbols together.
2. R2C6 = moon. Column 6 cannot contain three identical symbols together.
3. R3C1 = moon. = requires matching symbols.
4. R2C1 = sun. Column 1 cannot contain three identical symbols together.
5. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
6. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
7. R3C3 = sun. Row 3 cannot contain three identical symbols together.
8. R3C5 = sun. Column 5 needs 3 suns and 3 moons.
9. R3C4 = moon. Row 3 cannot contain three identical symbols together.
10. R4C1 = moon. = requires matching symbols.
11. R4C2 = sun. × requires opposite symbols.
12. R4C3 = moon. Column 3 cannot contain three identical symbols together.
13. R4C5 = sun. Column 5 cannot contain three identical symbols together.
14. R4C4 = moon. Row 4 cannot contain three identical symbols together.
15. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
16. R1C3 = moon. Row 1 cannot contain three identical symbols together.
17. R5C2 = moon. Row 5 cannot contain three identical symbols together.
18. R5C4 = sun. Column 4 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S S M
S S M S M M
M M S M S S
M S M M S S
S M S S M M
S M S M M S
```

## 41 — Opposite Shores — First Contrast

**6×6 · 15 fixed · 3 links · 21 direct deductions**

**Plan brief:** Anchor one × edge; place its opposite and use that result to finish a crossing count.

**Starting grid**

```
. S M . M .
. . . S . M
. . S . . S
. . . . . .
S M M S . S
S M . . S .
```

**Links**

- R2C4 × R2C5
- R3C2 × R3C3
- R4C3 × R5C3

**Available chapter opening**

1. R3C2 = moon: opposite in row 3, using R3C3.
2. R4C2 = sun: quota in column 2, using R3C2, R5C2, R6C2.

**Complete hint walkthrough**

1. R1C4 = sun. Row 1 cannot contain three identical symbols together.
2. R2C5 = moon. × requires opposite symbols.
3. R3C2 = moon. × requires opposite symbols.
4. R2C2 = sun. Column 2 needs 3 suns and 3 moons.
5. R2C3 = moon. Row 2 cannot contain three identical symbols together.
6. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
7. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
8. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
9. R3C1 = moon. Column 1 needs 3 suns and 3 moons.
10. R3C4 = moon. Column 4 cannot contain three identical symbols together.
11. R3C5 = sun. Row 3 needs 3 suns and 3 moons.
12. R4C1 = moon. Column 1 cannot contain three identical symbols together.
13. R4C2 = sun. Column 2 cannot contain three identical symbols together.
14. R4C3 = sun. × requires opposite symbols.
15. R4C4 = moon. Row 4 cannot contain three identical symbols together.
16. R4C6 = moon. Column 6 cannot contain three identical symbols together.
17. R4C5 = sun. Row 4 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
20. R6C4 = moon. Row 6 cannot contain three identical symbols together.
21. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S M S
S S M S M M
M M S M S S
M S S M S M
S M M S M S
S M S M S M
```

## 42 — Opposite Shores — Vertical Contrast

**6×6 · 15 fixed · 2 links · 21 direct deductions**

**Plan brief:** Move the opening × edge into a column and make its endpoint complete a horizontal pair.

**Starting grid**

```
. S . . M .
S M . . M .
. . . . . S
S . . M S .
. M . . M .
. M S . S S
```

**Links**

- R2C6 × R3C6
- R4C1 × R5C1

**Available chapter opening**

1. R2C6 = moon: opposite in column 6, using R3C6.
2. R2C4 = sun: pair in row 2, using R2C5, R2C6.

**Complete hint walkthrough**

1. R2C6 = moon. × requires opposite symbols.
2. R2C3 = sun. Row 2 needs 3 suns and 3 moons.
3. R2C4 = sun. Row 2 cannot contain three identical symbols together.
4. R3C1 = moon. Column 1 cannot contain three identical symbols together.
5. R3C2 = sun. Column 2 needs 3 suns and 3 moons.
6. R3C5 = sun. Column 5 cannot contain three identical symbols together.
7. R3C3 = moon. Row 3 needs 3 suns and 3 moons.
8. R3C4 = moon. Row 3 cannot contain three identical symbols together.
9. R4C2 = sun. Column 2 cannot contain three identical symbols together.
10. R4C3 = moon. Row 4 cannot contain three identical symbols together.
11. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
12. R5C1 = moon. × requires opposite symbols.
13. R5C3 = sun. Row 5 cannot contain three identical symbols together.
14. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
15. R1C4 = sun. Row 1 cannot contain three identical symbols together.
16. R5C4 = sun. Row 5 needs 3 suns and 3 moons.
17. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
18. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
19. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
20. R6C1 = moon. Row 6 needs 3 suns and 3 moons.
21. R6C4 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M S M M
S M S S M M
M S M M S S
S S M M S M
M M S S M S
M M S M S S
```

## 43 — Opposite Shores — Two Contrasts

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Use two consecutive × edges; establish that the endpoint matches the initial anchor.

**Starting grid**

```
. . S M M .
. . M M . .
S . . S . .
. . S M . S
. . . . . .
S . . S M .
```

**Links**

- R3C4 × R3C5
- R3C5 × R3C6

**Available chapter opening**

1. R3C5 = moon: opposite in row 3, using R3C4.
2. R3C6 = sun: opposite in row 3, using R3C5.

**Complete hint walkthrough**

1. R1C6 = sun. Row 1 cannot contain three identical symbols together.
2. R2C2 = sun. Row 2 cannot contain three identical symbols together.
3. R2C5 = sun. Row 2 cannot contain three identical symbols together.
4. R3C5 = moon. × requires opposite symbols.
5. R3C6 = sun. × requires opposite symbols.
6. R2C6 = moon. Column 6 cannot contain three identical symbols together.
7. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
8. R1C1 = moon. Column 1 cannot contain three identical symbols together.
9. R1C2 = sun. Row 1 needs 3 suns and 3 moons.
10. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
11. R3C3 = moon. Row 3 needs 3 suns and 3 moons.
12. R4C1 = moon. Column 1 cannot contain three identical symbols together.
13. R4C5 = sun. Column 5 needs 3 suns and 3 moons.
14. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
15. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
16. R5C2 = sun. Column 2 cannot contain three identical symbols together.
17. R5C4 = sun. Column 4 needs 3 suns and 3 moons.
18. R5C3 = moon. Row 5 cannot contain three identical symbols together.
19. R5C5 = sun. Column 5 needs 3 suns and 3 moons.
20. R5C6 = moon. Row 5 cannot contain three identical symbols together.
21. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
22. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
23. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M M S
S S M M S M
S M M S M S
M M S M S S
M S M S S M
S M S S M M
```

## 44 — Opposite Shores — Bent Contrast

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Bend the opposite chain across a row-column intersection; let its endpoint force an unlinked neighbor.

**Starting grid**

```
. . . . M .
. M . . . S
S . . S . S
. . S . S .
. S M . . .
. . S . S M
```

**Links**

- R2C5 × R3C5
- R3C4 × R3C5
- R4C4 × R4C5
- R6C3 × R6C4

**Available chapter opening**

1. R3C5 = moon: opposite in row 3, using R3C4.
2. R2C5 = sun: opposite in column 5, using R3C5.
3. R2C4 = moon: pair in row 2, using R2C5, R2C6.

**Complete hint walkthrough**

1. R1C6 = moon. Column 6 cannot contain three identical symbols together.
2. R1C4 = sun. Row 1 cannot contain three identical symbols together.
3. R2C4 = moon. Column 4 cannot contain three identical symbols together.
4. R2C3 = sun. Row 2 cannot contain three identical symbols together.
5. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
6. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
7. R1C2 = sun. Row 1 needs 3 suns and 3 moons.
8. R2C1 = moon. Column 1 cannot contain three identical symbols together.
9. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
10. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
11. R3C3 = moon. Row 3 needs 3 suns and 3 moons.
12. R3C5 = moon. × requires opposite symbols.
13. R4C2 = sun. Column 2 cannot contain three identical symbols together.
14. R4C1 = moon. Row 4 cannot contain three identical symbols together.
15. R4C4 = moon. × requires opposite symbols.
16. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
17. R5C5 = moon. Column 5 cannot contain three identical symbols together.
18. R5C4 = sun. Row 5 cannot contain three identical symbols together.
19. R5C6 = sun. Column 6 cannot contain three identical symbols together.
20. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C1 = sun. Column 1 cannot contain three identical symbols together.
22. R6C2 = moon. Row 6 cannot contain three identical symbols together.
23. R6C4 = moon. × requires opposite symbols.

**Solution**

```
S S M S M M
M M S M S S
S M M S M S
M S S M S M
M S M S M S
S M S M S M
```

## 45 — Opposite Shores — Clear Contrast

**6×6 · 17 fixed · 2 links · 19 direct deductions · lighter checkpoint**

**Plan brief:** Provide several anchored single × links and short direct cascades for a calmer puzzle.

**Starting grid**

```
. . . . . .
M . . M S S
. S M . . S
S . . . M M
. . S . S S
. M S M . M
```

**Links**

- R3C1 × R4C1
- R5C3 × R5C4

**Available chapter opening**

1. R5C4 = moon: opposite in row 5, using R5C3.
2. R3C1 = moon: opposite in column 1, using R4C1.

**Complete hint walkthrough**

1. R1C6 = moon. Column 6 cannot contain three identical symbols together.
2. R3C1 = moon. × requires opposite symbols.
3. R1C1 = sun. Column 1 cannot contain three identical symbols together.
4. R4C3 = moon. Column 3 cannot contain three identical symbols together.
5. R2C3 = sun. Column 3 cannot contain three identical symbols together.
6. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
7. R2C2 = moon. Row 2 needs 3 suns and 3 moons.
8. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
9. R4C4 = sun. Row 4 cannot contain three identical symbols together.
10. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
11. R5C2 = moon. Row 5 needs 3 suns and 3 moons.
12. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
13. R5C4 = moon. × requires opposite symbols.
14. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
15. R1C5 = moon. Row 1 needs 3 suns and 3 moons.
16. R3C4 = sun. Column 4 needs 3 suns and 3 moons.
17. R3C5 = moon. Row 3 cannot contain three identical symbols together.
18. R6C1 = sun. Row 6 needs 3 suns and 3 moons.
19. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M S M M
M M S M S S
M S M S M S
S S M S M M
M M S M S S
S M S M S M
```

## 46 — Opposite Shores — Mixed Signal

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Insert one = edge between two × edges; follow the actual signs rather than visual alternation.

**Starting grid**

```
M . . . . .
M . . S . M
S . S . S .
. . . S . .
S . . . . M
S M . M . .
```

**Links**

- R3C1 × R3C2
- R3C2 = R4C2
- R4C2 × R4C3

**Available chapter opening**

1. R3C2 = moon: opposite in row 3, using R3C1.
2. R4C2 = moon: equal in column 2, using R3C2.
3. R4C3 = sun: opposite in row 4, using R4C2.

**Complete hint walkthrough**

1. R3C2 = moon. × requires opposite symbols.
2. R3C4 = moon. Row 3 cannot contain three identical symbols together.
3. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
4. R1C6 = sun. Column 6 cannot contain three identical symbols together.
5. R4C1 = moon. Column 1 cannot contain three identical symbols together.
6. R4C2 = moon. = requires matching symbols.
7. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
8. R2C2 = sun. Column 2 cannot contain three identical symbols together.
9. R2C3 = moon. Row 2 cannot contain three identical symbols together.
10. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
11. R1C5 = moon. Column 5 cannot contain three identical symbols together.
12. R4C3 = sun. × requires opposite symbols.
13. R4C5 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C2 = sun. Column 2 cannot contain three identical symbols together.
16. R5C3 = moon. Row 5 cannot contain three identical symbols together.
17. R6C3 = sun. Row 6 cannot contain three identical symbols together.
18. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
19. R1C4 = sun. Row 1 cannot contain three identical symbols together.
20. R5C4 = moon. Column 4 needs 3 suns and 3 moons.
21. R5C5 = sun. Row 5 cannot contain three identical symbols together.
22. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
23. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S M S
M S M S S M
S M S M S M
M M S S M S
S S M M S M
S M S M M S
```

## 47 — Opposite Shores — Contrast Quota

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Anchor one member of an opposite-linked pair, place its partner, and count the known sun and moon toward the line quota.

**Starting grid**

```
S . . . S M
. M . M . .
. . . . . .
. S M . S .
. . . . S M
M M . S . .
```

**Links**

- R1C2 × R1C3
- R1C6 × R2C6
- R2C3 × R3C3
- R4C5 × R4C6

**Available chapter opening**

1. R4C6 = moon: opposite in row 4, using R4C5.
2. R2C6 = sun: quota in column 6, using R1C6, R4C6, R5C6.

**Complete hint walkthrough**

1. R2C3 = sun. Row 2 cannot contain three identical symbols together.
2. R2C5 = moon. Column 5 needs 3 suns and 3 moons.
3. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
4. R2C6 = sun. × requires opposite symbols.
5. R3C1 = moon. Column 1 cannot contain three identical symbols together.
6. R3C3 = moon. × requires opposite symbols.
7. R3C2 = sun. Row 3 cannot contain three identical symbols together.
8. R3C5 = moon. Column 5 cannot contain three identical symbols together.
9. R3C4 = sun. Row 3 cannot contain three identical symbols together.
10. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
11. R4C6 = moon. × requires opposite symbols.
12. R5C2 = moon. Column 2 cannot contain three identical symbols together.
13. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
14. R1C3 = moon. × requires opposite symbols.
15. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
16. R5C3 = sun. Column 3 cannot contain three identical symbols together.
17. R5C4 = moon. Row 5 cannot contain three identical symbols together.
18. R4C4 = sun. Column 4 needs 3 suns and 3 moons.
19. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
20. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C5 = moon. Row 6 cannot contain three identical symbols together.
23. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
S M S M M S
M S M S M S
M S M S S M
S M S M S M
M M S S M S
```

## 48 — Opposite Shores — Contrast Window

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Make the opposite endpoint create a gap pattern in a perpendicular line.

**Starting grid**

```
. . M . M .
S . . . . M
M . . . S .
. M . . S S
S . S . . M
M . . . . .
```

**Links**

- R2C2 × R3C2
- R5C3 × R6C3

**Available chapter opening**

1. R6C3 = moon: opposite in column 3, using R5C3.
2. R6C2 = sun: gap in row 6, using R6C1, R6C3.

**Complete hint walkthrough**

1. R1C4 = sun. Row 1 cannot contain three identical symbols together.
2. R2C5 = moon. Column 5 cannot contain three identical symbols together.
3. R2C4 = sun. Row 2 cannot contain three identical symbols together.
4. R3C4 = moon. Column 4 cannot contain three identical symbols together.
5. R4C4 = moon. Row 4 cannot contain three identical symbols together.
6. R4C3 = sun. Row 4 cannot contain three identical symbols together.
7. R3C3 = moon. Column 3 cannot contain three identical symbols together.
8. R2C3 = sun. Column 3 cannot contain three identical symbols together.
9. R2C2 = moon. Row 2 cannot contain three identical symbols together.
10. R3C2 = sun. × requires opposite symbols.
11. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
12. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
13. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
14. R5C2 = moon. Row 5 cannot contain three identical symbols together.
15. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
16. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
17. R5C4 = sun. Column 4 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R6C2 = sun. Column 2 cannot contain three identical symbols together.
20. R6C3 = moon. × requires opposite symbols.
21. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
22. R6C5 = sun. Row 6 cannot contain three identical symbols together.
23. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M S S M M
M S M M S S
M M S M S S
S M S S M M
M S M M S S
```

## 49 — Opposite Shores — Contrast Return

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Resolve a chain endpoint by a crossing quota, then propagate backward to its unfilled start.

**Starting grid**

```
. . M S . .
. . . S . .
. . . . . M
. . M M . M
. . S S M .
. M . . S M
```

**Links**

- R3C1 × R3C2
- R3C1 × R4C1

**Available chapter opening**

1. R4C1 = sun: quota in row 4, using R4C3, R4C4, R4C6.
2. R3C1 = moon: opposite in column 1, using R4C1.
3. R3C2 = sun: opposite in row 3, using R3C1.

**Complete hint walkthrough**

1. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
2. R1C5 = moon. Row 1 cannot contain three identical symbols together.
3. R2C6 = sun. Column 6 cannot contain three identical symbols together.
4. R2C5 = moon. Row 2 cannot contain three identical symbols together.
5. R3C4 = moon. Column 4 cannot contain three identical symbols together.
6. R3C5 = sun. Row 3 cannot contain three identical symbols together.
7. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
8. R3C1 = moon. × requires opposite symbols.
9. R3C2 = sun. × requires opposite symbols.
10. R3C3 = sun. Row 3 needs 3 suns and 3 moons.
11. R4C2 = sun. Row 4 cannot contain three identical symbols together.
12. R2C2 = moon. Column 2 cannot contain three identical symbols together.
13. R4C5 = sun. Row 4 cannot contain three identical symbols together.
14. R5C2 = moon. Row 5 cannot contain three identical symbols together.
15. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
16. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
17. R2C1 = sun. Column 1 cannot contain three identical symbols together.
18. R2C3 = moon. Row 2 needs 3 suns and 3 moons.
19. R5C6 = sun. Column 6 cannot contain three identical symbols together.
20. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
23. R6C4 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S M S
S M M S M S
M S S M S M
S S M M S M
M M S S M S
S M S M S M
```

## 50 — Opposite Shores — Contrast Review

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Combine a straight chain, a bend, and a balanced linked pair with a short finish.

**Starting grid**

```
S S M S . M
. . M . . .
. S . M . M
. M . . . M
. . . M M .
. . . . . .
```

**Links**

- R2C3 × R2C4
- R3C1 × R4C1
- R3C2 = R3C3
- R4C1 × R4C2

**Available chapter opening**

1. R4C1 = sun: opposite in row 4, using R4C2.
2. R3C1 = moon: opposite in column 1, using R4C1.
3. R3C5 = sun: quota in row 3, using R3C1, R3C4, R3C6.

**Complete hint walkthrough**

1. R1C5 = moon. Row 1 needs 3 suns and 3 moons.
2. R2C2 = moon. Column 2 cannot contain three identical symbols together.
3. R2C1 = sun. Row 2 cannot contain three identical symbols together.
4. R2C4 = sun. × requires opposite symbols.
5. R2C6 = sun. Column 6 cannot contain three identical symbols together.
6. R2C5 = moon. Row 2 cannot contain three identical symbols together.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C3 = sun. = requires matching symbols.
9. R3C5 = sun. Row 3 cannot contain three identical symbols together.
10. R4C1 = sun. × requires opposite symbols.
11. R4C4 = sun. Column 4 cannot contain three identical symbols together.
12. R4C5 = sun. Column 5 needs 3 suns and 3 moons.
13. R4C3 = moon. Row 4 cannot contain three identical symbols together.
14. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
15. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
16. R5C3 = sun. Row 5 cannot contain three identical symbols together.
17. R5C6 = sun. Row 5 cannot contain three identical symbols together.
18. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
19. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
20. R6C3 = sun. Row 6 cannot contain three identical symbols together.
21. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
22. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
23. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M M S M S
M S S M S M
S M M S S M
M S S M M S
M M S M S S
```

## 51 — Count the Light — One to Quota

**6×6 · 15 fixed · 2 links · 21 direct deductions**

**Plan brief:** Leave a line one symbol short of its quota and force that symbol through a visible pair.

**Starting grid**

```
. S . M . S
. M M . . .
S . . . . .
M S S . M .
S . . M . .
. . M S M .
```

**Links**

- R1C1 × R1C2
- R1C3 × R2C3

**Available chapter opening**

1. R2C1 = sun: pair in row 2, using R2C2, R2C3.
2. R6C1 = moon: quota in column 1, using R2C1, R3C1, R5C1.

**Complete hint walkthrough**

1. R1C1 = moon. × requires opposite symbols.
2. R1C3 = sun. × requires opposite symbols.
3. R1C5 = moon. Row 1 needs 3 suns and 3 moons.
4. R2C1 = sun. Row 2 cannot contain three identical symbols together.
5. R2C4 = sun. Row 2 cannot contain three identical symbols together.
6. R2C5 = sun. Column 5 needs 3 suns and 3 moons.
7. R2C6 = moon. Row 2 cannot contain three identical symbols together.
8. R3C5 = sun. Column 5 needs 3 suns and 3 moons.
9. R4C4 = moon. Row 4 cannot contain three identical symbols together.
10. R3C4 = sun. Column 4 cannot contain three identical symbols together.
11. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
12. R3C3 = moon. Row 3 cannot contain three identical symbols together.
13. R3C6 = moon. Row 3 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 cannot contain three identical symbols together.
15. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
16. R5C2 = moon. Row 5 cannot contain three identical symbols together.
17. R5C5 = sun. Column 5 cannot contain three identical symbols together.
18. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = sun. Row 6 cannot contain three identical symbols together.
21. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M M S
S M M S S M
S M M S S M
M S S M M S
S M S M S M
M S M S M S
```

## 52 — Count the Light — Vertical Ledger

**6×6 · 15 fixed · 3 links · 21 direct deductions**

**Plan brief:** Use a column as the first completed quota; its opposites unlock two separate rows.

**Starting grid**

```
. . . . S .
S S M . . .
. S S . . .
. . M . S M
M . . S . .
. S M M . M
```

**Links**

- R2C4 × R3C4
- R2C5 = R3C5
- R5C2 × R6C2

**Available chapter opening**

1. R4C2 = moon: quota in column 2, using R2C2, R3C2, R6C2.
2. R4C1 = sun: pair in row 4, using R4C2, R4C3.

**Complete hint walkthrough**

1. R1C2 = moon. Column 2 cannot contain three identical symbols together.
2. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
3. R1C4 = moon. Row 1 cannot contain three identical symbols together.
4. R3C1 = moon. Row 3 cannot contain three identical symbols together.
5. R3C4 = moon. Row 3 cannot contain three identical symbols together.
6. R2C4 = sun. × requires opposite symbols.
7. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
8. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
9. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
10. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
11. R3C5 = moon. = requires matching symbols.
12. R3C6 = sun. Row 3 cannot contain three identical symbols together.
13. R4C1 = sun. Column 1 cannot contain three identical symbols together.
14. R4C2 = moon. Column 2 cannot contain three identical symbols together.
15. R4C4 = sun. Row 4 cannot contain three identical symbols together.
16. R5C2 = moon. × requires opposite symbols.
17. R5C3 = sun. Row 5 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Row 6 needs 3 suns and 3 moons.
21. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S M S S
S S M S M M
M S S M M S
S M M S S M
M M S S M S
S S M M S M
```

## 53 — Count the Light — Split Blanks

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Separate a saturated line’s blanks into distant segments to teach counting across the whole line.

**Starting grid**

```
M . . S M .
. S . S . .
. . S . . M
. M . M M .
. S . . . M
. M . . . .
```

**Links**

- R2C6 × R3C6
- R4C1 × R4C2
- R5C5 × R5C6

**Available chapter opening**

1. R4C3 = sun: quota in row 4, using R4C2, R4C4, R4C5.
2. R5C3 = moon: pair in column 3, using R3C3, R4C3.

**Complete hint walkthrough**

1. R2C3 = moon. Row 2 cannot contain three identical symbols together.
2. R2C6 = sun. × requires opposite symbols.
3. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
4. R2C5 = moon. Row 2 cannot contain three identical symbols together.
5. R3C1 = sun. Column 1 cannot contain three identical symbols together.
6. R3C2 = moon. Row 3 cannot contain three identical symbols together.
7. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
8. R1C3 = moon. Row 1 cannot contain three identical symbols together.
9. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
10. R3C4 = moon. Column 4 cannot contain three identical symbols together.
11. R3C5 = sun. Row 3 cannot contain three identical symbols together.
12. R4C1 = sun. × requires opposite symbols.
13. R4C3 = sun. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 cannot contain three identical symbols together.
15. R5C1 = moon. Column 1 cannot contain three identical symbols together.
16. R5C3 = moon. Column 3 cannot contain three identical symbols together.
17. R5C4 = sun. Row 5 needs 3 suns and 3 moons.
18. R5C5 = sun. × requires opposite symbols.
19. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
20. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
21. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
22. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
23. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S M S
M S M S M S
S M S M S M
S M S M M S
M S M S S M
S M S M S M
```

## 54 — Count the Light — Link to Quota

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Use an anchored link to provide the last required symbol before filling all remaining opposites.

**Starting grid**

```
. M . S . M
S S M . . .
. . . M . .
. . M . S .
. . . . . .
. M S . M S
```

**Links**

- R1C2 = R1C3
- R1C5 = R2C5

**Available chapter opening**

1. R1C3 = moon: equal in row 1, using R1C2.
2. R3C3 = sun: quota in column 3, using R1C3, R2C3, R4C3.

**Complete hint walkthrough**

1. R1C3 = moon. = requires matching symbols.
2. R1C1 = sun. Row 1 cannot contain three identical symbols together.
3. R1C5 = sun. Row 1 needs 3 suns and 3 moons.
4. R2C5 = sun. = requires matching symbols.
5. R2C4 = moon. Row 2 needs 3 suns and 3 moons.
6. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C3 = sun. Column 3 cannot contain three identical symbols together.
9. R3C5 = moon. Column 5 cannot contain three identical symbols together.
10. R3C2 = sun. Row 3 needs 3 suns and 3 moons.
11. R3C6 = sun. Row 3 cannot contain three identical symbols together.
12. R4C2 = moon. Column 2 cannot contain three identical symbols together.
13. R4C1 = sun. Row 4 cannot contain three identical symbols together.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R4C6 = moon. Row 4 cannot contain three identical symbols together.
16. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
17. R5C2 = sun. Column 2 cannot contain three identical symbols together.
18. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
19. R5C4 = moon. Row 5 cannot contain three identical symbols together.
20. R5C5 = moon. Column 5 needs 3 suns and 3 moons.
21. R5C6 = sun. Row 5 cannot contain three identical symbols together.
22. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
23. R6C4 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S S M
S S M M S M
M S S M M S
S M M S S M
M S S M M S
M M S S M S
```

## 55 — Count the Light — Clear Ledger

**6×6 · 17 fixed · 2 links · 19 direct deductions · lighter checkpoint**

**Plan brief:** Supply two near-complete lines with independent entry moves for a shorter consolidation.

**Starting grid**

```
M . M . . S
. M . . M M
M . M S M .
M . . . . .
. . S M M .
. M M S . .
```

**Links**

- R3C3 × R4C3
- R6C5 × R6C6

**Available chapter opening**

1. R2C4 = sun: quota in row 2, using R2C2, R2C5, R2C6.
2. R2C3 = sun: quota in column 3, using R1C3, R3C3, R6C3.

**Complete hint walkthrough**

1. R1C2 = sun. Row 1 cannot contain three identical symbols together.
2. R1C5 = sun. Column 5 cannot contain three identical symbols together.
3. R1C4 = moon. Row 1 cannot contain three identical symbols together.
4. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
5. R2C3 = sun. Row 2 needs 3 suns and 3 moons.
6. R2C4 = sun. Row 2 cannot contain three identical symbols together.
7. R3C2 = sun. Row 3 cannot contain three identical symbols together.
8. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
9. R4C3 = sun. × requires opposite symbols.
10. R4C4 = moon. Column 4 cannot contain three identical symbols together.
11. R4C5 = sun. Column 5 cannot contain three identical symbols together.
12. R5C1 = sun. Column 1 cannot contain three identical symbols together.
13. R5C2 = moon. Row 5 cannot contain three identical symbols together.
14. R4C2 = sun. Column 2 cannot contain three identical symbols together.
15. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C6 = sun. Row 5 cannot contain three identical symbols together.
17. R6C1 = sun. Row 6 cannot contain three identical symbols together.
18. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
19. R6C6 = moon. × requires opposite symbols.

**Solution**

```
M S M M S S
S M S S M M
M S M S M S
M S S M S M
S M S M M S
S M M S S M
```

## 56 — Count the Light — Paired Contribution

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Let a known matching linked pair contribute two symbols to one quota.

**Starting grid**

```
. . M . . M
M . S . M S
. S . . S .
M . . . S .
. . M S . .
. S . . . .
```

**Links**

- R1C2 = R1C3
- R1C2 = R2C2
- R3C2 × R4C2
- R6C2 = R6C3

**Available chapter opening**

1. R1C2 = moon: equal in row 1, using R1C3.
2. R2C2 = moon: equal in column 2, using R1C2.
3. R2C4 = sun: quota in row 2, using R2C1, R2C2, R2C5.

**Complete hint walkthrough**

1. R1C2 = moon. = requires matching symbols.
2. R1C1 = sun. Row 1 cannot contain three identical symbols together.
3. R1C4 = sun. Row 1 cannot contain three identical symbols together.
4. R1C5 = sun. Row 1 needs 3 suns and 3 moons.
5. R2C2 = moon. = requires matching symbols.
6. R2C4 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C1 = sun. Column 1 cannot contain three identical symbols together.
8. R3C3 = moon. Row 3 cannot contain three identical symbols together.
9. R3C4 = moon. Row 3 needs 3 suns and 3 moons.
10. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
11. R4C2 = moon. × requires opposite symbols.
12. R4C3 = sun. Row 4 cannot contain three identical symbols together.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
16. R5C5 = moon. Column 5 cannot contain three identical symbols together.
17. R6C3 = sun. = requires matching symbols.
18. R6C1 = moon. Row 6 cannot contain three identical symbols together.
19. R5C1 = sun. Column 1 cannot contain three identical symbols together.
20. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C4 = moon. Row 6 cannot contain three identical symbols together.
22. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
23. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M M S S M
M M S S M S
S S M M S M
M M S M S S
S S M S M M
M S S M M S
```

## 57 — Count the Light — Balanced Contribution

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Resolve an opposite-linked pair from a crossing anchor, then count its known sun and moon toward the line quota.

**Starting grid**

```
. M . . . .
. . . M . S
. S . S . S
. . . . . .
. M S S . M
M . . M M .
```

**Links**

- R1C5 × R1C6
- R6C5 × R6C6

**Available chapter opening**

1. R6C6 = sun: opposite in row 6, using R6C5.
2. R4C6 = moon: quota in column 6, using R2C6, R3C6, R6C6.

**Complete hint walkthrough**

1. R1C6 = moon. Column 6 cannot contain three identical symbols together.
2. R1C5 = sun. × requires opposite symbols.
3. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
4. R3C3 = moon. Row 3 cannot contain three identical symbols together.
5. R3C5 = moon. Row 3 cannot contain three identical symbols together.
6. R4C4 = moon. Column 4 cannot contain three identical symbols together.
7. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
8. R1C3 = moon. Row 1 cannot contain three identical symbols together.
9. R1C1 = sun. Row 1 cannot contain three identical symbols together.
10. R2C3 = sun. Column 3 cannot contain three identical symbols together.
11. R4C6 = moon. Column 6 cannot contain three identical symbols together.
12. R4C5 = sun. Row 4 cannot contain three identical symbols together.
13. R5C5 = moon. Row 5 cannot contain three identical symbols together.
14. R2C5 = sun. Column 5 needs 3 suns and 3 moons.
15. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
16. R2C2 = moon. Row 2 needs 3 suns and 3 moons.
17. R4C1 = sun. Column 1 cannot contain three identical symbols together.
18. R4C2 = sun. Column 2 needs 3 suns and 3 moons.
19. R4C3 = moon. Row 4 cannot contain three identical symbols together.
20. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
21. R6C2 = sun. Row 6 needs 3 suns and 3 moons.
22. R6C3 = sun. Row 6 cannot contain three identical symbols together.
23. R6C6 = sun. × requires opposite symbols.

**Solution**

```
S M M S S M
M M S M S S
M S M S M S
S S M M S M
S M S S M M
M S S M M S
```

## 58 — Count the Light — Crossed Ledgers

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Complete one row quota to reach a column quota, then finish a second row.

**Starting grid**

```
. . S S M S
. . . S . .
. M . M M .
. . . . . .
. M S . S .
S . . . S .
```

**Links**

- R4C3 × R5C3
- R4C4 × R5C4
- R5C1 = R5C2

**Available chapter opening**

1. R1C2 = moon: quota in row 1, using R1C3, R1C4, R1C6.
2. R6C2 = sun: quota in column 2, using R1C2, R3C2, R5C2.
3. R6C3 = moon: quota in row 6, using R6C1, R6C2, R6C5.

**Complete hint walkthrough**

1. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
2. R1C2 = moon. Row 1 cannot contain three identical symbols together.
3. R2C2 = sun. Column 2 cannot contain three identical symbols together.
4. R2C3 = moon. Row 2 cannot contain three identical symbols together.
5. R2C5 = sun. Column 5 cannot contain three identical symbols together.
6. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
7. R2C6 = moon. Row 2 cannot contain three identical symbols together.
8. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
9. R3C3 = sun. Row 3 cannot contain three identical symbols together.
10. R3C6 = sun. Row 3 cannot contain three identical symbols together.
11. R4C2 = sun. Column 2 cannot contain three identical symbols together.
12. R4C3 = moon. × requires opposite symbols.
13. R4C5 = moon. Column 5 cannot contain three identical symbols together.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R5C1 = moon. = requires matching symbols.
16. R4C1 = sun. Column 1 needs 3 suns and 3 moons.
17. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
18. R5C4 = moon. × requires opposite symbols.
19. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
21. R6C3 = moon. Row 6 cannot contain three identical symbols together.
22. R6C4 = moon. Row 6 needs 3 suns and 3 moons.
23. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S S M S
M S M S S M
S M S M M S
S S M S M M
M M S M S S
S S M M S M
```

## 59 — Count the Light — Return Ledger

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Start and finish in the same line after collecting count deductions from two crossing columns.

**Starting grid**

```
. M . . . .
. M M . . M
. S S . . M
. . S M . .
S . . S M .
S . . . . .
```

**Links**

- R1C1 × R2C1
- R2C5 = R3C5
- R5C3 = R6C3
- R5C6 × R6C6

**Available chapter opening**

1. R2C1 = sun: pair in row 2, using R2C2, R2C3.
2. R1C1 = moon: quota in column 1, using R2C1, R5C1, R6C1.
3. R1C3 = sun: pair in row 1, using R1C1, R1C2.
4. R5C3 = moon: quota in column 3, using R1C3, R3C3, R4C3.

**Complete hint walkthrough**

1. R1C6 = sun. Column 6 cannot contain three identical symbols together.
2. R2C1 = sun. Row 2 cannot contain three identical symbols together.
3. R1C1 = moon. × requires opposite symbols.
4. R1C3 = sun. Row 1 cannot contain three identical symbols together.
5. R2C4 = sun. Row 2 cannot contain three identical symbols together.
6. R2C5 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C1 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = moon. Row 3 cannot contain three identical symbols together.
9. R3C5 = sun. = requires matching symbols.
10. R1C5 = moon. Column 5 cannot contain three identical symbols together.
11. R1C4 = sun. Row 1 needs 3 suns and 3 moons.
12. R4C1 = moon. Column 1 cannot contain three identical symbols together.
13. R4C5 = moon. Column 5 cannot contain three identical symbols together.
14. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
15. R4C6 = sun. Row 4 cannot contain three identical symbols together.
16. R5C2 = moon. Column 2 cannot contain three identical symbols together.
17. R5C3 = moon. Column 3 cannot contain three identical symbols together.
18. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
20. R6C3 = moon. = requires matching symbols.
21. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
22. R6C5 = sun. Row 6 cannot contain three identical symbols together.
23. R6C6 = moon. × requires opposite symbols.

**Solution**

```
M M S S M S
S M M S S M
M S S M S M
M S S M M S
S M M S M S
S S M M S M
```

## 60 — Count the Light — Quota Review

**6×6 · 13 fixed · 2 links · 23 direct deductions**

**Plan brief:** Mix split blanks, a known pair contribution, and a balanced linked pair; avoid counting as a speed test.

**Starting grid**

```
. S . S M M
. . . . . .
M M . . . S
. S . S S .
. . M . . .
. . S . . M
```

**Links**

- R2C3 × R2C4
- R5C5 × R5C6

**Available chapter opening**

1. R4C6 = moon: quota in row 4, using R4C2, R4C4, R4C5.
2. R5C6 = sun: gap in column 6, using R4C6, R6C6.
3. R5C5 = moon: opposite in row 5, using R5C6.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
3. R3C3 = sun. Row 3 cannot contain three identical symbols together.
4. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
5. R2C1 = sun. Column 1 cannot contain three identical symbols together.
6. R4C3 = moon. Row 4 cannot contain three identical symbols together.
7. R2C3 = sun. Column 3 needs 3 suns and 3 moons.
8. R2C2 = moon. Row 2 cannot contain three identical symbols together.
9. R2C4 = moon. × requires opposite symbols.
10. R4C6 = moon. Row 4 cannot contain three identical symbols together.
11. R2C6 = sun. Column 6 needs 3 suns and 3 moons.
12. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
13. R3C5 = sun. Column 5 cannot contain three identical symbols together.
14. R3C4 = moon. Row 3 cannot contain three identical symbols together.
15. R5C1 = sun. Column 1 cannot contain three identical symbols together.
16. R5C5 = moon. Column 5 cannot contain three identical symbols together.
17. R5C4 = sun. Row 5 cannot contain three identical symbols together.
18. R5C6 = sun. × requires opposite symbols.
19. R5C2 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.
23. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M S M M
S M S M M S
M M S M S S
M S M S S M
S M M S M S
M S S M S M
```
