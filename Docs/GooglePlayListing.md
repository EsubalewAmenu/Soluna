# Google Play listing — Soluna

Prepared for the current Android release: `com.herma.solunagame`, version 1.0.0 (1), 160 playable levels.

## Organization and contact

- App type: Game
- Category: Puzzle
- Tag: Puzzle.
- Support email: datascienceplc@gmail.com (confirmed by the developer).
- Support website: https://datascienceplc.com (existing Console value retained).
- Phone: optional; leave empty unless the developer supplies a public app-support number.

## Main store listing — English

### App name

Soluna

### Short description

Balance suns and moons in relaxing logic puzzles with clear rules.

### Full description

Find the balance between sun and moon in Soluna, a puzzle game built around a few simple rules and thoughtful deductions.

Fill each empty cell with a sun or a moon. Every row and column needs an equal number of each, and three identical symbols cannot appear consecutively. Matching and opposite links add another layer: = means two neighbors match, while × means they must be different.

START SMALL, THINK BIGGER
Explore 160 levels across 4×4, 6×6, and 8×8 boards. The opening puzzles introduce the rules step by step, then combine them into longer chains of reasoning. Every puzzle has one solution and can be solved using deductions from the rules.

PLAY AT YOUR OWN PACE
Tap to cycle through symbols or drag across cells to fill several at once. Undo a move, clear editable cells while keeping the starting clues, and return to saved progress when you are ready.

UNDERSTAND YOUR NEXT MOVE
Hints highlight a suggested symbol and explain the logic behind it. Early levels introduce hints for free. Later levels use hint credits, with optional rewarded ads available to earn more.

RETURN AND IMPROVE
Unlock the campaign as you play, replay completed levels, collect stars, and improve your best times. Adjust sound, motion, and haptics to suit your preferences.

Soluna contains ads, including optional rewarded ads for hint credits.

## Upload materials and Console status

- Existing app icon: `Assets/Art/SolunaIcon.png` (512×512 PNG).
- Four clean 1080×1920 RGB gameplay screenshots: `Docs/StoreListing/GooglePlay/phone-level-*.png`.
- Feature graphic: `Docs/StoreListing/GooglePlay/feature-graphic.png` (1024×500 RGB), with editable SVG source alongside it.
- Recreate screenshots using Unity menu **Tools → Soluna → Capture Google Play Screenshots**. This editor-only helper restores player preferences and does not change the runtime game.
- Recreate the vector feature graphic using `python3 Tools/Authoring/generate_store_graphic.py`, then render its SVG with sharp to an opaque RGB PNG.
- On 2026-10-27, saved the category as Game → Puzzle and applied the Puzzle tag. Verified the existing support email and website.
- Saved the English (United States) default listing with this copy, the icon, feature graphic and all four gameplay screenshots. Console confirmed **Ready to send for review**.
- Selected **Don't label assets** for these code/vector-rendered assets and unedited runtime captures. Automatic approval review rejected the attempted AI-label submission as potentially inaccurate; no AI-label declaration was submitted.
- Dashboard no longer shows the initial setup blockers and offers closed-test setup tasks. Screenshot: `Docs/StoreListing/GooglePlay/console-setup-complete.jpg`.
- Changes have not been sent to Google for review.
- Closed testing promotion is left to the developer.
