# Soluna

A portrait Unity sun-and-moon logic game.

Open `Assets/Scenes/Landing_Page.unity` in Unity **6000.3.26f1** and press Play. The scene bootstrap builds the new home and gameplay UI. **All 500 campaign levels are implemented and playable.**

## Campaign plan

[500-level idea table](Docs/Soluna500LevelIdeas.md) · [CSV table](Docs/Soluna500LevelIdeas.csv). All 500 rows are implemented, with exact boards, unique solutions and explained walkthroughs.

Regenerate the table with `python3 Tools/Authoring/plan_campaign.py`.

## Implemented puzzle designs

[Levels 461–500: final boards, opening proofs and full walkthroughs](Docs/Levels461-500.md). Gentle Crescent, Solar Assembly, Lunar Assembly and Perfect Balance complete the campaign. The finale combines anchored paths, linked-group budgets and legal-line agreement, then celebrates all 500 completed puzzles. Regenerate with `python3 Tools/Authoring/generate_levels_461_500.py`; it preserves levels 1–460.

[Levels 411–460: exact boards, opening proofs and full walkthroughs](Docs/Levels411-460.md). Small Eclipse introduces compact line comparisons; Distant Accord, Balanced Shadows, Few Clear Stars and Crossing Proofs expand path, budget and crossing-line reasoning. Regenerate with `python3 Tools/Authoring/generate_levels_411_460.py`; it preserves levels 1–410.

[Levels 361–410: exact boards, opening proofs and full walkthroughs](Docs/Levels361-410.md). Shorter Night offers ten 6×6 recovery puzzles. Linked Balance, Endpoint Truth, Pattern Exchange and Starlit Weave combine group budgets, anchored paths and line agreement on 8×8 boards. Regenerate with `python3 Tools/Authoring/generate_levels_361_410.py`; it preserves levels 1–360.

[Levels 311–360: exact boards, opening proofs and full walkthroughs](Docs/Levels311-360.md). Five 8×8 chapters cover group reservations, longer mixed paths, asymmetric clues, line agreement and crossing proof routes. Broken Symmetry uses a half-turn clue mask with one missing clue; symbols still follow only the published rules. Regenerate with `python3 Tools/Authoring/generate_levels_311_360.py`; it preserves levels 1–310.

[Levels 261–310: exact boards, opening proofs and full walkthroughs](Docs/Levels261-310.md). Quota Reservations and Measured Contrast add explained linked-group budgets and anchored path parity. Shared Certainty and Double Horizons use legal-line agreement; Return to Dusk provides ten 6×6 recovery puzzles. Regenerate with `python3 Tools/Authoring/generate_levels_261_310.py`; it preserves levels 1–260.

[Levels 211–260: exact boards, opening proofs and full walkthroughs](Docs/Levels211-260.md). Compact Interlude uses 6×6; four later chapters use 8×8. Candidate Lines (251–260) requires legal-line pattern agreement, now explained by the hint engine without consulting the answer. Regenerate with `python3 Tools/Authoring/generate_levels_211_260.py`; it preserves levels 1–210.

[Levels 161–210: exact boards, opening proofs and full walkthroughs](Docs/Levels161-210.md). Five 8×8 chapters cover perimeter pairs, interior gaps, matching arcs, opposite paths, and four-of-each counts. Regenerate with `python3 Tools/Authoring/generate_levels_161_210.py`; it preserves levels 1–160.

[Levels 111–160: exact boards, opening proofs and full walkthroughs](Docs/Levels111-160.md). Levels 151–160 introduce 8×8 boards with four suns and four moons per line. Regenerate this batch with `python3 Tools/Authoring/generate_levels_111_160.py`; it preserves levels 1–110.

[Levels 61–110: exact boards, opening proofs and full walkthroughs](Docs/Levels61-110.md). Regenerate this batch with `python3 Tools/Authoring/generate_levels_61_110.py`; it preserves levels 1–60.

[Levels 11–60: exact boards, opening proofs and full walkthroughs](Docs/Levels11-60.md). Regenerate this batch with `python3 Tools/Authoring/generate_levels_11_60.py`; it preserves the original 10 boards.

[Detailed level ideas, starting grids, links, solutions, and step-by-step deductions](Docs/OpeningLevels.md). The original boards are in `Assets/Resources/SolunaLevels/`. The opening sequence covers balance, pairs, gaps, matching links, the transition from 4×4 to 6×6, opposite links, crossing deductions, and a combined finale. Difficulty labels are provisional until human playtesting.

Rules follow [the reference game’s rule description](https://www.linkedin.com/help/linkedin/answer/a6861672/):

- Every cell contains a sun or a moon.
- Every row and column has equal numbers of each symbol.
- Three identical consecutive symbols are forbidden horizontally and vertically.
- `=` links require matching symbols; `×` links require opposite symbols.

There is no additional requirement that rows or columns be different. The boards are original; no LinkedIn puzzle data is used.

## Controls and retained features

The home screen presents ten winding, 50-level phase roads. Complete all levels in a phase to unlock the next key; previous phases remain available for replay. The phase-key button opens the ten-phase overview.

Tap cycles **empty → sun → moon → empty**. Fixed clues use a subtle tinted cell and a small corner dot. Symbols use 84% cell bounds, giving 8×8 boards larger suns and crescents. Drag paints the next value from the starting cell across editable cells; one Undo reverses the whole stroke. Undo and undoable Clear stay free. Clear keeps clues. Rule conflicts appear after a 0.65-second pause, avoiding red flashes during a quick sun-to-moon cycle or an active drag. Hints can check errors immediately. Android Back/Escape dismisses the top modal, then returns gameplay to Home. Vector action icons, a crescent moon, larger link signs and visual rule cards keep the controls readable.

Hints highlight a faded symbol and explain a deduction from the rules, without using the stored solution or changing the board. Incorrect and contradictory boards receive free guidance. Repeated hints on an unchanged board are free. Levels 1–4 have free hints; from level 5 a new actionable hint costs one credit. Voluntary rewarded ads grant three credits. Banners begin at level 1. Completion interstitials are eligible from level 2 when either 60 seconds have passed since the last shown fullscreen ad OR two levels have been completed. An unavailable or failed ad retains the due opportunity for the next completion; gameplay never waits for a load. Consent/privacy UI and native ad integrations remain. Android release builds use the supplied **production AdMob app and unit IDs**. Editor and development builds use Google test units; iOS remains in test mode pending separate iOS IDs. [Ad configuration](Docs/Ads.md).

Saved boards, revision checking, level unlocking, replay, stars, best times, audio, animation, optional haptics, settings, native sharing, reminder scheduling, and the daily calendar/streak systems remain. Soluna uses its own save namespace. Daily mode currently rotates the 500 campaign boards, repeating every 500 days; a separately authored daily catalog is future work.

Sharing omits a store link until a new destination is configured. Android/iOS build helpers and native share/tracking bridges remain. The package identifier is `com.herma.solunagame`. Version **1.0.0**, Android version code **1**, and platform build numbers **1**. Configure this app’s signing, store entry, and public URLs for release. App and reminder icons now show sun/moon geometry.

## Validation and authoring

Run `python3 Tools/Authoring/generate_opening.py` to deterministically regenerate the 10 levels and detailed design document. The independent Python search checks exactly one solution and a complete walkthrough using direct rule deductions. `soluna_line_logic.py` independently enumerates legal line patterns for Candidate Lines; these sets and all new walkthrough steps are compared with the C# implementation. `soluna_group_logic.py` independently verifies linked-group budgets and anchored paths for levels 261 onward. Human difficulty calibration remains pending. `python3 Tools/Authoring/generate_identity.py` regenerates the geometric icons.

Unity menu **Tools → Soluna → Validate Campaign** independently checks every level using the runtime C# rules and exercises immutable clues, cycle/Undo/Clear, drag, saves, conflicts, hints, ad policy, and daily rotation. **Preview and Check Campaign Screens** additionally solves all 500 boards through their actual UI buttons and renders representative portrait previews. Test preferences are restored afterward. **Preview Redesign** checks phase keys, crescent geometry, visual help, icons, feedback timing, ad cadence and banner restoration. **Start Navigation Check** / **Finish Navigation Check** verify Back through the live input system without retaining test progress.

For a closed project:

```sh
Unity -batchmode -projectPath "$PWD" \
  -executeMethod Soluna.Editor.SolunaValidation.Preview -quit -logFile /tmp/soluna.log
```

Run `python3 Tools/Authoring/check_runtime.py` to check the actual C# puzzle engine with the Unity-bundled .NET compiler, using only file-loading shims. This path does not require an editor license. Results are in `Docs/runtime-validation.txt`.

Reports are in `Docs/opening-validation.json` and `Docs/unity-validation.txt` when Unity validation has run. Preview PNGs are in `Docs/Previews/`.

### Themes, completion audio, and connectivity

Home, gameplay, rules, calendar and settings share one violet/sun-gold palette. Settings → Dark mode switches the whole interface immediately and saves the preference. Continue, Daily Orbit and Calendar share one compact home row. Ad privacy is available in Settings when the consent SDK requires it.

Cell taps are silent. Newly valid, filled rows and columns play a short chime; the final move plays the level celebration instead. Settings → Completion sounds mutes both. Motion and completion haptics remain independent.

After five consecutive offline level completions, a saved-progress dialog requires internet and offers Retry connection. A bounded HTTPS connectivity check verifies an actual 204 response, with a second endpoint as fallback; Wi-Fi availability alone is insufficient. The counter survives app restarts. A successful check clears the counter and resumes ad preloading. Ad no-fill alone never triggers this dialog.

Verification: `Tools → Soluna → Preview Redesign` checks both themes and captures portraits. `Tools → Soluna → Check Themes Sound and Connection` tests actual AudioSource/coroutine/UI behavior in Play mode with deterministic online/offline outcomes and restores player preferences. `python3 Tools/Authoring/check_runtime.py` checks all 500 puzzles and the five-level policy. Test airplane mode and restored Wi-Fi/mobile data on a phone before release.
