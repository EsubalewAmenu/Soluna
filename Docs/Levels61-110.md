# Soluna levels 61–110

Fifty original 6×6 puzzles implementing Crossroads, Corner Lanterns, Paired Bridges, Evening Review, and Vertical Rhythm. Every row and column needs three suns and three moons. Levels 61–100 target easy–medium reasoning; levels 101–110 emphasize vertical pairs at a medium design target. Levels ending in 5 have more fixed clues as recovery puzzles. Human playtest calibration remains future work.

Every puzzle has one solution and a full direct-rule walkthrough verified independently in Python and in the C# runtime checks. Each has an explicit chapter proof recipe: the intended technique is present in the actual starting board, rather than only in its title. Boards are checked against existing puzzles under rotation, reflection and sun/moon swapping; new answers are also distinct under those transforms.

S = sun, M = moon, . = editable. Coordinates are one-based. The chapter proof is one available opening route; the complete walkthrough uses the same deterministic scanning order as the current hint engine.

## 61 — Crossroads — First Crossing

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Put the visible entry in a row and its next forced placement in a column two steps away.

**Starting grid**

```
M . . . . .
S . . S S .
. S M . . .
. . S M . S
. . M . . .
M S . . S M
```

**Links**

- R2C1 × R2C2
- R2C4 × R3C4
- R3C2 × R4C2
- R4C5 × R4C6

**Available chapter opening**

1. R2C3 = moon: pair in row 2, using R2C4, R2C5.
2. R6C3 = sun: quota in column 3, using R2C3, R3C3, R5C3.
3. R6C4 = moon: pair in row 6, using R6C2, R6C3.

**Complete hint walkthrough**

1. R2C2 = moon. × requires opposite symbols.
2. R2C3 = moon. Row 2 cannot contain three identical symbols together.
3. R1C3 = sun. Column 3 cannot contain three identical symbols together.
4. R2C6 = moon. Row 2 cannot contain three identical symbols together.
5. R3C4 = moon. × requires opposite symbols.
6. R3C5 = sun. Row 3 cannot contain three identical symbols together.
7. R1C5 = moon. Column 5 cannot contain three identical symbols together.
8. R4C2 = moon. × requires opposite symbols.
9. R4C5 = moon. × requires opposite symbols.
10. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
11. R3C1 = moon. Column 1 cannot contain three identical symbols together.
12. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
13. R5C1 = sun. Column 1 needs 3 suns and 3 moons.
14. R5C4 = sun. Column 4 cannot contain three identical symbols together.
15. R5C5 = moon. Column 5 needs 3 suns and 3 moons.
16. R5C6 = moon. Column 6 cannot contain three identical symbols together.
17. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
18. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
19. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
20. R1C4 = sun. Row 1 needs 3 suns and 3 moons.
21. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S S M S
S M M S S M
M S M M S S
S M S M M S
S S M S M M
M S S M S M
```

## 62 — Crossroads — Turn the Route

**6×6 · 14 fixed · 5 links · 22 direct deductions**

**Plan brief:** Reverse the route: begin vertically and use the resulting row to unlock a distant column.

**Starting grid**

```
. . . . . .
M . . . . .
S . M M . M
S . M . S .
M . . M . S
. S . M . S
```

**Links**

- R1C5 = R1C6
- R2C4 × R3C4
- R3C1 = R3C2
- R5C5 × R5C6
- R5C5 × R6C5

**Available chapter opening**

1. R4C4 = sun: gap in column 4, using R3C4, R5C4.
2. R4C6 = moon: quota in row 4, using R4C1, R4C4, R4C5.
3. R2C6 = sun: pair in column 6, using R3C6, R4C6.

**Complete hint walkthrough**

1. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
2. R2C3 = sun. Column 3 cannot contain three identical symbols together.
3. R2C4 = sun. × requires opposite symbols.
4. R2C2 = moon. Row 2 cannot contain three identical symbols together.
5. R2C5 = moon. Row 2 cannot contain three identical symbols together.
6. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
7. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
8. R1C5 = moon. = requires matching symbols.
9. R3C2 = sun. = requires matching symbols.
10. R3C5 = sun. Row 3 cannot contain three identical symbols together.
11. R4C4 = sun. Column 4 cannot contain three identical symbols together.
12. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
13. R4C6 = moon. Row 4 cannot contain three identical symbols together.
14. R5C3 = sun. Column 3 cannot contain three identical symbols together.
15. R5C5 = moon. × requires opposite symbols.
16. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
17. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
18. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
19. R1C3 = sun. Row 1 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
22. R6C5 = sun. × requires opposite symbols.

**Solution**

```
S M S S M M
M M S S M S
S S M M S M
S M M S S M
M S S M M S
M S M M S S
```

## 63 — Crossroads — Two Crossings

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Require two row-column transfers before a new ordinary pair becomes visible.

**Starting grid**

```
. . . . . .
M . . M . .
. . . M . M
S . . S S .
. . . S . S
M . M M . S
```

**Links**

- R3C5 × R3C6
- R5C1 = R5C2
- R5C5 × R6C5

**Available chapter opening**

1. R4C3 = moon: pair in row 4, using R4C4, R4C5.
2. R5C3 = sun: gap in column 3, using R4C3, R6C3.
3. R5C1 = moon: quota in row 5, using R5C3, R5C4, R5C6.

**Complete hint walkthrough**

1. R1C4 = sun. Column 4 cannot contain three identical symbols together.
2. R3C5 = sun. × requires opposite symbols.
3. R2C5 = moon. Column 5 cannot contain three identical symbols together.
4. R2C2 = sun. Row 2 needs 3 suns and 3 moons.
5. R2C3 = sun. Row 2 cannot contain three identical symbols together.
6. R2C6 = sun. Row 2 cannot contain three identical symbols together.
7. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
8. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
9. R4C3 = moon. Row 4 cannot contain three identical symbols together.
10. R4C6 = moon. Row 4 cannot contain three identical symbols together.
11. R5C3 = sun. Column 3 cannot contain three identical symbols together.
12. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
13. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
14. R3C1 = sun. Column 1 needs 3 suns and 3 moons.
15. R5C2 = moon. = requires matching symbols.
16. R3C2 = sun. Column 2 cannot contain three identical symbols together.
17. R1C2 = moon. Column 2 cannot contain three identical symbols together.
18. R3C3 = moon. Row 3 cannot contain three identical symbols together.
19. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
20. R1C5 = moon. Row 1 cannot contain three identical symbols together.
21. R5C5 = moon. Row 5 cannot contain three identical symbols together.
22. R6C2 = sun. Row 6 cannot contain three identical symbols together.
23. R6C5 = sun. × requires opposite symbols.

**Solution**

```
S M S S M M
M S S M M S
S S M M S M
S M M S S M
M M S S M S
M S M M S S
```

## 64 — Crossroads — Side Crossing

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Place the useful crossing off center so visual symmetry cannot stand in for logic.

**Starting grid**

```
. M . M . .
. S . M . M
. S . . S .
. . . . M .
S . . . . .
. S M S S .
```

**Links**

- R3C4 = R3C5
- R4C4 = R4C5
- R4C4 × R5C4
- R5C6 × R6C6

**Available chapter opening**

1. R2C5 = sun: gap in row 2, using R2C4, R2C6.
2. R1C5 = moon: pair in column 5, using R2C5, R3C5.
3. R1C3 = sun: quota in row 1, using R1C2, R1C4, R1C5.

**Complete hint walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R2C5 = sun. Row 2 cannot contain three identical symbols together.
3. R1C5 = moon. Column 5 cannot contain three identical symbols together.
4. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
5. R1C6 = sun. Row 1 cannot contain three identical symbols together.
6. R3C4 = sun. = requires matching symbols.
7. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
8. R3C3 = moon. Row 3 cannot contain three identical symbols together.
9. R3C6 = moon. Row 3 cannot contain three identical symbols together.
10. R4C2 = moon. Column 2 cannot contain three identical symbols together.
11. R4C4 = moon. = requires matching symbols.
12. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
13. R2C1 = moon. Column 1 needs 3 suns and 3 moons.
14. R2C3 = sun. Row 2 needs 3 suns and 3 moons.
15. R4C3 = sun. Row 4 cannot contain three identical symbols together.
16. R4C6 = sun. Row 4 cannot contain three identical symbols together.
17. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
18. R5C3 = moon. Column 3 needs 3 suns and 3 moons.
19. R5C4 = sun. × requires opposite symbols.
20. R5C5 = moon. Column 5 needs 3 suns and 3 moons.
21. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
22. R6C1 = moon. Row 6 needs 3 suns and 3 moons.
23. R6C6 = moon. × requires opposite symbols.

**Solution**

```
S M S M M S
M S S M S M
M S M S S M
S M S M M S
S M M S M S
M S M S S M
```

## 65 — Crossroads — Open Crossing

**6×6 · 16 fixed · 5 links · 20 direct deductions · lighter checkpoint**

**Plan brief:** Use two independent entry moves that meet in one central line for a gentler checkpoint.

**Starting grid**

```
. . . . M .
. M . . M .
S . . . . M
. S . . S M
M M . S M .
M S S . . M
```

**Links**

- R2C5 × R2C6
- R3C4 = R4C4
- R5C3 = R5C4
- R5C5 × R6C5
- R6C4 × R6C5

**Available chapter opening**

1. R5C3 = sun: pair in row 5, using R5C1, R5C2.
2. R6C5 = sun: quota in column 5, using R1C5, R2C5, R5C5.

**Complete hint walkthrough**

1. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
2. R2C6 = sun. × requires opposite symbols.
3. R3C5 = sun. Column 5 cannot contain three identical symbols together.
4. R4C1 = sun. Column 1 cannot contain three identical symbols together.
5. R2C1 = moon. Column 1 cannot contain three identical symbols together.
6. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
7. R2C3 = sun. Row 2 cannot contain three identical symbols together.
8. R2C4 = sun. Row 2 needs 3 suns and 3 moons.
9. R4C3 = moon. Row 4 cannot contain three identical symbols together.
10. R4C4 = moon. Row 4 needs 3 suns and 3 moons.
11. R3C4 = moon. = requires matching symbols.
12. R5C3 = sun. = requires matching symbols.
13. R1C3 = moon. Column 3 needs 3 suns and 3 moons.
14. R1C4 = sun. Row 1 cannot contain three identical symbols together.
15. R1C2 = moon. Row 1 needs 3 suns and 3 moons.
16. R3C2 = sun. Column 2 cannot contain three identical symbols together.
17. R3C3 = moon. Row 3 cannot contain three identical symbols together.
18. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C4 = moon. Row 6 cannot contain three identical symbols together.
20. R6C5 = sun. × requires opposite symbols.

**Solution**

```
S M M S M S
M M S S M S
S S M M S M
S S M M S M
M M S S M S
M S S M S M
```

## 66 — Crossroads — Signed Crossing

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Route a transfer through a single = or × edge before continuing along an unlinked line.

**Starting grid**

```
. . M . . .
. M . S . S
M S . . . .
S . . . M M
M M . . . .
. . . S . S
```

**Links**

- R1C1 = R2C1
- R5C3 = R6C3
- R6C2 × R6C3

**Available chapter opening**

1. R5C3 = sun: pair in row 5, using R5C1, R5C2.
2. R6C3 = sun: equal in column 3, using R5C3.
3. R6C2 = moon: quota in row 6, using R6C3, R6C4, R6C6.

**Complete hint walkthrough**

1. R2C5 = moon. Row 2 cannot contain three identical symbols together.
2. R3C5 = sun. Column 5 cannot contain three identical symbols together.
3. R4C4 = sun. Row 4 cannot contain three identical symbols together.
4. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
5. R1C2 = sun. Row 1 cannot contain three identical symbols together.
6. R1C5 = sun. Row 1 cannot contain three identical symbols together.
7. R3C4 = moon. Column 4 cannot contain three identical symbols together.
8. R5C3 = sun. Row 5 cannot contain three identical symbols together.
9. R5C4 = moon. Column 4 cannot contain three identical symbols together.
10. R5C5 = sun. Row 5 needs 3 suns and 3 moons.
11. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
12. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
13. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
14. R2C1 = sun. = requires matching symbols.
15. R2C3 = moon. Row 2 needs 3 suns and 3 moons.
16. R3C3 = sun. Column 3 cannot contain three identical symbols together.
17. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
18. R4C3 = moon. Column 3 cannot contain three identical symbols together.
19. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
22. R6C3 = sun. = requires matching symbols.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M M S M
S M M S M S
M S S M S M
S S M S M M
M M S M S S
M M S S M S
```

## 67 — Crossroads — Gap Crossing

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Make one crossing result establish a separated-twins endpoint in the next line.

**Starting grid**

```
. S M . . .
. S . . S .
M . S . . .
. . S S . .
M S . . M S
. . . . . S
```

**Links**

- R3C3 × R3C4
- R4C1 × R4C2
- R4C5 = R5C5
- R5C2 × R6C2

**Available chapter opening**

1. R5C3 = moon: pair in column 3, using R3C3, R4C3.
2. R5C4 = sun: gap in row 5, using R5C3, R5C5.
3. R3C4 = moon: pair in column 4, using R4C4, R5C4.

**Complete hint walkthrough**

1. R2C3 = moon. Column 3 cannot contain three identical symbols together.
2. R3C2 = moon. Column 2 cannot contain three identical symbols together.
3. R3C4 = moon. × requires opposite symbols.
4. R3C5 = sun. Row 3 needs 3 suns and 3 moons.
5. R1C5 = moon. Column 5 cannot contain three identical symbols together.
6. R1C4 = sun. Row 1 cannot contain three identical symbols together.
7. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
8. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
9. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
10. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
11. R4C1 = sun. Column 1 cannot contain three identical symbols together.
12. R4C2 = moon. × requires opposite symbols.
13. R4C5 = moon. = requires matching symbols.
14. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
15. R5C3 = moon. Column 3 cannot contain three identical symbols together.
16. R5C4 = sun. Row 5 cannot contain three identical symbols together.
17. R2C4 = moon. Column 4 needs 3 suns and 3 moons.
18. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = moon. × requires opposite symbols.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C4 = moon. Column 4 cannot contain three identical symbols together.
23. R6C5 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S S M M S M
M M S M S S
S M S S M M
M S M S M S
M M S M S S
```

## 68 — Crossroads — Quota Crossing

**6×6 · 13 fixed · 5 links · 23 direct deductions**

**Plan brief:** Use a line quota as the bridge between two otherwise separate pair deductions.

**Starting grid**

```
. . . . . .
. M S . . S
S . . S . S
. . S . S .
S . M . M .
. . . S . M
```

**Links**

- R2C3 × R2C4
- R2C5 × R2C6
- R3C1 × R4C1
- R4C2 = R4C3
- R5C6 × R6C6

**Available chapter opening**

1. R3C2 = moon: quota in row 3, using R3C1, R3C4, R3C6.
2. R4C2 = sun: pair in column 2, using R2C2, R3C2.
3. R4C4 = moon: quota in row 4, using R4C2, R4C3, R4C5.

**Complete hint walkthrough**

1. R1C6 = moon. Column 6 cannot contain three identical symbols together.
2. R2C4 = moon. × requires opposite symbols.
3. R2C5 = moon. × requires opposite symbols.
4. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
5. R1C1 = moon. Column 1 cannot contain three identical symbols together.
6. R3C2 = moon. Row 3 needs 3 suns and 3 moons.
7. R1C2 = sun. Column 2 cannot contain three identical symbols together.
8. R3C3 = moon. Row 3 needs 3 suns and 3 moons.
9. R3C5 = moon. Row 3 cannot contain three identical symbols together.
10. R1C5 = sun. Column 5 cannot contain three identical symbols together.
11. R4C1 = moon. × requires opposite symbols.
12. R4C2 = sun. = requires matching symbols.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
15. R5C4 = sun. Row 5 cannot contain three identical symbols together.
16. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
17. R1C3 = sun. Row 1 needs 3 suns and 3 moons.
18. R5C6 = sun. × requires opposite symbols.
19. R5C2 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
22. R6C3 = moon. Row 6 cannot contain three identical symbols together.
23. R6C5 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M S M
S M S M M S
S M M S M S
M S S M S M
S M M S M S
M S M S S M
```

## 69 — Crossroads — Returning Route

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Bring a deduction back into its starting band after three justified line exchanges.

**Starting grid**

```
. . . . . .
S . . M M .
. . S M . .
. . . S . M
. S . . M S
M M S . . .
```

**Links**

- R1C5 = R2C5
- R3C5 = R4C5
- R5C3 × R6C3

**Available chapter opening**

1. R2C3 = sun: pair in row 2, using R2C4, R2C5.
2. R5C3 = moon: quota in column 3, using R2C3, R3C3, R6C3.
3. R5C4 = sun: gap in row 5, using R5C3, R5C5.
4. R6C4 = moon: pair in column 4, using R4C4, R5C4.

**Complete hint walkthrough**

1. R1C4 = sun. Column 4 cannot contain three identical symbols together.
2. R1C5 = moon. = requires matching symbols.
3. R2C3 = sun. Row 2 cannot contain three identical symbols together.
4. R1C3 = moon. Column 3 cannot contain three identical symbols together.
5. R2C2 = moon. Row 2 cannot contain three identical symbols together.
6. R2C6 = sun. Row 2 cannot contain three identical symbols together.
7. R3C5 = sun. Column 5 cannot contain three identical symbols together.
8. R4C3 = moon. Column 3 cannot contain three identical symbols together.
9. R4C5 = sun. = requires matching symbols.
10. R5C3 = moon. × requires opposite symbols.
11. R5C4 = sun. Row 5 cannot contain three identical symbols together.
12. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
13. R4C1 = sun. Column 1 cannot contain three identical symbols together.
14. R3C1 = moon. Column 1 cannot contain three identical symbols together.
15. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
16. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
17. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
18. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
19. R3C2 = sun. Column 2 cannot contain three identical symbols together.
20. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
21. R6C4 = moon. Column 4 cannot contain three identical symbols together.
22. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
23. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M S M M
S M S M M S
M S S M S M
S M M S S M
M S M S M S
M M S M S S
```

## 70 — Crossroads — Crossing Review

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Combine linked and unlinked transfers in a route that clearly opens the last unsolved cluster.

**Starting grid**

```
. S . . M .
. M . . . .
. . . S M S
M . . . . .
S . . M . .
S M . S . S
```

**Links**

- R2C4 = R2C5
- R4C1 × R4C2
- R4C5 = R5C5
- R5C1 × R5C2

**Available chapter opening**

1. R2C5 = sun: gap in column 5, using R1C5, R3C5.
2. R2C4 = sun: equal in row 2, using R2C5.
3. R1C4 = moon: quota in column 4, using R2C4, R3C4, R6C4.
4. R1C3 = sun: pair in row 1, using R1C4, R1C5.

**Complete hint walkthrough**

1. R2C5 = sun. Column 5 cannot contain three identical symbols together.
2. R2C4 = sun. = requires matching symbols.
3. R1C4 = moon. Column 4 cannot contain three identical symbols together.
4. R1C3 = sun. Row 1 cannot contain three identical symbols together.
5. R1C1 = moon. Row 1 cannot contain three identical symbols together.
6. R1C6 = sun. Row 1 cannot contain three identical symbols together.
7. R2C3 = moon. Row 2 cannot contain three identical symbols together.
8. R2C1 = sun. Row 2 cannot contain three identical symbols together.
9. R2C6 = moon. Row 2 cannot contain three identical symbols together.
10. R3C1 = moon. Column 1 needs 3 suns and 3 moons.
11. R4C2 = sun. × requires opposite symbols.
12. R4C4 = moon. Column 4 cannot contain three identical symbols together.
13. R4C6 = moon. Column 6 needs 3 suns and 3 moons.
14. R4C3 = sun. Row 4 needs 3 suns and 3 moons.
15. R4C5 = sun. Row 4 cannot contain three identical symbols together.
16. R5C2 = moon. × requires opposite symbols.
17. R3C2 = sun. Column 2 needs 3 suns and 3 moons.
18. R3C3 = moon. Row 3 cannot contain three identical symbols together.
19. R5C3 = sun. Row 5 cannot contain three identical symbols together.
20. R5C5 = sun. = requires matching symbols.
21. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
22. R6C3 = moon. Row 6 needs 3 suns and 3 moons.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S S M M S
S M M S S M
M S M S M S
M S S M S M
S M S M S M
S M M S M S
```

## 71 — Corner Lanterns — First Light

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Provide a visible pair or gap at the chapter’s main landmark, then let a crossing quota advance the solve.

**Starting grid**

```
. M . . . S
. M . . M .
. . . . S S
. S . . . .
S . M . M .
S . M M S .
```

**Links**

- R1C5 × R1C6
- R2C1 × R3C1
- R5C4 × R6C4
- R6C2 × R6C3

**Available chapter opening**

1. R6C2 = sun: pair in row 6, using R6C3, R6C4.
2. R5C2 = moon: gap in column 2, using R4C2, R6C2.
3. R5C6 = sun: quota in row 5, using R5C2, R5C3, R5C5.

**Complete hint walkthrough**

1. R1C5 = moon. × requires opposite symbols.
2. R2C6 = moon. Column 6 cannot contain three identical symbols together.
3. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
4. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
5. R1C3 = sun. Row 1 cannot contain three identical symbols together.
6. R1C4 = sun. Row 1 needs 3 suns and 3 moons.
7. R2C3 = sun. Row 2 needs 3 suns and 3 moons.
8. R2C4 = sun. Row 2 cannot contain three identical symbols together.
9. R3C1 = moon. × requires opposite symbols.
10. R3C2 = sun. Column 2 cannot contain three identical symbols together.
11. R3C3 = moon. Row 3 needs 3 suns and 3 moons.
12. R3C4 = moon. Row 3 cannot contain three identical symbols together.
13. R4C1 = moon. Column 1 cannot contain three identical symbols together.
14. R4C3 = sun. Column 3 cannot contain three identical symbols together.
15. R4C4 = moon. Row 4 cannot contain three identical symbols together.
16. R4C5 = sun. Column 5 needs 3 suns and 3 moons.
17. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
18. R5C2 = moon. Column 2 cannot contain three identical symbols together.
19. R5C4 = sun. × requires opposite symbols.
20. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
21. R6C2 = sun. × requires opposite symbols.
22. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S S M S
S M S S M M
M S M M S S
M S S M S M
S M M S M S
S S M M S M
```

## 72 — Corner Lanterns — Other Direction

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Begin in a column and require an anchored link before the next row deduction.

**Starting grid**

```
. . . S . S
S . M . . .
. . M M S M
. M . . S .
. S . S . .
. S . . . M
```

**Links**

- R1C5 = R2C5
- R2C4 × R2C5
- R3C1 × R4C1

**Available chapter opening**

1. R2C5 = moon: pair in column 5, using R3C5, R4C5.
2. R2C4 = sun: opposite in row 2, using R2C5.
3. R6C4 = moon: quota in column 4, using R1C4, R2C4, R5C4.

**Complete hint walkthrough**

1. R1C3 = sun. Column 3 cannot contain three identical symbols together.
2. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
3. R1C2 = moon. Row 1 cannot contain three identical symbols together.
4. R1C5 = moon. Row 1 cannot contain three identical symbols together.
5. R2C5 = moon. = requires matching symbols.
6. R2C4 = sun. × requires opposite symbols.
7. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
8. R3C2 = sun. Row 3 cannot contain three identical symbols together.
9. R2C2 = moon. Column 2 needs 3 suns and 3 moons.
10. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
11. R4C1 = moon. × requires opposite symbols.
12. R4C3 = sun. Row 4 cannot contain three identical symbols together.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C3 = moon. Row 5 cannot contain three identical symbols together.
16. R5C5 = moon. Column 5 cannot contain three identical symbols together.
17. R5C6 = moon. Column 6 needs 3 suns and 3 moons.
18. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
21. R6C4 = moon. Row 6 cannot contain three identical symbols together.
22. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S S M S
S M M S M S
S S M M S M
M M S M S S
S S M S M M
M S S M S M
```

## 73 — Corner Lanterns — Two Entrances

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Offer two independent valid openings that converge into a shared central count.

**Starting grid**

```
. M . . . .
. M . . M S
. S . . S .
. M . M . S
. . . . S .
M . M M . .
```

**Links**

- R2C3 × R2C4
- R3C4 × R3C5
- R5C3 = R6C3

**Available chapter opening**

1. R6C2 = sun: pair in row 6, using R6C3, R6C4.
2. R4C5 = moon: gap in column 5, using R3C5, R5C5.
3. R4C1 = sun: quota in row 4, using R4C2, R4C4, R4C5.

**Complete hint walkthrough**

1. R3C4 = moon. × requires opposite symbols.
2. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
3. R2C4 = sun. Column 4 cannot contain three identical symbols together.
4. R2C3 = moon. × requires opposite symbols.
5. R2C1 = sun. Row 2 cannot contain three identical symbols together.
6. R3C6 = moon. Column 6 cannot contain three identical symbols together.
7. R4C3 = sun. Row 4 cannot contain three identical symbols together.
8. R4C5 = moon. Column 5 cannot contain three identical symbols together.
9. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
10. R3C1 = moon. Column 1 cannot contain three identical symbols together.
11. R3C3 = sun. Row 3 needs 3 suns and 3 moons.
12. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
13. R5C3 = moon. = requires matching symbols.
14. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
15. R1C5 = moon. Row 1 cannot contain three identical symbols together.
16. R5C4 = sun. Column 4 cannot contain three identical symbols together.
17. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
18. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
19. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
20. R5C6 = moon. Row 5 cannot contain three identical symbols together.
21. R6C2 = sun. Row 6 cannot contain three identical symbols together.
22. R6C5 = sun. Row 6 cannot contain three identical symbols together.
23. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S S M M
S M M S M S
M S S M S M
S M S M M S
M S M S S M
M S M M S S
```

## 74 — Corner Lanterns — Bent Connection

**6×6 · 13 fixed · 5 links · 23 direct deductions**

**Plan brief:** Use a mixed-link elbow to carry a direct deduction between two separate clue clusters.

**Starting grid**

```
. M . . . S
S . . M . .
. . M S S .
. . . M . S
. . M . M .
. . . S M .
```

**Links**

- R1C3 × R1C4
- R1C5 × R2C5
- R2C1 × R2C2
- R2C4 = R2C5
- R3C5 × R3C6

**Available chapter opening**

1. R2C5 = moon: equal in row 2, using R2C4.
2. R1C5 = sun: opposite in column 5, using R2C5.
3. R1C4 = moon: pair in row 1, using R1C5, R1C6.

**Complete hint walkthrough**

1. R2C2 = moon. × requires opposite symbols.
2. R2C3 = sun. Row 2 cannot contain three identical symbols together.
3. R2C5 = moon. = requires matching symbols.
4. R1C5 = sun. × requires opposite symbols.
5. R1C4 = moon. Row 1 cannot contain three identical symbols together.
6. R1C3 = sun. × requires opposite symbols.
7. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
8. R2C6 = sun. Row 2 cannot contain three identical symbols together.
9. R3C2 = sun. Column 2 cannot contain three identical symbols together.
10. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
11. R3C6 = moon. × requires opposite symbols.
12. R4C3 = sun. Column 3 cannot contain three identical symbols together.
13. R4C5 = sun. Column 5 cannot contain three identical symbols together.
14. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
15. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C1 = sun. Column 1 cannot contain three identical symbols together.
17. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
18. R5C4 = sun. Row 5 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
21. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
22. R6C3 = moon. Row 6 cannot contain three identical symbols together.
23. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
S M S M M S
M S M S S M
M M S M S S
S S M S M M
S S M S M M
```

## 75 — Corner Lanterns — Quiet Checkpoint

**6×6 · 16 fixed · 3 links · 20 direct deductions · lighter checkpoint**

**Plan brief:** Increase anchors and shorten the longest dependency chain while reviewing the same chapter skills.

**Starting grid**

```
M . . S S .
. M S M S .
S . S . . .
. . M S S M
M . . . . S
. M . . . .
```

**Links**

- R3C3 × R3C4
- R4C4 = R5C4
- R6C5 × R6C6

**Available chapter opening**

1. R1C6 = moon: pair in row 1, using R1C4, R1C5.
2. R3C5 = moon: gap in column 5, using R2C5, R4C5.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R1C2 = sun. Row 1 cannot contain three identical symbols together.
3. R1C6 = moon. Row 1 cannot contain three identical symbols together.
4. R3C2 = moon. Row 3 cannot contain three identical symbols together.
5. R3C4 = moon. × requires opposite symbols.
6. R3C5 = moon. Column 5 cannot contain three identical symbols together.
7. R3C6 = sun. Row 3 cannot contain three identical symbols together.
8. R4C2 = sun. Column 2 cannot contain three identical symbols together.
9. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
10. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
11. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
12. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
13. R5C4 = sun. = requires matching symbols.
14. R5C3 = moon. Row 5 cannot contain three identical symbols together.
15. R5C5 = moon. Row 5 cannot contain three identical symbols together.
16. R6C1 = sun. Column 1 cannot contain three identical symbols together.
17. R6C3 = sun. Column 3 cannot contain three identical symbols together.
18. R6C4 = moon. Column 4 cannot contain three identical symbols together.
19. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
20. R6C6 = sun. × requires opposite symbols.

**Solution**

```
M S M S S M
S M S M S M
S M S M M S
M S M S S M
M S M S M S
S M S M M S
```

## 76 — Corner Lanterns — Separated Counts

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Distribute the useful quota across a full line; complete it only after a pair and a link have been resolved.

**Starting grid**

```
. M M . M .
. M . S S .
. . . . S .
. . S . . .
S S . . . .
. S S . M .
```

**Links**

- R1C1 = R2C1
- R2C6 = R3C6
- R3C4 × R3C5
- R5C3 × R6C3

**Available chapter opening**

1. R1C1 = sun: pair in row 1, using R1C2, R1C3.
2. R2C1 = sun: equal in column 1, using R1C1.
3. R2C6 = moon: quota in row 2, using R2C1, R2C4, R2C5.

**Complete hint walkthrough**

1. R1C1 = sun. Row 1 cannot contain three identical symbols together.
2. R1C4 = sun. Row 1 cannot contain three identical symbols together.
3. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
4. R2C1 = sun. = requires matching symbols.
5. R2C3 = moon. Row 2 cannot contain three identical symbols together.
6. R2C6 = moon. Row 2 cannot contain three identical symbols together.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C2 = sun. Column 2 cannot contain three identical symbols together.
9. R3C3 = sun. Column 3 cannot contain three identical symbols together.
10. R3C4 = moon. × requires opposite symbols.
11. R3C6 = moon. = requires matching symbols.
12. R4C1 = moon. Column 1 needs 3 suns and 3 moons.
13. R4C2 = moon. Column 2 cannot contain three identical symbols together.
14. R4C5 = moon. Column 5 cannot contain three identical symbols together.
15. R4C4 = sun. Row 4 needs 3 suns and 3 moons.
16. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
17. R5C3 = moon. × requires opposite symbols.
18. R5C4 = moon. Column 4 needs 3 suns and 3 moons.
19. R5C5 = sun. Row 5 cannot contain three identical symbols together.
20. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C1 = moon. Row 6 cannot contain three identical symbols together.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.
23. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M M S M S
S M M S S M
M S S M S M
M M S S M S
S S M M S M
M S S M M S
```

## 77 — Corner Lanterns — Interior Window

**6×6 · 13 fixed · 5 links · 23 direct deductions**

**Plan brief:** Open an interior gap from an indirect endpoint, then use its result in a perpendicular line.

**Starting grid**

```
. . . . S M
S M . S M .
. S . . S .
. . . M . .
. M . S . .
. M . . . S
```

**Links**

- R1C3 = R2C3
- R3C5 × R3C6
- R4C3 × R4C4
- R5C4 = R5C5
- R6C4 = R6C5

**Available chapter opening**

1. R5C5 = sun: equal in row 5, using R5C4.
2. R4C5 = moon: gap in column 5, using R3C5, R5C5.
3. R4C3 = sun: pair in row 4, using R4C4, R4C5.

**Complete hint walkthrough**

1. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
2. R3C6 = moon. × requires opposite symbols.
3. R2C6 = sun. Column 6 cannot contain three identical symbols together.
4. R2C3 = moon. Row 2 needs 3 suns and 3 moons.
5. R1C3 = moon. = requires matching symbols.
6. R3C3 = sun. Column 3 cannot contain three identical symbols together.
7. R3C1 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = moon. Row 3 cannot contain three identical symbols together.
9. R4C2 = sun. Column 2 cannot contain three identical symbols together.
10. R4C3 = sun. × requires opposite symbols.
11. R4C1 = moon. Row 4 cannot contain three identical symbols together.
12. R5C1 = sun. Column 1 cannot contain three identical symbols together.
13. R5C3 = moon. Column 3 cannot contain three identical symbols together.
14. R5C5 = sun. = requires matching symbols.
15. R4C5 = moon. Column 5 cannot contain three identical symbols together.
16. R4C6 = sun. Row 4 cannot contain three identical symbols together.
17. R5C6 = moon. Row 5 cannot contain three identical symbols together.
18. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
19. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
20. R6C4 = moon. = requires matching symbols.
21. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
22. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
23. R6C1 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S S M
S M M S M S
M S S M S M
M S S M M S
S M M S S M
S M S M M S
```

## 78 — Corner Lanterns — Backward Connection

**6×6 · 13 fixed · 3 links · 23 direct deductions**

**Plan brief:** Establish a link endpoint from a count and use it to propagate back toward an unsolved edge.

**Starting grid**

```
. . . . . .
. S M S . S
. M . . M .
S . S . S .
. S M . . .
. S . . . S
```

**Links**

- R1C4 = R1C5
- R1C5 × R2C5
- R3C1 = R4C1

**Available chapter opening**

1. R2C5 = moon: quota in row 2, using R2C2, R2C4, R2C6.
2. R1C5 = sun: opposite in column 5, using R2C5.
3. R1C4 = sun: equal in row 1, using R1C5.

**Complete hint walkthrough**

1. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
2. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
3. R2C5 = moon. Row 2 cannot contain three identical symbols together.
4. R1C5 = sun. × requires opposite symbols.
5. R1C4 = sun. = requires matching symbols.
6. R1C3 = moon. Row 1 cannot contain three identical symbols together.
7. R1C1 = sun. Row 1 cannot contain three identical symbols together.
8. R1C6 = moon. Row 1 cannot contain three identical symbols together.
9. R3C1 = sun. = requires matching symbols.
10. R3C3 = sun. Column 3 cannot contain three identical symbols together.
11. R3C4 = moon. Column 4 cannot contain three identical symbols together.
12. R3C6 = sun. Row 3 cannot contain three identical symbols together.
13. R4C2 = moon. Row 4 cannot contain three identical symbols together.
14. R4C4 = moon. Row 4 cannot contain three identical symbols together.
15. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C1 = moon. Column 1 cannot contain three identical symbols together.
17. R5C4 = sun. Column 4 cannot contain three identical symbols together.
18. R5C6 = moon. Column 6 needs 3 suns and 3 moons.
19. R5C5 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.
23. R6C5 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S S M
M S M S M S
S M S M M S
S M S M S M
M S M S S M
M S S M M S
```

## 79 — Corner Lanterns — Meeting Proofs

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Combine two short independent proof routes at the center before releasing a direct cascade.

**Starting grid**

```
. M . . . .
S . . . . M
. S . S . S
. . . . . S
. S S M . .
M . . . S S
```

**Links**

- R2C3 × R3C3
- R3C2 × R3C3
- R4C1 × R5C1
- R4C5 × R4C6

**Available chapter opening**

1. R5C1 = moon: pair in row 5, using R5C2, R5C3.
2. R5C6 = moon: quota in column 6, using R3C6, R4C6, R6C6.
3. R5C5 = sun: gap in row 5, using R5C4, R5C6.
4. R4C5 = moon: pair in column 5, using R5C5, R6C5.

**Complete hint walkthrough**

1. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
2. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
3. R3C3 = moon. × requires opposite symbols.
4. R2C3 = sun. × requires opposite symbols.
5. R2C2 = moon. Row 2 cannot contain three identical symbols together.
6. R3C5 = moon. Row 3 cannot contain three identical symbols together.
7. R4C2 = moon. Column 2 cannot contain three identical symbols together.
8. R4C5 = moon. × requires opposite symbols.
9. R2C5 = sun. Column 5 cannot contain three identical symbols together.
10. R2C4 = moon. Row 2 cannot contain three identical symbols together.
11. R5C1 = moon. Row 5 cannot contain three identical symbols together.
12. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
13. R4C1 = sun. × requires opposite symbols.
14. R5C5 = sun. Column 5 cannot contain three identical symbols together.
15. R1C5 = moon. Column 5 needs 3 suns and 3 moons.
16. R1C3 = sun. Row 1 needs 3 suns and 3 moons.
17. R1C4 = sun. Row 1 cannot contain three identical symbols together.
18. R4C3 = moon. Column 3 needs 3 suns and 3 moons.
19. R4C4 = sun. Row 4 cannot contain three identical symbols together.
20. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
22. R6C3 = moon. Row 6 needs 3 suns and 3 moons.
23. R6C4 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M S S M M
S M S M S M
M S M S M S
S M M S M S
M S S M S M
M S M M S S
```

## 80 — Corner Lanterns — Chapter Harmony

**6×6 · 13 fixed · 4 links · 23 direct deductions**

**Plan brief:** Review every technique from the chapter with several fair entry moves and a clear final balance.

**Starting grid**

```
M . S . S .
. . M . S .
. M . S M S
M . . . M .
. . . . . .
S S . . . .
```

**Links**

- R2C6 × R3C6
- R4C3 × R5C3
- R5C4 = R5C5
- R5C5 × R5C6

**Available chapter opening**

1. R5C5 = sun: pair in column 5, using R3C5, R4C5.
2. R5C4 = sun: equal in row 5, using R5C5.
3. R4C4 = moon: gap in column 4, using R3C4, R5C4.
4. R4C6 = sun: quota in row 4, using R4C1, R4C4, R4C5.

**Complete hint walkthrough**

1. R1C4 = moon. Row 1 cannot contain three identical symbols together.
2. R2C6 = moon. × requires opposite symbols.
3. R5C5 = sun. Column 5 cannot contain three identical symbols together.
4. R5C4 = sun. = requires matching symbols.
5. R4C4 = moon. Column 4 cannot contain three identical symbols together.
6. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
7. R4C3 = sun. Row 4 cannot contain three identical symbols together.
8. R4C6 = sun. Row 4 cannot contain three identical symbols together.
9. R5C2 = moon. Column 2 cannot contain three identical symbols together.
10. R5C3 = moon. × requires opposite symbols.
11. R5C1 = sun. Row 5 cannot contain three identical symbols together.
12. R5C6 = moon. × requires opposite symbols.
13. R6C3 = moon. Row 6 cannot contain three identical symbols together.
14. R3C3 = sun. Column 3 needs 3 suns and 3 moons.
15. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
16. R2C1 = sun. Column 1 cannot contain three identical symbols together.
17. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
18. R6C4 = sun. Row 6 cannot contain three identical symbols together.
19. R2C4 = moon. Column 4 needs 3 suns and 3 moons.
20. R2C2 = sun. Row 2 cannot contain three identical symbols together.
21. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
22. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
23. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
S S M M S M
M M S S M S
M S S M M S
S M M S S M
S S M S M M
```

## 81 — Paired Bridges — Anchored Thread

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Start a short mixed-link path at a given and let its endpoint create an ordinary pair.

**Starting grid**

```
S M S . M M
. M . . . .
. . M . M .
. S . . . .
. M . S . .
. S M M . .
```

**Links**

- R2C1 × R2C2
- R4C1 × R5C1
- R5C1 = R5C2

**Available chapter opening**

1. R5C1 = moon: equal in row 5, using R5C2.
2. R4C1 = sun: opposite in column 1, using R5C1.
3. R4C3 = moon: pair in row 4, using R4C1, R4C2.

**Complete hint walkthrough**

1. R1C4 = sun. Row 1 cannot contain three identical symbols together.
2. R2C1 = sun. × requires opposite symbols.
3. R2C5 = sun. Column 5 cannot contain three identical symbols together.
4. R3C1 = moon. Column 1 cannot contain three identical symbols together.
5. R3C2 = sun. Row 3 cannot contain three identical symbols together.
6. R3C4 = sun. Row 3 cannot contain three identical symbols together.
7. R2C4 = moon. Column 4 cannot contain three identical symbols together.
8. R2C3 = sun. Row 2 cannot contain three identical symbols together.
9. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
10. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
11. R4C4 = moon. Column 4 cannot contain three identical symbols together.
12. R5C1 = moon. = requires matching symbols.
13. R4C1 = sun. × requires opposite symbols.
14. R4C3 = moon. Row 4 cannot contain three identical symbols together.
15. R4C5 = sun. Row 4 cannot contain three identical symbols together.
16. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
17. R5C3 = sun. Row 5 cannot contain three identical symbols together.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C5 = sun. Row 6 cannot contain three identical symbols together.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S S M M
S M S M S M
M S M S M S
S S M M S M
M M S S M S
M S M M S S
```

## 82 — Paired Bridges — Upright Thread

**6×6 · 14 fixed · 4 links · 22 direct deductions**

**Plan brief:** Orient the path mainly vertically; make a row quota determine its final endpoint.

**Starting grid**

```
. M . S . S
. M M . M .
M . . . . .
S . . S S .
M . S M . .
. S . . . .
```

**Links**

- R1C1 = R2C1
- R2C1 × R3C1
- R4C5 × R5C5
- R5C1 = R6C1

**Available chapter opening**

1. R2C1 = sun: opposite in column 1, using R3C1.
2. R1C1 = sun: equal in column 1, using R2C1.
3. R1C5 = moon: quota in row 1, using R1C1, R1C4, R1C6.

**Complete hint walkthrough**

1. R1C5 = moon. Row 1 cannot contain three identical symbols together.
2. R2C1 = sun. × requires opposite symbols.
3. R1C1 = sun. = requires matching symbols.
4. R1C3 = moon. Row 1 needs 3 suns and 3 moons.
5. R2C4 = sun. Row 2 cannot contain three identical symbols together.
6. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C2 = sun. Column 2 cannot contain three identical symbols together.
8. R3C3 = sun. Column 3 cannot contain three identical symbols together.
9. R3C4 = moon. Row 3 cannot contain three identical symbols together.
10. R3C5 = sun. Column 5 cannot contain three identical symbols together.
11. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
12. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
13. R4C3 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = moon. Row 4 cannot contain three identical symbols together.
15. R5C2 = sun. Column 2 needs 3 suns and 3 moons.
16. R5C5 = moon. × requires opposite symbols.
17. R5C6 = sun. Row 5 cannot contain three identical symbols together.
18. R6C1 = moon. = requires matching symbols.
19. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
20. R6C4 = moon. Row 6 cannot contain three identical symbols together.
21. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
22. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S M S
S M M S M S
M S S M S M
S M M S S M
M S S M M S
M S S M S M
```

## 83 — Paired Bridges — Turning Thread

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Use a single elbow in the path; explain each symbol transfer without skipping the corner.

**Starting grid**

```
. . . . S M
. S S . S .
. . S M . .
. . . . M .
M . . . . .
. . S M . S
```

**Links**

- R3C2 = R3C3
- R3C2 × R4C2
- R4C2 = R4C3
- R5C1 × R5C2

**Available chapter opening**

1. R3C2 = sun: equal in row 3, using R3C3.
2. R4C2 = moon: opposite in column 2, using R3C2.
3. R4C3 = moon: equal in row 4, using R4C2.

**Complete hint walkthrough**

1. R1C3 = moon. Column 3 cannot contain three identical symbols together.
2. R2C1 = moon. Row 2 cannot contain three identical symbols together.
3. R2C4 = moon. Row 2 cannot contain three identical symbols together.
4. R1C4 = sun. Column 4 cannot contain three identical symbols together.
5. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
6. R3C2 = sun. = requires matching symbols.
7. R1C2 = moon. Column 2 cannot contain three identical symbols together.
8. R1C1 = sun. Row 1 cannot contain three identical symbols together.
9. R3C1 = moon. Row 3 cannot contain three identical symbols together.
10. R3C5 = moon. Column 5 cannot contain three identical symbols together.
11. R3C6 = sun. Row 3 cannot contain three identical symbols together.
12. R4C1 = sun. Column 1 cannot contain three identical symbols together.
13. R4C2 = moon. × requires opposite symbols.
14. R4C3 = moon. = requires matching symbols.
15. R4C4 = sun. Row 4 cannot contain three identical symbols together.
16. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
17. R5C2 = sun. × requires opposite symbols.
18. R5C3 = moon. Column 3 needs 3 suns and 3 moons.
19. R5C4 = sun. Column 4 needs 3 suns and 3 moons.
20. R5C5 = sun. Column 5 cannot contain three identical symbols together.
21. R5C6 = moon. Row 5 cannot contain three identical symbols together.
22. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
23. R6C2 = moon. Row 6 cannot contain three identical symbols together.
24. R6C5 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M M S S M
M S S M S M
M S S M M S
S M M S M S
M S M S S M
S M S M M S
```

## 84 — Paired Bridges — Two Threads

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Give two separately anchored paths that contribute complementary symbols to one line.

**Starting grid**

```
. S . . . .
M . S . . .
. S . . . .
S . S M . M
. . . M S .
. M M . . .
```

**Links**

- R3C1 = R3C2
- R4C1 × R5C1
- R5C5 × R6C5

**Available chapter opening**

1. R3C1 = sun: equal in row 3, using R3C2.
2. R6C5 = moon: opposite in column 5, using R5C5.
3. R6C4 = sun: quota in row 6, using R6C2, R6C3, R6C5.

**Complete hint walkthrough**

1. R2C2 = moon. Column 2 cannot contain three identical symbols together.
2. R3C1 = sun. = requires matching symbols.
3. R3C3 = moon. Row 3 cannot contain three identical symbols together.
4. R3C4 = sun. Column 4 cannot contain three identical symbols together.
5. R3C5 = moon. Row 3 needs 3 suns and 3 moons.
6. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
7. R2C6 = sun. Column 6 cannot contain three identical symbols together.
8. R4C2 = moon. Row 4 cannot contain three identical symbols together.
9. R4C5 = sun. Row 4 cannot contain three identical symbols together.
10. R5C1 = moon. × requires opposite symbols.
11. R5C2 = sun. Column 2 cannot contain three identical symbols together.
12. R5C6 = sun. Column 6 cannot contain three identical symbols together.
13. R5C3 = moon. Row 5 needs 3 suns and 3 moons.
14. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
15. R1C1 = moon. Row 1 cannot contain three identical symbols together.
16. R1C4 = moon. Row 1 cannot contain three identical symbols together.
17. R2C4 = sun. Column 4 needs 3 suns and 3 moons.
18. R2C5 = moon. Row 2 cannot contain three identical symbols together.
19. R1C5 = sun. Column 5 cannot contain three identical symbols together.
20. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
21. R6C1 = sun. Row 6 cannot contain three identical symbols together.
22. R6C4 = sun. Row 6 cannot contain three identical symbols together.
23. R6C5 = moon. × requires opposite symbols.
24. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S S M S M
M M S S M S
S S M S M M
S M S M S M
M S M M S S
S M M S M S
```

## 85 — Paired Bridges — Short Thread

**6×6 · 16 fixed · 4 links · 20 direct deductions · lighter checkpoint**

**Plan brief:** Use shorter paths and extra anchors for a mid-chapter recovery.

**Starting grid**

```
M . . . . .
. . M . M M
S . M . S .
. . . . M S
. S M . S .
. M S M . M
```

**Links**

- R4C2 × R5C2
- R4C3 = R4C4
- R4C4 × R5C4
- R5C3 = R5C4

**Available chapter opening**

1. R5C4 = moon: equal in row 5, using R5C3.
2. R4C4 = sun: opposite in column 4, using R5C4.

**Complete hint walkthrough**

1. R1C3 = sun. Column 3 cannot contain three identical symbols together.
2. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
3. R2C2 = sun. Row 2 needs 3 suns and 3 moons.
4. R2C4 = sun. Row 2 cannot contain three identical symbols together.
5. R4C1 = moon. Column 1 cannot contain three identical symbols together.
6. R4C2 = moon. × requires opposite symbols.
7. R4C3 = sun. Row 4 cannot contain three identical symbols together.
8. R4C4 = sun. = requires matching symbols.
9. R3C4 = moon. Column 4 cannot contain three identical symbols together.
10. R3C2 = sun. Row 3 cannot contain three identical symbols together.
11. R1C2 = moon. Column 2 cannot contain three identical symbols together.
12. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
13. R1C6 = sun. Column 6 cannot contain three identical symbols together.
14. R5C4 = moon. = requires matching symbols.
15. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
16. R1C5 = moon. Row 1 cannot contain three identical symbols together.
17. R5C6 = sun. Column 6 needs 3 suns and 3 moons.
18. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C1 = sun. Row 6 needs 3 suns and 3 moons.
20. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S S M S
S S M S M M
S S M M S M
M M S S M S
M S M M S S
S M S M S M
```

## 86 — Paired Bridges — Thread and Window

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Make a path endpoint establish a gap deduction outside the linked group.

**Starting grid**

```
. . . . S .
. . M M S M
. . . S . .
S . . . . .
. . . M . .
. S S M M .
```

**Links**

- R1C4 = R1C5
- R4C2 × R5C2
- R4C3 × R5C3
- R5C3 = R5C4

**Available chapter opening**

1. R5C3 = moon: equal in row 5, using R5C4.
2. R4C3 = sun: opposite in column 3, using R5C3.
3. R4C2 = moon: gap in row 4, using R4C1, R4C3.

**Complete hint walkthrough**

1. R1C4 = sun. = requires matching symbols.
2. R1C3 = moon. Row 1 cannot contain three identical symbols together.
3. R1C6 = moon. Row 1 cannot contain three identical symbols together.
4. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
5. R2C2 = sun. Row 2 cannot contain three identical symbols together.
6. R3C1 = moon. Column 1 cannot contain three identical symbols together.
7. R3C3 = sun. Column 3 cannot contain three identical symbols together.
8. R3C2 = moon. Row 3 cannot contain three identical symbols together.
9. R3C5 = moon. Row 3 cannot contain three identical symbols together.
10. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
11. R4C4 = sun. Column 4 cannot contain three identical symbols together.
12. R5C3 = moon. = requires matching symbols.
13. R4C3 = sun. × requires opposite symbols.
14. R4C2 = moon. Row 4 cannot contain three identical symbols together.
15. R4C5 = moon. Row 4 cannot contain three identical symbols together.
16. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
17. R5C2 = sun. × requires opposite symbols.
18. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
19. R1C1 = sun. Row 1 cannot contain three identical symbols together.
20. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R5C5 = sun. Row 5 cannot contain three identical symbols together.
22. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
23. R6C1 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M M S S M
S S M M S M
M M S S M S
S M S S M M
M S M M S S
M S S M M S
```

## 87 — Paired Bridges — Backward Thread

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Determine the unanchored end from a crossing quota and carry its value backward along the path.

**Starting grid**

```
. . . . M S
. . . . . .
. S S . . .
. . . S M S
S . S . M S
. . M . . .
```

**Links**

- R2C3 × R3C3
- R5C2 × R6C2
- R6C1 = R6C2

**Available chapter opening**

1. R5C2 = moon: quota in row 5, using R5C1, R5C3, R5C6.
2. R6C2 = sun: opposite in column 2, using R5C2.
3. R6C1 = sun: equal in row 6, using R6C2.

**Complete hint walkthrough**

1. R2C3 = moon. × requires opposite symbols.
2. R2C5 = sun. Column 5 needs 3 suns and 3 moons.
3. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
4. R3C1 = moon. Row 3 cannot contain three identical symbols together.
5. R3C4 = moon. Row 3 cannot contain three identical symbols together.
6. R3C5 = sun. Column 5 cannot contain three identical symbols together.
7. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
8. R4C3 = moon. Column 3 cannot contain three identical symbols together.
9. R1C3 = sun. Column 3 needs 3 suns and 3 moons.
10. R5C2 = moon. Row 5 cannot contain three identical symbols together.
11. R5C4 = moon. Row 5 needs 3 suns and 3 moons.
12. R6C2 = sun. × requires opposite symbols.
13. R6C1 = sun. = requires matching symbols.
14. R4C1 = moon. Column 1 cannot contain three identical symbols together.
15. R2C1 = sun. Column 1 cannot contain three identical symbols together.
16. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
17. R4C2 = sun. Row 4 cannot contain three identical symbols together.
18. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
19. R1C4 = sun. Row 1 needs 3 suns and 3 moons.
20. R2C2 = moon. Column 2 cannot contain three identical symbols together.
21. R2C4 = sun. Row 2 cannot contain three identical symbols together.
22. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
23. R6C5 = sun. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S S M S
S M M S S M
M S S M S M
M S M S M S
S M S M M S
S S M M S M
```

## 88 — Paired Bridges — Interrupted Thread

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Separate two short paths with an unlinked cell; require a direct rule to cross that gap.

**Starting grid**

```
. . . . S .
. M . . . M
M . . . S .
S . . . . .
M M . . . .
M . M M . S
```

**Links**

- R1C2 × R1C3
- R2C4 × R2C5
- R2C4 × R3C4
- R3C1 = R3C2

**Available chapter opening**

1. R3C2 = moon: equal in row 3, using R3C1.
2. R1C2 = sun: pair in column 2, using R2C2, R3C2.
3. R1C3 = moon: opposite in row 1, using R1C2.

**Complete hint walkthrough**

1. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
2. R2C1 = sun. Column 1 needs 3 suns and 3 moons.
3. R2C5 = moon. Column 5 cannot contain three identical symbols together.
4. R2C3 = sun. Row 2 needs 3 suns and 3 moons.
5. R2C4 = sun. × requires opposite symbols.
6. R3C2 = moon. = requires matching symbols.
7. R1C2 = sun. Column 2 cannot contain three identical symbols together.
8. R1C3 = moon. × requires opposite symbols.
9. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
10. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
11. R3C3 = sun. Row 3 cannot contain three identical symbols together.
12. R3C4 = moon. × requires opposite symbols.
13. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
14. R4C2 = sun. Column 2 cannot contain three identical symbols together.
15. R4C3 = moon. Row 4 cannot contain three identical symbols together.
16. R4C4 = sun. Column 4 needs 3 suns and 3 moons.
17. R4C5 = moon. Row 4 needs 3 suns and 3 moons.
18. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
19. R5C3 = sun. Row 5 cannot contain three identical symbols together.
20. R5C4 = sun. Column 4 needs 3 suns and 3 moons.
21. R5C5 = moon. Row 5 cannot contain three identical symbols together.
22. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
23. R6C2 = sun. Row 6 cannot contain three identical symbols together.
24. R6C5 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M M S M
S M S S M M
M M S M S S
S S M S M M
M M S S M S
M S M M S S
```

## 89 — Paired Bridges — Meeting Threads

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Let the two path endpoints fill the last useful quota slots before a final direct cascade.

**Starting grid**

```
. M M . . .
. . S S . .
M . . M . S
. S S . M .
. . . . . .
. S . . . S
```

**Links**

- R1C4 = R1C5
- R2C3 × R3C3
- R6C2 = R6C3
- R6C5 × R6C6

**Available chapter opening**

1. R6C3 = sun: equal in row 6, using R6C2.
2. R3C3 = moon: opposite in column 3, using R2C3.
3. R3C2 = sun: quota in row 3, using R3C1, R3C3, R3C4.
4. R2C2 = moon: pair in column 2, using R3C2, R4C2.

**Complete hint walkthrough**

1. R1C1 = sun. Row 1 cannot contain three identical symbols together.
2. R1C4 = sun. Row 1 cannot contain three identical symbols together.
3. R1C5 = sun. = requires matching symbols.
4. R1C6 = moon. Row 1 cannot contain three identical symbols together.
5. R2C2 = moon. Row 2 cannot contain three identical symbols together.
6. R2C5 = moon. Row 2 cannot contain three identical symbols together.
7. R3C2 = sun. Column 2 cannot contain three identical symbols together.
8. R3C3 = moon. × requires opposite symbols.
9. R3C5 = sun. Row 3 cannot contain three identical symbols together.
10. R4C1 = moon. Row 4 cannot contain three identical symbols together.
11. R2C1 = sun. Column 1 cannot contain three identical symbols together.
12. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
13. R4C4 = moon. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 cannot contain three identical symbols together.
15. R5C1 = sun. Column 1 cannot contain three identical symbols together.
16. R5C2 = moon. Column 2 cannot contain three identical symbols together.
17. R5C4 = sun. Column 4 cannot contain three identical symbols together.
18. R5C6 = moon. Column 6 cannot contain three identical symbols together.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C3 = sun. = requires matching symbols.
21. R5C3 = moon. Column 3 cannot contain three identical symbols together.
22. R5C5 = sun. Row 5 needs 3 suns and 3 moons.
23. R6C4 = moon. Row 6 cannot contain three identical symbols together.
24. R6C5 = moon. × requires opposite symbols.

**Solution**

```
S M M S S M
S M S S M M
M S M M S S
M S S M M S
S M M S S M
M S S M M S
```

## 90 — Paired Bridges — Thread Review

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Combine a bent path, a backward transfer, and an unlinked bridge; keep every path locally readable.

**Starting grid**

```
. M . M . .
. . . . . S
. . . S M .
S . . S M .
M . . M . .
. M . . . M
```

**Links**

- R2C6 × R3C6
- R4C3 × R5C3
- R5C3 = R5C4

**Available chapter opening**

1. R5C3 = moon: equal in row 5, using R5C4.
2. R4C3 = sun: opposite in column 3, using R5C3.
3. R4C2 = moon: pair in row 4, using R4C3, R4C4.
4. R2C2 = sun: quota in column 2, using R1C2, R4C2, R6C2.

**Complete hint walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R2C4 = moon. Column 4 cannot contain three identical symbols together.
3. R2C5 = sun. Column 5 cannot contain three identical symbols together.
4. R3C6 = moon. × requires opposite symbols.
5. R5C3 = moon. = requires matching symbols.
6. R4C3 = sun. × requires opposite symbols.
7. R4C2 = moon. Row 4 cannot contain three identical symbols together.
8. R2C2 = sun. Column 2 needs 3 suns and 3 moons.
9. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
10. R2C3 = moon. Row 2 needs 3 suns and 3 moons.
11. R3C2 = sun. Column 2 needs 3 suns and 3 moons.
12. R3C3 = moon. Row 3 cannot contain three identical symbols together.
13. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
14. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
15. R1C6 = sun. Column 6 needs 3 suns and 3 moons.
16. R5C2 = sun. Row 5 cannot contain three identical symbols together.
17. R5C5 = sun. Row 5 cannot contain three identical symbols together.
18. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
20. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
21. R6C5 = moon. Row 6 cannot contain three identical symbols together.
22. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
23. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
24. R6C1 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
M S M M S S
S S M S M M
S M S S M M
M S M M S S
S M S S M M
```

## 91 — Evening Review — First Light

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Provide a visible pair or gap at the chapter’s main landmark, then let a crossing quota advance the solve.

**Starting grid**

```
. . . M . .
S . M M . M
S . . . . M
. . M M . .
M M . . . .
. . . S S M
```

**Links**

- R2C1 = R2C2
- R3C2 × R3C3
- R3C2 × R4C2

**Available chapter opening**

1. R6C3 = moon: pair in row 6, using R6C4, R6C5.
2. R3C3 = sun: quota in column 3, using R2C3, R4C3, R6C3.
3. R3C2 = moon: gap in row 3, using R3C1, R3C3.

**Complete hint walkthrough**

1. R1C1 = moon. Column 1 cannot contain three identical symbols together.
2. R1C6 = sun. Column 6 cannot contain three identical symbols together.
3. R2C2 = sun. = requires matching symbols.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R3C3 = sun. Column 3 cannot contain three identical symbols together.
6. R3C2 = moon. × requires opposite symbols.
7. R3C4 = sun. Column 4 cannot contain three identical symbols together.
8. R3C5 = moon. Row 3 cannot contain three identical symbols together.
9. R4C1 = moon. Column 1 cannot contain three identical symbols together.
10. R4C2 = sun. × requires opposite symbols.
11. R4C5 = sun. Row 4 cannot contain three identical symbols together.
12. R1C5 = moon. Column 5 needs 3 suns and 3 moons.
13. R1C2 = sun. Row 1 needs 3 suns and 3 moons.
14. R1C3 = sun. Row 1 cannot contain three identical symbols together.
15. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
16. R5C3 = sun. Row 5 cannot contain three identical symbols together.
17. R5C4 = sun. Column 4 needs 3 suns and 3 moons.
18. R5C5 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Column 1 cannot contain three identical symbols together.
21. R6C2 = moon. Row 6 needs 3 suns and 3 moons.
22. R6C3 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S S M M S
S S M M S M
S M S S M M
M S M M S S
M M S S M S
S M M S S M
```

## 92 — Evening Review — Other Direction

**6×6 · 14 fixed · 5 links · 22 direct deductions**

**Plan brief:** Begin in a column and require an anchored link before the next row deduction.

**Starting grid**

```
. S . . . .
M S . M . S
. M S . M .
. . . . . .
. M S . M S
S . M . . .
```

**Links**

- R2C4 × R3C4
- R3C6 × R4C6
- R4C3 = R4C4
- R4C5 = R4C6
- R5C1 = R5C2

**Available chapter opening**

1. R4C5 = sun: gap in column 5, using R3C5, R5C5.
2. R4C6 = sun: equal in row 4, using R4C5.
3. R3C6 = moon: quota in column 6, using R2C6, R4C6, R5C6.

**Complete hint walkthrough**

1. R3C4 = sun. × requires opposite symbols.
2. R4C2 = sun. Column 2 cannot contain three identical symbols together.
3. R4C3 = moon. Column 3 cannot contain three identical symbols together.
4. R4C4 = moon. = requires matching symbols.
5. R4C5 = sun. Row 4 cannot contain three identical symbols together.
6. R4C6 = sun. = requires matching symbols.
7. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
8. R3C6 = moon. × requires opposite symbols.
9. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
10. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
11. R5C1 = moon. = requires matching symbols.
12. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
13. R1C3 = moon. Row 1 cannot contain three identical symbols together.
14. R2C3 = sun. Column 3 needs 3 suns and 3 moons.
15. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
16. R1C5 = sun. Column 5 cannot contain three identical symbols together.
17. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
18. R5C4 = sun. Row 5 needs 3 suns and 3 moons.
19. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
20. R6C4 = sun. Row 6 cannot contain three identical symbols together.
21. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
22. R6C6 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M M S M
M S S M M S
S M S S M M
M S M M S S
M M S S M S
S M M S S M
```

## 93 — Evening Review — Two Entrances

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Offer two independent valid openings that converge into a shared central count.

**Starting grid**

```
S . . M . .
. . . . . .
S M . . . .
. . . M M S
S M M . . S
. . . . . M
```

**Links**

- R2C5 = R3C5
- R3C5 × R3C6
- R6C4 × R6C5

**Available chapter opening**

1. R5C4 = sun: pair in row 5, using R5C2, R5C3.
2. R4C1 = moon: gap in column 1, using R3C1, R5C1.
3. R4C2 = sun: quota in row 4, using R4C1, R4C4, R4C5.

**Complete hint walkthrough**

1. R2C1 = moon. Column 1 cannot contain three identical symbols together.
2. R3C6 = moon. Column 6 cannot contain three identical symbols together.
3. R3C5 = sun. × requires opposite symbols.
4. R2C5 = sun. = requires matching symbols.
5. R1C5 = moon. Column 5 cannot contain three identical symbols together.
6. R1C3 = sun. Row 1 cannot contain three identical symbols together.
7. R1C2 = moon. Row 1 cannot contain three identical symbols together.
8. R1C6 = sun. Row 1 cannot contain three identical symbols together.
9. R2C2 = sun. Column 2 cannot contain three identical symbols together.
10. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
11. R4C1 = moon. Column 1 cannot contain three identical symbols together.
12. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
13. R4C3 = sun. Row 4 cannot contain three identical symbols together.
14. R5C4 = sun. Row 5 cannot contain three identical symbols together.
15. R5C5 = moon. Row 5 cannot contain three identical symbols together.
16. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
17. R6C2 = sun. Column 2 needs 3 suns and 3 moons.
18. R6C5 = sun. Column 5 cannot contain three identical symbols together.
19. R6C4 = moon. × requires opposite symbols.
20. R2C4 = sun. Column 4 needs 3 suns and 3 moons.
21. R2C3 = moon. Row 2 cannot contain three identical symbols together.
22. R3C4 = sun. Column 4 needs 3 suns and 3 moons.
23. R3C3 = moon. Row 3 cannot contain three identical symbols together.
24. R6C3 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S M M S
M S M S S M
S M M S S M
M S S M M S
S M M S M S
M S S M S M
```

## 94 — Evening Review — Bent Connection

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Use a mixed-link elbow to carry a direct deduction between two separate clue clusters.

**Starting grid**

```
. . S . . S
. . M . . .
. . S . M M
. M . S . .
. S . . . M
. . M . S .
```

**Links**

- R1C4 × R1C5
- R2C5 × R2C6
- R5C1 = R5C2
- R5C1 × R6C1

**Available chapter opening**

1. R5C1 = sun: equal in row 5, using R5C2.
2. R6C1 = moon: opposite in column 1, using R5C1.
3. R6C2 = sun: gap in row 6, using R6C1, R6C3.

**Complete hint walkthrough**

1. R3C4 = sun. Row 3 cannot contain three identical symbols together.
2. R2C4 = moon. Column 4 cannot contain three identical symbols together.
3. R2C2 = sun. Row 2 cannot contain three identical symbols together.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R2C6 = moon. × requires opposite symbols.
6. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C2 = moon. Row 3 cannot contain three identical symbols together.
8. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
9. R1C1 = moon. Column 1 cannot contain three identical symbols together.
10. R4C1 = moon. Column 1 cannot contain three identical symbols together.
11. R4C3 = sun. Row 4 cannot contain three identical symbols together.
12. R4C5 = moon. Row 4 cannot contain three identical symbols together.
13. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
14. R5C1 = sun. = requires matching symbols.
15. R5C3 = moon. Row 5 cannot contain three identical symbols together.
16. R5C4 = moon. Column 4 cannot contain three identical symbols together.
17. R5C5 = sun. Row 5 cannot contain three identical symbols together.
18. R1C5 = moon. Column 5 needs 3 suns and 3 moons.
19. R1C4 = sun. × requires opposite symbols.
20. R1C2 = moon. Row 1 cannot contain three identical symbols together.
21. R6C1 = moon. × requires opposite symbols.
22. R6C2 = sun. Row 6 cannot contain three identical symbols together.
23. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
24. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S S M S
S S M M S M
S M S S M M
M M S S M S
S S M M S M
M S M M S S
```

## 95 — Evening Review — Quiet Checkpoint

**6×6 · 16 fixed · 5 links · 20 direct deductions · lighter checkpoint**

**Plan brief:** Increase anchors and shorten the longest dependency chain while reviewing the same chapter skills.

**Starting grid**

```
S . . S S M
. M . S S .
M . . . M .
. . M S . M
. S . . M .
. S . . . S
```

**Links**

- R1C3 × R1C4
- R2C5 × R2C6
- R3C4 × R4C4
- R5C6 = R6C6
- R6C5 × R6C6

**Available chapter opening**

1. R2C3 = moon: pair in row 2, using R2C4, R2C5.
2. R4C5 = sun: gap in column 5, using R3C5, R5C5.

**Complete hint walkthrough**

1. R1C2 = moon. Row 1 needs 3 suns and 3 moons.
2. R1C3 = moon. × requires opposite symbols.
3. R2C3 = moon. Row 2 cannot contain three identical symbols together.
4. R2C1 = sun. Row 2 cannot contain three identical symbols together.
5. R2C6 = moon. × requires opposite symbols.
6. R3C2 = sun. Column 2 cannot contain three identical symbols together.
7. R3C3 = sun. Column 3 cannot contain three identical symbols together.
8. R3C4 = moon. × requires opposite symbols.
9. R3C6 = sun. Row 3 cannot contain three identical symbols together.
10. R4C2 = moon. Column 2 cannot contain three identical symbols together.
11. R4C1 = sun. Row 4 cannot contain three identical symbols together.
12. R4C5 = sun. Row 4 needs 3 suns and 3 moons.
13. R5C1 = moon. Column 1 needs 3 suns and 3 moons.
14. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
15. R5C4 = moon. Row 5 cannot contain three identical symbols together.
16. R5C6 = sun. = requires matching symbols.
17. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
18. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
19. R6C4 = moon. Row 6 cannot contain three identical symbols together.
20. R6C5 = moon. × requires opposite symbols.

**Solution**

```
S M M S S M
S M M S S M
M S S M M S
S M M S S M
M S S M M S
M S S M M S
```

## 96 — Evening Review — Separated Counts

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Distribute the useful quota across a full line; complete it only after a pair and a link have been resolved.

**Starting grid**

```
M . M . S S
. . M M . S
. . . . . .
. S . . . S
. . S . S .
. . S . . .
```

**Links**

- R3C6 × R4C6
- R5C1 × R5C2
- R6C4 × R6C5

**Available chapter opening**

1. R2C5 = sun: pair in row 2, using R2C3, R2C4.
2. R6C5 = moon: quota in column 5, using R1C5, R2C5, R5C5.
3. R6C4 = sun: opposite in row 6, using R6C5.

**Complete hint walkthrough**

1. R1C2 = sun. Row 1 cannot contain three identical symbols together.
2. R1C4 = moon. Row 1 cannot contain three identical symbols together.
3. R2C2 = sun. Row 2 cannot contain three identical symbols together.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
6. R3C1 = sun. Column 1 cannot contain three identical symbols together.
7. R3C2 = moon. Column 2 cannot contain three identical symbols together.
8. R3C3 = sun. Column 3 cannot contain three identical symbols together.
9. R3C4 = sun. Column 4 cannot contain three identical symbols together.
10. R3C5 = moon. Row 3 cannot contain three identical symbols together.
11. R3C6 = moon. × requires opposite symbols.
12. R4C3 = moon. Column 3 cannot contain three identical symbols together.
13. R4C5 = moon. Column 5 needs 3 suns and 3 moons.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
16. R5C1 = sun. Column 1 needs 3 suns and 3 moons.
17. R5C2 = moon. × requires opposite symbols.
18. R5C4 = moon. Row 5 cannot contain three identical symbols together.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
21. R6C2 = moon. Row 6 cannot contain three identical symbols together.
22. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
23. R6C5 = moon. × requires opposite symbols.
24. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
M S M M S S
S M S S M M
M S M S M S
S M S M S M
S M S S M M
```

## 97 — Evening Review — Interior Window

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Open an interior gap from an indirect endpoint, then use its result in a perpendicular line.

**Starting grid**

```
. . S . . S
. S . . . M
. S . S . .
. . . . . M
M M . . S .
. . . S M .
```

**Links**

- R2C3 × R3C3
- R2C5 × R3C5
- R5C2 × R6C2
- R6C5 = R6C6

**Available chapter opening**

1. R6C6 = moon: equal in row 6, using R6C5.
2. R5C6 = sun: gap in column 6, using R4C6, R6C6.
3. R5C4 = moon: pair in row 5, using R5C5, R5C6.

**Complete hint walkthrough**

1. R1C2 = moon. Column 2 cannot contain three identical symbols together.
2. R3C3 = moon. Row 3 cannot contain three identical symbols together.
3. R2C3 = sun. × requires opposite symbols.
4. R2C1 = moon. Row 2 cannot contain three identical symbols together.
5. R2C4 = moon. Row 2 cannot contain three identical symbols together.
6. R2C5 = sun. Row 2 cannot contain three identical symbols together.
7. R3C5 = moon. × requires opposite symbols.
8. R3C6 = sun. Column 6 cannot contain three identical symbols together.
9. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
10. R1C1 = sun. Column 1 cannot contain three identical symbols together.
11. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
12. R1C5 = moon. Row 1 needs 3 suns and 3 moons.
13. R4C1 = sun. Column 1 cannot contain three identical symbols together.
14. R4C2 = moon. Column 2 cannot contain three identical symbols together.
15. R4C5 = sun. Column 5 needs 3 suns and 3 moons.
16. R5C3 = sun. Row 5 cannot contain three identical symbols together.
17. R4C3 = moon. Column 3 needs 3 suns and 3 moons.
18. R4C4 = sun. Row 4 cannot contain three identical symbols together.
19. R5C4 = moon. Row 5 cannot contain three identical symbols together.
20. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
21. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R6C2 = sun. × requires opposite symbols.
23. R6C3 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. = requires matching symbols.

**Solution**

```
S M S M M S
M S S M S M
M S M S M S
S M M S S M
M M S M S S
S S M S M M
```

## 98 — Evening Review — Backward Connection

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Establish a link endpoint from a count and use it to propagate back toward an unsolved edge.

**Starting grid**

```
. . M M . M
M . . . . .
M . . S M S
. . . . . .
. M . M M .
. . . . . S
```

**Links**

- R1C5 = R2C5
- R2C2 × R2C3
- R5C1 × R6C1
- R6C1 = R6C2

**Available chapter opening**

1. R5C1 = sun: quota in row 5, using R5C2, R5C4, R5C5.
2. R6C1 = moon: opposite in column 1, using R5C1.
3. R6C2 = moon: equal in row 6, using R6C1.

**Complete hint walkthrough**

1. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
2. R1C2 = sun. Row 1 cannot contain three identical symbols together.
3. R1C5 = sun. Row 1 cannot contain three identical symbols together.
4. R2C5 = sun. = requires matching symbols.
5. R4C1 = sun. Column 1 cannot contain three identical symbols together.
6. R4C5 = sun. Column 5 cannot contain three identical symbols together.
7. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
8. R5C3 = sun. Row 5 cannot contain three identical symbols together.
9. R5C6 = sun. Row 5 cannot contain three identical symbols together.
10. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
11. R4C6 = moon. Column 6 cannot contain three identical symbols together.
12. R6C1 = moon. × requires opposite symbols.
13. R6C2 = moon. = requires matching symbols.
14. R4C2 = sun. Column 2 cannot contain three identical symbols together.
15. R4C3 = moon. Row 4 cannot contain three identical symbols together.
16. R4C4 = moon. Row 4 needs 3 suns and 3 moons.
17. R2C4 = sun. Column 4 needs 3 suns and 3 moons.
18. R2C3 = moon. Row 2 cannot contain three identical symbols together.
19. R2C2 = sun. × requires opposite symbols.
20. R3C2 = moon. Column 2 cannot contain three identical symbols together.
21. R3C3 = sun. Row 3 cannot contain three identical symbols together.
22. R6C3 = sun. Row 6 cannot contain three identical symbols together.
23. R6C4 = sun. Column 4 cannot contain three identical symbols together.
24. R6C5 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S S M M S M
M S M S S M
M M S S M S
S S M M S M
S M S M M S
M M S S M S
```

## 99 — Evening Review — Meeting Proofs

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Combine two short independent proof routes at the center before releasing a direct cascade.

**Starting grid**

```
. . M . . .
M S S . . .
. . . S . M
S S M . M .
. . . . . .
. . S S . .
```

**Links**

- R1C1 = R2C1
- R1C4 = R2C4
- R4C3 × R5C3

**Available chapter opening**

1. R6C2 = moon: pair in row 6, using R6C3, R6C4.
2. R1C1 = moon: equal in column 1, using R2C1.
3. R1C2 = sun: gap in row 1, using R1C1, R1C3.
4. R3C2 = moon: quota in column 2, using R1C2, R2C2, R4C2.

**Complete hint walkthrough**

1. R1C1 = moon. = requires matching symbols.
2. R1C2 = sun. Row 1 cannot contain three identical symbols together.
3. R2C4 = moon. Row 2 cannot contain three identical symbols together.
4. R1C4 = moon. = requires matching symbols.
5. R1C5 = sun. Row 1 cannot contain three identical symbols together.
6. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
7. R3C1 = sun. Column 1 cannot contain three identical symbols together.
8. R3C2 = moon. Column 2 cannot contain three identical symbols together.
9. R4C4 = sun. Row 4 cannot contain three identical symbols together.
10. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
11. R2C6 = sun. Column 6 cannot contain three identical symbols together.
12. R2C5 = moon. Row 2 needs 3 suns and 3 moons.
13. R3C5 = sun. Column 5 cannot contain three identical symbols together.
14. R3C3 = moon. Row 3 cannot contain three identical symbols together.
15. R5C1 = moon. Column 1 cannot contain three identical symbols together.
16. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
17. R5C3 = sun. × requires opposite symbols.
18. R5C4 = moon. Column 4 cannot contain three identical symbols together.
19. R5C5 = sun. Row 5 needs 3 suns and 3 moons.
20. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
21. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R6C2 = moon. Row 6 cannot contain three identical symbols together.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M M S S
M S S M M S
S M M S S M
S S M S M M
M M S M S S
S M S S M M
```

## 100 — Evening Review — Chapter Harmony

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Review every technique from the chapter with several fair entry moves and a clear final balance.

**Starting grid**

```
. . S . . .
. . . . M .
S . M . S M
M S M . S .
S . . . . .
. . . . S .
```

**Links**

- R1C2 = R1C3
- R2C2 = R2C3
- R3C1 × R3C2
- R5C5 × R5C6

**Available chapter opening**

1. R2C3 = sun: pair in column 3, using R3C3, R4C3.
2. R2C2 = sun: equal in row 2, using R2C3.
3. R3C2 = moon: gap in column 2, using R2C2, R4C2.
4. R3C4 = sun: quota in row 3, using R3C2, R3C3, R3C6.

**Complete hint walkthrough**

1. R1C2 = sun. = requires matching symbols.
2. R1C1 = moon. Row 1 cannot contain three identical symbols together.
3. R1C4 = moon. Row 1 cannot contain three identical symbols together.
4. R1C5 = moon. Column 5 needs 3 suns and 3 moons.
5. R1C6 = sun. Row 1 cannot contain three identical symbols together.
6. R2C3 = sun. Column 3 cannot contain three identical symbols together.
7. R2C2 = sun. = requires matching symbols.
8. R2C1 = moon. Row 2 cannot contain three identical symbols together.
9. R2C4 = moon. Row 2 cannot contain three identical symbols together.
10. R2C6 = sun. Row 2 cannot contain three identical symbols together.
11. R3C2 = moon. × requires opposite symbols.
12. R3C4 = sun. Row 3 cannot contain three identical symbols together.
13. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
14. R5C3 = sun. Column 3 cannot contain three identical symbols together.
15. R5C5 = moon. Column 5 cannot contain three identical symbols together.
16. R5C6 = sun. × requires opposite symbols.
17. R4C6 = moon. Column 6 needs 3 suns and 3 moons.
18. R4C4 = sun. Row 4 needs 3 suns and 3 moons.
19. R5C4 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
21. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
22. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
23. R6C4 = sun. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S S M M S
M S S M M S
S M M S S M
M S M S S M
S M S M M S
S M M S S M
```

## 101 — Vertical Rhythm — Rim Pair

**6×6 · 14 fixed · 5 links · 22 direct deductions**

**Plan brief:** Place one adjacent matching pair beside an editable edge cell; its forced opposite opens the first crossing column.

**Starting grid**

```
. . S S . M
S . M . . M
. S . . M S
M S . . . .
S . . . M .
M . . . . .
```

**Links**

- R2C1 × R3C1
- R2C4 × R3C4
- R2C5 × R2C6
- R3C3 = R4C3
- R5C2 × R6C2

**Available chapter opening**

1. R2C2 = moon: pair in column 2, using R3C2, R4C2.
2. R2C4 = sun: quota in row 2, using R2C2, R2C3, R2C6.
3. R3C4 = moon: pair in column 4, using R1C4, R2C4.

**Complete hint walkthrough**

1. R1C2 = moon. Row 1 cannot contain three identical symbols together.
2. R1C5 = moon. Row 1 cannot contain three identical symbols together.
3. R1C1 = sun. Row 1 needs 3 suns and 3 moons.
4. R2C2 = moon. Column 2 cannot contain three identical symbols together.
5. R2C4 = sun. Row 2 cannot contain three identical symbols together.
6. R2C5 = sun. × requires opposite symbols.
7. R3C1 = moon. × requires opposite symbols.
8. R3C4 = moon. × requires opposite symbols.
9. R3C3 = sun. Row 3 cannot contain three identical symbols together.
10. R4C3 = sun. = requires matching symbols.
11. R4C4 = moon. Row 4 cannot contain three identical symbols together.
12. R4C5 = sun. Column 5 cannot contain three identical symbols together.
13. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
14. R5C2 = moon. Column 2 cannot contain three identical symbols together.
15. R5C3 = moon. Column 3 cannot contain three identical symbols together.
16. R5C4 = sun. Row 5 cannot contain three identical symbols together.
17. R5C6 = sun. Row 5 needs 3 suns and 3 moons.
18. R6C2 = sun. × requires opposite symbols.
19. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
20. R6C4 = moon. Column 4 needs 3 suns and 3 moons.
21. R6C5 = sun. Row 6 cannot contain three identical symbols together.
22. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S S M M
S M M S S M
M S S M M S
M S S M S M
S M M S M S
M S M M S S
```

## 102 — Vertical Rhythm — Vertical Answer

**6×6 · 14 fixed · 3 links · 22 direct deductions**

**Plan brief:** Transpose the opening into a column; the forced opposite completes a row quota.

**Starting grid**

```
. . S . . .
. S . . . .
M S . S M .
S . M . . S
M . . . . M
S . . S . S
```

**Links**

- R1C4 = R2C4
- R2C4 × R3C4
- R5C4 × R5C5

**Available chapter opening**

1. R4C2 = moon: pair in column 2, using R2C2, R3C2.
2. R4C4 = sun: pair in row 4, using R4C2, R4C3.
3. R2C4 = moon: quota in column 4, using R3C4, R4C4, R6C4.

**Complete hint walkthrough**

1. R1C2 = moon. Column 2 cannot contain three identical symbols together.
2. R2C4 = moon. × requires opposite symbols.
3. R1C4 = moon. = requires matching symbols.
4. R3C3 = moon. Row 3 cannot contain three identical symbols together.
5. R2C3 = sun. Column 3 cannot contain three identical symbols together.
6. R2C1 = moon. Row 2 cannot contain three identical symbols together.
7. R1C1 = sun. Column 1 cannot contain three identical symbols together.
8. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
9. R1C6 = moon. Column 6 needs 3 suns and 3 moons.
10. R1C5 = sun. Row 1 cannot contain three identical symbols together.
11. R2C6 = moon. Column 6 cannot contain three identical symbols together.
12. R2C5 = sun. Row 2 cannot contain three identical symbols together.
13. R4C2 = moon. Column 2 cannot contain three identical symbols together.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R4C5 = moon. Row 4 cannot contain three identical symbols together.
16. R5C3 = sun. Column 3 cannot contain three identical symbols together.
17. R5C4 = moon. Column 4 cannot contain three identical symbols together.
18. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
19. R5C5 = sun. × requires opposite symbols.
20. R6C2 = moon. Row 6 needs 3 suns and 3 moons.
21. R6C3 = moon. Row 6 needs 3 suns and 3 moons.
22. R6C5 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M S M S M
M S S M S M
M S M S M S
S M M S M S
M S S M S M
S M M S M S
```

## 103 — Vertical Rhythm — Two Sides

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Leave both outer neighbors of an anchored pair blank so one local fact yields two justified placements.

**Starting grid**

```
S M S . . .
M . . . M .
. M M S . .
. S . S . .
. . . . . M
. . . M . .
```

**Links**

- R1C5 = R1C6
- R2C5 × R3C5
- R2C6 × R3C6
- R5C4 × R5C5

**Available chapter opening**

1. R5C4 = moon: pair in column 4, using R3C4, R4C4.
2. R2C4 = moon: pair in column 4, using R3C4, R4C4.
3. R2C2 = sun: quota in row 2, using R2C1, R2C4, R2C5.

**Complete hint walkthrough**

1. R2C2 = sun. Column 2 cannot contain three identical symbols together.
2. R2C4 = moon. Column 4 cannot contain three identical symbols together.
3. R2C3 = sun. Row 2 cannot contain three identical symbols together.
4. R2C6 = sun. Row 2 cannot contain three identical symbols together.
5. R3C1 = sun. Row 3 cannot contain three identical symbols together.
6. R3C5 = sun. × requires opposite symbols.
7. R3C6 = moon. × requires opposite symbols.
8. R4C3 = moon. Row 4 cannot contain three identical symbols together.
9. R4C6 = sun. Column 6 cannot contain three identical symbols together.
10. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
11. R4C5 = moon. Row 4 cannot contain three identical symbols together.
12. R5C3 = sun. Column 3 cannot contain three identical symbols together.
13. R5C4 = moon. Column 4 cannot contain three identical symbols together.
14. R1C4 = sun. Column 4 needs 3 suns and 3 moons.
15. R1C5 = moon. Row 1 cannot contain three identical symbols together.
16. R1C6 = moon. = requires matching symbols.
17. R5C5 = sun. × requires opposite symbols.
18. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
19. R6C2 = sun. Row 6 cannot contain three identical symbols together.
20. R5C2 = moon. Column 2 cannot contain three identical symbols together.
21. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
22. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
23. R6C5 = sun. Row 6 cannot contain three identical symbols together.
24. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S M S S M M
M S S M M S
S M M S S M
M S M S M S
S M S M S M
M S M M S S
```

## 104 — Vertical Rhythm — Staggered Pairs

**6×6 · 12 fixed · 5 links · 24 direct deductions**

**Plan brief:** Offset two pairs by one row; resolving the first establishes a new pair at the second intersection.

**Starting grid**

```
. S . . . .
M . M M . .
. M . M . .
S M . . . .
. . S . . S
S M . . . .
```

**Links**

- R1C5 × R1C6
- R2C3 × R3C3
- R2C5 × R3C5
- R4C5 × R5C5
- R6C2 × R6C3

**Available chapter opening**

1. R1C4 = sun: pair in column 4, using R2C4, R3C4.
2. R1C3 = moon: gap in row 1, using R1C2, R1C4.
3. R3C3 = sun: pair in column 3, using R1C3, R2C3.

**Complete hint walkthrough**

1. R1C4 = sun. Column 4 cannot contain three identical symbols together.
2. R1C3 = moon. Row 1 cannot contain three identical symbols together.
3. R2C2 = sun. Row 2 cannot contain three identical symbols together.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
6. R3C3 = sun. × requires opposite symbols.
7. R3C5 = moon. × requires opposite symbols.
8. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
9. R1C1 = moon. Column 1 needs 3 suns and 3 moons.
10. R3C6 = sun. Row 3 cannot contain three identical symbols together.
11. R1C6 = moon. Column 6 cannot contain three identical symbols together.
12. R1C5 = sun. × requires opposite symbols.
13. R4C3 = moon. Column 3 cannot contain three identical symbols together.
14. R4C4 = sun. Row 4 cannot contain three identical symbols together.
15. R4C6 = moon. Column 6 cannot contain three identical symbols together.
16. R4C5 = sun. Row 4 needs 3 suns and 3 moons.
17. R5C1 = moon. Column 1 cannot contain three identical symbols together.
18. R5C2 = sun. Column 2 cannot contain three identical symbols together.
19. R5C4 = moon. Row 5 cannot contain three identical symbols together.
20. R5C5 = moon. × requires opposite symbols.
21. R6C3 = sun. × requires opposite symbols.
22. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S S M
M S M M S S
S M S M M S
S M M S S M
M S S M M S
S M S S M M
```

## 105 — Vertical Rhythm — Breathing Space

**6×6 · 16 fixed · 2 links · 20 direct deductions · lighter checkpoint**

**Plan brief:** Use extra anchors and two independent pairs for a short consolidation puzzle.

**Starting grid**

```
. . . S S M
S . S S . .
. S S . . .
M S . . . .
. M . S . .
. M S M M .
```

**Links**

- R4C4 × R5C4
- R6C1 × R6C2

**Available chapter opening**

1. R2C2 = moon: pair in column 2, using R3C2, R4C2.
2. R1C3 = moon: pair in row 1, using R1C4, R1C5.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R2C2 = moon. Row 2 cannot contain three identical symbols together.
3. R1C2 = sun. Column 2 needs 3 suns and 3 moons.
4. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
5. R2C5 = moon. Row 2 cannot contain three identical symbols together.
6. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
7. R3C1 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = moon. Row 3 cannot contain three identical symbols together.
9. R3C6 = sun. Column 6 cannot contain three identical symbols together.
10. R3C5 = moon. Row 3 needs 3 suns and 3 moons.
11. R4C3 = moon. Column 3 cannot contain three identical symbols together.
12. R4C4 = moon. × requires opposite symbols.
13. R4C5 = sun. Row 4 cannot contain three identical symbols together.
14. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C1 = sun. Column 1 cannot contain three identical symbols together.
16. R5C3 = moon. Column 3 needs 3 suns and 3 moons.
17. R5C5 = sun. Column 5 needs 3 suns and 3 moons.
18. R5C6 = moon. Row 5 cannot contain three identical symbols together.
19. R6C1 = sun. × requires opposite symbols.
20. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
M S M S S M
S M S S M M
M S S M M S
M S M M S S
S M M S S M
S M S M M S
```

## 106 — Vertical Rhythm — Pair and Sign

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Let one pair result cross a single mixed link and start a perpendicular pair.

**Starting grid**

```
. S . S . .
S S M . . M
. . . . . .
. . M M S .
S . . . S .
. M . . . .
```

**Links**

- R3C3 × R4C3
- R3C5 = R3C6
- R4C4 = R5C4

**Available chapter opening**

1. R3C5 = moon: pair in column 5, using R4C5, R5C5.
2. R3C6 = moon: equal in row 3, using R3C5.
3. R1C6 = sun: pair in column 6, using R2C6, R3C6.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R3C2 = moon. Column 2 cannot contain three identical symbols together.
3. R3C3 = sun. × requires opposite symbols.
4. R3C5 = moon. Column 5 cannot contain three identical symbols together.
5. R3C6 = moon. = requires matching symbols.
6. R1C6 = sun. Column 6 cannot contain three identical symbols together.
7. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
8. R1C5 = moon. Row 1 cannot contain three identical symbols together.
9. R2C5 = sun. Column 5 cannot contain three identical symbols together.
10. R2C4 = moon. Row 2 needs 3 suns and 3 moons.
11. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
12. R3C4 = sun. Row 3 cannot contain three identical symbols together.
13. R4C1 = moon. Column 1 cannot contain three identical symbols together.
14. R4C2 = sun. Row 4 cannot contain three identical symbols together.
15. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
16. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
17. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
18. R5C4 = moon. = requires matching symbols.
19. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
20. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C4 = sun. Column 4 cannot contain three identical symbols together.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M S M S M S
S S M M S M
S M S S M M
M S M M S S
S M S M S M
M M S S M S
```

## 107 — Vertical Rhythm — Interior Pair

**6×6 · 12 fixed · 5 links · 24 direct deductions**

**Plan brief:** Place the useful pair away from the rim; distinguish its two forbidden extensions from unrelated blank cells.

**Starting grid**

```
. S M . . .
. . . S S M
M . . . . .
. S . . M .
. . S . . S
. . S S . .
```

**Links**

- R3C1 × R3C2
- R3C2 = R4C2
- R3C3 × R3C4
- R4C3 × R4C4
- R6C1 = R6C2

**Available chapter opening**

1. R4C3 = moon: pair in column 3, using R5C3, R6C3.
2. R4C4 = sun: gap in row 4, using R4C3, R4C5.
3. R5C4 = moon: quota in column 4, using R2C4, R4C4, R6C4.

**Complete hint walkthrough**

1. R2C3 = moon. Row 2 cannot contain three identical symbols together.
2. R3C2 = sun. = requires matching symbols.
3. R2C2 = moon. Column 2 cannot contain three identical symbols together.
4. R2C1 = sun. Row 2 cannot contain three identical symbols together.
5. R3C3 = sun. Column 3 cannot contain three identical symbols together.
6. R3C4 = moon. × requires opposite symbols.
7. R4C3 = moon. Column 3 cannot contain three identical symbols together.
8. R4C4 = sun. × requires opposite symbols.
9. R1C4 = moon. Column 4 needs 3 suns and 3 moons.
10. R1C5 = sun. Row 1 cannot contain three identical symbols together.
11. R3C5 = moon. Column 5 cannot contain three identical symbols together.
12. R3C6 = sun. Row 3 cannot contain three identical symbols together.
13. R4C6 = moon. Column 6 cannot contain three identical symbols together.
14. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C2 = moon. Column 2 cannot contain three identical symbols together.
16. R5C4 = moon. Column 4 cannot contain three identical symbols together.
17. R5C5 = sun. Column 5 cannot contain three identical symbols together.
18. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C2 = moon. Row 6 cannot contain three identical symbols together.
20. R6C1 = moon. = requires matching symbols.
21. R1C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
23. R6C5 = moon. Row 6 cannot contain three identical symbols together.
24. R6C6 = sun. Row 6 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
S M M S S M
M S S M M S
S S M S M M
M M S M S S
M M S S M S
```

## 108 — Vertical Rhythm — Count After Pair

**6×6 · 12 fixed · 3 links · 24 direct deductions**

**Plan brief:** Make the pair result reach the symbol quota in its crossing line, producing the next batch of opposites.

**Starting grid**

```
M . . . M .
M S . . . .
. S . . S .
. . . . S M
. . . M . .
S . M . S .
```

**Links**

- R4C5 × R5C5
- R5C3 × R5C4
- R6C3 × R6C4

**Available chapter opening**

1. R3C1 = sun: pair in column 1, using R1C1, R2C1.
2. R3C4 = moon: quota in row 3, using R3C1, R3C2, R3C5.
3. R4C4 = sun: gap in column 4, using R3C4, R5C4.

**Complete hint walkthrough**

1. R1C2 = moon. Column 2 cannot contain three identical symbols together.
2. R1C3 = sun. Row 1 cannot contain three identical symbols together.
3. R1C4 = sun. Row 1 needs 3 suns and 3 moons.
4. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
5. R2C5 = moon. Column 5 cannot contain three identical symbols together.
6. R3C1 = sun. Column 1 cannot contain three identical symbols together.
7. R3C3 = moon. Row 3 cannot contain three identical symbols together.
8. R3C4 = moon. Row 3 needs 3 suns and 3 moons.
9. R3C6 = moon. Row 3 needs 3 suns and 3 moons.
10. R2C6 = sun. Column 6 cannot contain three identical symbols together.
11. R4C2 = moon. Column 2 cannot contain three identical symbols together.
12. R4C4 = sun. Column 4 cannot contain three identical symbols together.
13. R4C3 = moon. Row 4 cannot contain three identical symbols together.
14. R2C3 = sun. Column 3 cannot contain three identical symbols together.
15. R2C4 = moon. Row 2 cannot contain three identical symbols together.
16. R4C1 = sun. Row 4 cannot contain three identical symbols together.
17. R5C1 = moon. Column 1 cannot contain three identical symbols together.
18. R5C3 = sun. × requires opposite symbols.
19. R5C5 = moon. × requires opposite symbols.
20. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
21. R5C6 = sun. Row 5 cannot contain three identical symbols together.
22. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
23. R6C4 = sun. × requires opposite symbols.
24. R6C6 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
M M S S M S
M S S M M S
S S M M S M
S M M S S M
M S S M M S
S M M S S M
```

## 109 — Vertical Rhythm — Switchback Pair

**6×6 · 12 fixed · 4 links · 24 direct deductions**

**Plan brief:** Send a pair deduction through a row, into a column, and back into the original band.

**Starting grid**

```
M S . S . .
M S . . . M
. . M . M .
S . . . . .
. . . S . .
. . . M M .
```

**Links**

- R2C4 × R3C4
- R4C3 × R5C3
- R4C4 = R4C5
- R5C6 × R6C6

**Available chapter opening**

1. R3C2 = moon: pair in column 2, using R1C2, R2C2.
2. R3C4 = sun: pair in row 3, using R3C2, R3C3.
3. R2C4 = moon: gap in column 4, using R1C4, R3C4.
4. R2C3 = sun: quota in row 2, using R2C1, R2C4, R2C6.

**Complete hint walkthrough**

1. R1C3 = moon. Row 1 cannot contain three identical symbols together.
2. R2C3 = sun. Column 3 cannot contain three identical symbols together.
3. R2C4 = moon. Row 2 cannot contain three identical symbols together.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R3C1 = sun. Column 1 cannot contain three identical symbols together.
6. R3C2 = moon. Column 2 cannot contain three identical symbols together.
7. R3C4 = sun. × requires opposite symbols.
8. R3C6 = sun. Row 3 needs 3 suns and 3 moons.
9. R4C4 = moon. Column 4 cannot contain three identical symbols together.
10. R4C5 = moon. = requires matching symbols.
11. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
12. R1C6 = moon. Row 1 cannot contain three identical symbols together.
13. R4C3 = sun. Row 4 cannot contain three identical symbols together.
14. R4C2 = moon. Row 4 cannot contain three identical symbols together.
15. R4C6 = sun. Row 4 cannot contain three identical symbols together.
16. R5C1 = moon. Column 1 cannot contain three identical symbols together.
17. R5C2 = sun. Column 2 cannot contain three identical symbols together.
18. R5C3 = moon. × requires opposite symbols.
19. R5C5 = sun. Column 5 cannot contain three identical symbols together.
20. R5C6 = moon. Row 5 cannot contain three identical symbols together.
21. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
23. R6C3 = sun. Row 6 cannot contain three identical symbols together.
24. R6C6 = sun. × requires opposite symbols.

**Solution**

```
M S M S S M
M S S M S M
S M M S M S
S M S M M S
M S M S S M
S M S M M S
```

## 110 — Vertical Rhythm — Pair Review

**6×6 · 12 fixed · 5 links · 24 direct deductions**

**Plan brief:** Combine horizontal and vertical pairs with one gap and one quota finish; require a readable final cascade.

**Starting grid**

```
S . M S . M
. M . S . .
. . . . M S
. . M . M S
. M . . . .
. . . . . .
```

**Links**

- R2C2 = R2C3
- R3C1 × R3C2
- R3C4 = R3C5
- R5C2 × R6C2
- R5C4 × R5C5

**Available chapter opening**

1. R2C6 = moon: pair in column 6, using R3C6, R4C6.
2. R4C4 = sun: gap in row 4, using R4C3, R4C5.
3. R3C4 = moon: quota in column 4, using R1C4, R2C4, R4C4.
4. R3C3 = sun: pair in row 3, using R3C4, R3C5.

**Complete hint walkthrough**

1. R2C3 = moon. = requires matching symbols.
2. R2C1 = sun. Row 2 cannot contain three identical symbols together.
3. R2C5 = sun. Column 5 cannot contain three identical symbols together.
4. R2C6 = moon. Row 2 cannot contain three identical symbols together.
5. R3C1 = moon. Column 1 cannot contain three identical symbols together.
6. R3C2 = sun. × requires opposite symbols.
7. R3C3 = sun. Column 3 cannot contain three identical symbols together.
8. R3C4 = moon. = requires matching symbols.
9. R4C4 = sun. Row 4 cannot contain three identical symbols together.
10. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
11. R5C4 = moon. Column 4 needs 3 suns and 3 moons.
12. R5C5 = sun. × requires opposite symbols.
13. R5C6 = moon. Column 6 cannot contain three identical symbols together.
14. R5C1 = sun. Row 5 needs 3 suns and 3 moons.
15. R4C1 = moon. Column 1 needs 3 suns and 3 moons.
16. R4C2 = sun. Row 4 cannot contain three identical symbols together.
17. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
18. R6C2 = sun. × requires opposite symbols.
19. R1C2 = moon. Column 2 needs 3 suns and 3 moons.
20. R1C5 = sun. Row 1 needs 3 suns and 3 moons.
21. R6C3 = sun. Column 3 needs 3 suns and 3 moons.
22. R6C4 = moon. Row 6 cannot contain three identical symbols together.
23. R6C5 = moon. Column 5 needs 3 suns and 3 moons.
24. R6C6 = sun. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M M S S M
S M M S S M
M S S M M S
M S M S M S
S M S M S M
M S S M M S
```
