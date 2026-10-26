# Opening 10 levels — Tango (working title)

Recommended final name: **Soluna**. This is a creative suggestion; store and trademark availability has not been checked.

Original authored puzzles using the rules described by [LinkedIn Help](https://www.linkedin.com/help/linkedin/answer/a6861672/). No boards were copied. Every row and column has equal numbers of sun and moon; triples are forbidden; = matches and × differs. Identical rows are allowed: there is no extra binary-puzzle uniqueness-of-rows rule.

Campaign target: 500. This build ships only levels 1–10. Difficulty labels are provisional design targets, not playtest measurements. Levels 1–4 use 4×4; levels 5–10 use 6×6. Each board has exactly one solution and a complete direct-rule solve; no guessing or hidden solution lookup is needed.

Legend: S = sun, M = moon, . = editable blank. Coordinates are one-based. All shown starting symbols are immutable. Each level includes a reproducible walkthrough, not just an intended answer.

## 01 — A Little Balance

**4×4 · Guided easy · 9 givens · 0 links · 7 deductions**

**Learning goal:** Fill each row and column with two suns and two moons. Tap a blank for sun, again for moon.

**Starting grid**

```
. M . S
M . S M
. . M .
S M . S
```

**Logical walkthrough**

1. R2C2 = sun. Row 2 needs 2 suns and 2 moons.
2. R3C2 = sun. Column 2 needs 2 suns and 2 moons.
3. R3C4 = moon. Column 4 needs 2 suns and 2 moons.
4. R3C1 = sun. Row 3 needs 2 suns and 2 moons.
5. R1C1 = moon. Column 1 needs 2 suns and 2 moons.
6. R1C3 = sun. Row 1 cannot contain three identical symbols together.
7. R4C3 = moon. Row 4 needs 2 suns and 2 moons.

**Solution**

```
M M S S
M S S M
S S M M
S M M S
```

## 02 — Two Is Enough

**4×4 · Guided easy · 7 givens · 0 links · 9 deductions**

**Learning goal:** Two identical neighbors force the opposite symbol beside them. Check rows and columns.

**Starting grid**

```
M . S .
S . . M
M S . .
. S . .
```

**Logical walkthrough**

1. R1C2 = moon. Column 2 needs 2 suns and 2 moons.
2. R1C4 = sun. Row 1 needs 2 suns and 2 moons.
3. R2C2 = moon. Column 2 cannot contain three identical symbols together.
4. R2C3 = sun. Row 2 cannot contain three identical symbols together.
5. R3C3 = moon. Column 3 cannot contain three identical symbols together.
6. R3C4 = sun. Row 3 needs 2 suns and 2 moons.
7. R4C1 = sun. Column 1 needs 2 suns and 2 moons.
8. R4C3 = moon. Row 4 cannot contain three identical symbols together.
9. R4C4 = moon. Row 4 needs 2 suns and 2 moons.

**Solution**

```
M M S S
S M S M
M S M S
S S M M
```

## 03 — Between the Twins

**4×4 · Guided easy · 6 givens · 0 links · 10 deductions**

**Learning goal:** Matching symbols with one space between them force the opposite symbol into that gap.

**Starting grid**

```
. . . M
. S M .
. S . S
. . . S
```

**Logical walkthrough**

1. R1C2 = moon. Column 2 cannot contain three identical symbols together.
2. R1C1 = sun. Row 1 needs 2 suns and 2 moons.
3. R1C3 = sun. Row 1 cannot contain three identical symbols together.
4. R2C4 = moon. Column 4 cannot contain three identical symbols together.
5. R2C1 = sun. Row 2 needs 2 suns and 2 moons.
6. R3C1 = moon. Row 3 needs 2 suns and 2 moons.
7. R3C3 = moon. Row 3 cannot contain three identical symbols together.
8. R4C1 = moon. Column 1 needs 2 suns and 2 moons.
9. R4C2 = moon. Column 2 cannot contain three identical symbols together.
10. R4C3 = sun. Row 4 cannot contain three identical symbols together.

**Solution**

```
S M S M
S S M M
M S M S
M M S S
```

## 04 — Equal Partners

**4×4 · Guided easy · 5 givens · 2 links · 11 deductions**

**Learning goal:** An = sign joins matching symbols. Use a fixed clue to carry its symbol across the link.

**Starting grid**

```
. M . .
S M . .
S . M .
. . . .
```

**Links**

- R3C1 = R3C2
- R2C4 = R3C4

**Logical walkthrough**

1. R1C1 = moon. Column 1 cannot contain three identical symbols together.
2. R1C3 = sun. Row 1 cannot contain three identical symbols together.
3. R1C4 = sun. Row 1 needs 2 suns and 2 moons.
4. R3C2 = sun. = requires matching symbols.
5. R3C4 = moon. Row 3 needs 2 suns and 2 moons.
6. R2C4 = moon. = requires matching symbols.
7. R2C3 = sun. Row 2 cannot contain three identical symbols together.
8. R4C1 = moon. Column 1 cannot contain three identical symbols together.
9. R4C2 = sun. Column 2 needs 2 suns and 2 moons.
10. R4C3 = moon. Column 3 needs 2 suns and 2 moons.
11. R4C4 = sun. Row 4 needs 2 suns and 2 moons.

**Solution**

```
M M S S
S M S M
S S M M
M S M S
```

## 05 — Room for Three

**6×6 · Easy · 16 givens · 0 links · 20 deductions**

**Learning goal:** A bigger board, the same balance: every row and column needs three suns and three moons.

**Starting grid**

```
S . . M M .
. S M M . .
. . M . . S
. . S . S .
. M S S . S
. . . S S .
```

**Logical walkthrough**

1. R1C3 = sun. Row 1 cannot contain three identical symbols together.
2. R1C2 = moon. Row 1 cannot contain three identical symbols together.
3. R1C6 = sun. Row 1 cannot contain three identical symbols together.
4. R2C5 = sun. Row 2 cannot contain three identical symbols together.
5. R2C6 = moon. Column 6 cannot contain three identical symbols together.
6. R2C1 = sun. Row 2 needs 3 suns and 3 moons.
7. R3C1 = moon. Column 1 cannot contain three identical symbols together.
8. R3C2 = sun. Row 3 cannot contain three identical symbols together.
9. R3C4 = sun. Column 4 cannot contain three identical symbols together.
10. R3C5 = moon. Row 3 cannot contain three identical symbols together.
11. R4C2 = moon. Column 2 cannot contain three identical symbols together.
12. R4C4 = moon. Row 4 cannot contain three identical symbols together.
13. R4C6 = moon. Column 6 cannot contain three identical symbols together.
14. R4C1 = sun. Row 4 needs 3 suns and 3 moons.
15. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
16. R5C5 = moon. Row 5 cannot contain three identical symbols together.
17. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
18. R6C2 = sun. Column 2 cannot contain three identical symbols together.
19. R6C3 = moon. Row 6 cannot contain three identical symbols together.
20. R6C6 = moon. Row 6 cannot contain three identical symbols together.

**Solution**

```
S M S M M S
S S M M S M
M S M S M S
S M S M S M
M M S S M S
M S M S S M
```

## 06 — Opposite Company

**6×6 · Easy · 13 givens · 3 links · 23 deductions**

**Learning goal:** A × sign joins opposite symbols. Follow a link, then look for a newly completed pair or count.

**Starting grid**

```
S S M . S .
. . M M S .
. M . . . S
M . M . M .
. . . . . .
. . . . . S
```

**Links**

- R1C5 × R1C6
- R6C5 × R6C6
- R6C4 × R6C5

**Logical walkthrough**

1. R1C4 = moon. Row 1 needs 3 suns and 3 moons.
2. R1C6 = moon. × requires opposite symbols.
3. R2C2 = sun. Row 2 cannot contain three identical symbols together.
4. R3C3 = sun. Column 3 cannot contain three identical symbols together.
5. R3C4 = sun. Column 4 cannot contain three identical symbols together.
6. R3C1 = moon. Row 3 needs 3 suns and 3 moons.
7. R2C1 = sun. Column 1 cannot contain three identical symbols together.
8. R2C6 = moon. Row 2 needs 3 suns and 3 moons.
9. R3C5 = moon. Row 3 cannot contain three identical symbols together.
10. R4C2 = sun. Row 4 cannot contain three identical symbols together.
11. R4C4 = sun. Row 4 cannot contain three identical symbols together.
12. R4C6 = sun. Row 4 needs 3 suns and 3 moons.
13. R5C1 = sun. Column 1 cannot contain three identical symbols together.
14. R5C2 = moon. Column 2 needs 3 suns and 3 moons.
15. R5C3 = sun. Column 3 needs 3 suns and 3 moons.
16. R5C4 = moon. Column 4 cannot contain three identical symbols together.
17. R5C5 = sun. Column 5 cannot contain three identical symbols together.
18. R5C6 = moon. Row 5 needs 3 suns and 3 moons.
19. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
20. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
21. R6C3 = sun. Row 6 cannot contain three identical symbols together.
22. R6C4 = sun. Column 4 needs 3 suns and 3 moons.
23. R6C5 = moon. × requires opposite symbols.

**Solution**

```
S S M M S M
S S M M S M
M M S S M S
M S M S M S
S M S M S M
M M S S M S
```

## 07 — Follow the Thread

**6×6 · Easy · 12 givens · 5 links · 24 deductions**

**Learning goal:** Follow horizontal and vertical links. Use each result to check the crossing line.

**Starting grid**

```
. . . . S S
. . M S M S
. . . . . .
. . . M . M
S M M . . S
. . . . . .
```

**Links**

- R1C3 × R2C3
- R5C4 × R5C5
- R5C4 × R6C4
- R3C3 = R4C3
- R5C3 = R6C3

**Logical walkthrough**

1. R1C3 = sun. × requires opposite symbols.
2. R1C1 = moon. Row 1 needs 3 suns and 3 moons.
3. R1C2 = moon. Row 1 needs 3 suns and 3 moons.
4. R1C4 = moon. Row 1 cannot contain three identical symbols together.
5. R3C6 = moon. Column 6 cannot contain three identical symbols together.
6. R4C5 = sun. Row 4 cannot contain three identical symbols together.
7. R5C4 = sun. Row 5 cannot contain three identical symbols together.
8. R5C5 = moon. × requires opposite symbols.
9. R6C3 = moon. = requires matching symbols.
10. R3C3 = sun. Column 3 needs 3 suns and 3 moons.
11. R4C3 = sun. = requires matching symbols.
12. R6C4 = moon. × requires opposite symbols.
13. R3C4 = sun. Column 4 needs 3 suns and 3 moons.
14. R3C2 = moon. Row 3 cannot contain three identical symbols together.
15. R2C2 = sun. Column 2 cannot contain three identical symbols together.
16. R2C1 = moon. Row 2 needs 3 suns and 3 moons.
17. R3C1 = sun. Column 1 cannot contain three identical symbols together.
18. R3C5 = moon. Row 3 cannot contain three identical symbols together.
19. R4C1 = moon. Column 1 cannot contain three identical symbols together.
20. R4C2 = sun. Row 4 needs 3 suns and 3 moons.
21. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
22. R6C2 = sun. Row 6 cannot contain three identical symbols together.
23. R6C5 = sun. Row 6 cannot contain three identical symbols together.
24. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
M S M S M S
S M S S M M
M S S M S M
S M M S M S
S S M M S M
```

## 08 — Mind the Middle

**6×6 · Easy–moderate · 11 givens · 4 links · 25 deductions**

**Learning goal:** Look inside lines as well as at their ends. A pair or a gap can unlock a crossing column.

**Starting grid**

```
. M . . S .
. . M S M .
S S . . . M
. . . . . .
. . . S . M
. . S . . .
```

**Links**

- R4C2 × R5C2
- R4C5 = R4C6
- R5C2 = R6C2
- R1C2 × R1C3

**Logical walkthrough**

1. R1C3 = sun. × requires opposite symbols.
2. R1C4 = moon. Row 1 cannot contain three identical symbols together.
3. R3C3 = moon. Row 3 cannot contain three identical symbols together.
4. R4C3 = sun. Column 3 cannot contain three identical symbols together.
5. R4C6 = sun. Column 6 cannot contain three identical symbols together.
6. R4C5 = sun. = requires matching symbols.
7. R4C1 = moon. Row 4 needs 3 suns and 3 moons.
8. R4C2 = moon. Row 4 needs 3 suns and 3 moons.
9. R4C4 = moon. Row 4 cannot contain three identical symbols together.
10. R5C2 = sun. × requires opposite symbols.
11. R5C3 = moon. Row 5 cannot contain three identical symbols together.
12. R6C2 = sun. = requires matching symbols.
13. R2C2 = moon. Column 2 needs 3 suns and 3 moons.
14. R2C1 = sun. Row 2 cannot contain three identical symbols together.
15. R1C1 = moon. Column 1 cannot contain three identical symbols together.
16. R1C6 = sun. Row 1 needs 3 suns and 3 moons.
17. R2C6 = sun. Row 2 needs 3 suns and 3 moons.
18. R6C1 = moon. Row 6 cannot contain three identical symbols together.
19. R5C1 = sun. Column 1 cannot contain three identical symbols together.
20. R5C5 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C4 = moon. Row 6 cannot contain three identical symbols together.
22. R3C4 = sun. Column 4 needs 3 suns and 3 moons.
23. R3C5 = moon. Row 3 needs 3 suns and 3 moons.
24. R6C5 = sun. Column 5 needs 3 suns and 3 moons.
25. R6C6 = moon. Row 6 needs 3 suns and 3 moons.

**Solution**

```
M M S M S S
S M M S M S
S S M S M M
M M S M S S
S S M S M M
M S S M S M
```

## 09 — Across and Down

**6×6 · Easy–moderate · 10 givens · 5 links · 26 deductions**

**Learning goal:** Move between rows and columns. Balance, no triples, and both link types all help.

**Starting grid**

```
. S . . . M
. . S . . .
M . S . . S
. . . . . .
M . S M M .
. . . . . .
```

**Links**

- R6C3 × R6C4
- R3C1 = R3C2
- R6C4 × R6C5
- R1C4 × R1C5
- R4C1 × R4C2

**Logical walkthrough**

1. R1C3 = moon. Column 3 cannot contain three identical symbols together.
2. R3C2 = moon. = requires matching symbols.
3. R4C1 = sun. Column 1 cannot contain three identical symbols together.
4. R4C2 = moon. × requires opposite symbols.
5. R2C2 = sun. Column 2 cannot contain three identical symbols together.
6. R2C1 = moon. Row 2 cannot contain three identical symbols together.
7. R1C1 = sun. Column 1 cannot contain three identical symbols together.
8. R2C4 = moon. Row 2 cannot contain three identical symbols together.
9. R4C3 = moon. Column 3 cannot contain three identical symbols together.
10. R4C4 = sun. Row 4 cannot contain three identical symbols together.
11. R5C2 = sun. Row 5 needs 3 suns and 3 moons.
12. R5C6 = sun. Row 5 cannot contain three identical symbols together.
13. R4C6 = moon. Column 6 cannot contain three identical symbols together.
14. R4C5 = sun. Row 4 needs 3 suns and 3 moons.
15. R6C1 = sun. Column 1 needs 3 suns and 3 moons.
16. R6C2 = moon. Column 2 needs 3 suns and 3 moons.
17. R6C3 = moon. Column 3 needs 3 suns and 3 moons.
18. R6C4 = sun. × requires opposite symbols.
19. R6C5 = moon. × requires opposite symbols.
20. R6C6 = sun. Row 6 needs 3 suns and 3 moons.
21. R2C6 = moon. Column 6 needs 3 suns and 3 moons.
22. R2C5 = sun. Row 2 cannot contain three identical symbols together.
23. R3C5 = moon. Column 5 cannot contain three identical symbols together.
24. R1C5 = sun. Column 5 needs 3 suns and 3 moons.
25. R1C4 = moon. × requires opposite symbols.
26. R3C4 = sun. Row 3 needs 3 suns and 3 moons.

**Solution**

```
S S M M S M
M S S M S M
M M S S M S
S M M S S M
M S S M M S
S M M S M S
```

## 10 — Sunset Symphony

**6×6 · Easy–moderate · 9 givens · 6 links · 27 deductions**

**Learning goal:** Bring every rule together. Solve this opening finale one justified move at a time.

**Starting grid**

```
S . . M . .
. . . . . .
. . . . . M
S . S S . .
. . M . M .
. M . . . .
```

**Links**

- R6C5 = R6C6
- R1C4 × R1C5
- R1C1 × R2C1
- R2C5 × R2C6
- R1C1 × R1C2
- R4C2 × R5C2

**Logical walkthrough**

1. R1C2 = moon. × requires opposite symbols.
2. R1C3 = sun. Row 1 cannot contain three identical symbols together.
3. R1C5 = sun. × requires opposite symbols.
4. R1C6 = moon. Row 1 needs 3 suns and 3 moons.
5. R2C1 = moon. × requires opposite symbols.
6. R2C6 = sun. Column 6 cannot contain three identical symbols together.
7. R2C5 = moon. × requires opposite symbols.
8. R4C2 = moon. Row 4 cannot contain three identical symbols together.
9. R2C2 = sun. Column 2 needs 3 suns and 3 moons.
10. R3C2 = sun. Column 2 needs 3 suns and 3 moons.
11. R4C5 = moon. Row 4 cannot contain three identical symbols together.
12. R3C5 = sun. Column 5 cannot contain three identical symbols together.
13. R4C6 = moon. Row 4 needs 3 suns and 3 moons.
14. R5C2 = sun. × requires opposite symbols.
15. R5C4 = sun. Row 5 cannot contain three identical symbols together.
16. R3C4 = moon. Column 4 cannot contain three identical symbols together.
17. R2C4 = sun. Column 4 cannot contain three identical symbols together.
18. R2C3 = moon. Row 2 cannot contain three identical symbols together.
19. R5C6 = sun. Column 6 cannot contain three identical symbols together.
20. R5C1 = moon. Row 5 needs 3 suns and 3 moons.
21. R6C4 = moon. Column 4 cannot contain three identical symbols together.
22. R6C3 = sun. Row 6 cannot contain three identical symbols together.
23. R3C3 = moon. Column 3 needs 3 suns and 3 moons.
24. R3C1 = sun. Row 3 needs 3 suns and 3 moons.
25. R6C1 = moon. Column 1 needs 3 suns and 3 moons.
26. R6C5 = sun. Row 6 needs 3 suns and 3 moons.
27. R6C6 = sun. = requires matching symbols.

**Solution**

```
S M S M S M
M S M S M S
S S M M S M
S M S S M M
M S M S M S
M M S M S S
```
