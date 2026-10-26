# Tango — working title

A portrait Unity sun-and-moon logic game, rebuilt from the previous game's shared systems. Recommended final name: **Soluna** (availability has not been checked).

Open `Assets/Scenes/Landing_Page.unity` in Unity **6000.3.26f1** and press Play. The scene bootstrap builds the new home and gameplay UI. **10 playable levels are implemented; the campaign target is 500.** Levels 11–500 are not populated or presented as playable.

## Opening puzzle designs

[Detailed level ideas, starting grids, links, solutions, and step-by-step deductions](Docs/OpeningLevels.md). The original boards are in `Assets/Resources/TangoLevels/`. The opening sequence covers balance, pairs, gaps, matching links, the transition from 4×4 to 6×6, opposite links, crossing deductions, and a combined finale. Difficulty labels are provisional until human playtesting.

Rules follow [LinkedIn's Tango rule description](https://www.linkedin.com/help/linkedin/answer/a6861672/):

- Every cell contains a sun or a moon.
- Every row and column has equal numbers of each symbol.
- Three identical consecutive symbols are forbidden horizontally and vertically.
- `=` links require matching symbols; `×` links require opposite symbols.

There is no additional requirement that rows or columns be different. The boards are original; no LinkedIn puzzle data is used.

## Controls and retained features

Tap cycles **empty → sun → moon → empty**. Gray cells labeled FIXED are immutable. Drag paints the next value from the starting cell across editable cells; one Undo reverses the whole stroke. Undo and undoable Clear stay free. Clear keeps clues.

Hints highlight a faded symbol and explain a deduction from the rules, without using the stored solution or changing the board. Incorrect and contradictory boards receive free guidance. Repeated hints on an unchanged board are free. Levels 1–4 have free hints; from level 5 a new actionable hint costs one credit. Voluntary rewarded ads grant three credits. Banners begin at level 1; completion interstitials begin at level 6 with a 60-second fullscreen gap. Consent/privacy UI and native ad integrations remain. This build uses **test ad units and test app IDs**, with copied production units cleared.

Saved boards, revision checking, level unlocking, replay, stars, best times, audio, animation, optional haptics, settings, native sharing, reminder scheduling, and the daily calendar/streak systems remain. Tango uses its own save namespace. Daily mode currently rotates the same ten new boards, repeating every ten days; a separately authored daily catalog is future work.

Sharing omits a store link until a new destination is configured. Android/iOS build helpers and native share/tracking bridges remain. The temporary package identifier is `com.herma.tangogame`. Configure the new app's signing, store entry, production ads, and public URLs for release. Copied release upload scripts, puzzle datasets, authoring reports, and screenshots have been removed. App and reminder icons now show sun/moon geometry.

## Validation and authoring

Run `python3 Tools/Authoring/generate_opening.py` to deterministically regenerate the 10 levels and detailed design document. The independent Python search checks exactly one solution and a complete walkthrough using direct rule deductions. `python3 Tools/Authoring/generate_identity.py` regenerates the geometric icons.

Unity menu **Tools → Tango → Validate Opening Campaign** independently checks every level using the runtime C# rules and exercises immutable clues, cycle/Undo/Clear, drag, saves, conflicts, hints, ad policy, and daily rotation. **Preview and Check Opening Screens** additionally solves representative boards through their actual UI buttons and renders portrait previews. Test preferences are restored afterward.

For a closed project:

```sh
Unity -batchmode -projectPath "$PWD" \
  -executeMethod Tango.Editor.TangoValidation.Preview -quit -logFile /tmp/tango.log
```

Run `python3 Tools/Authoring/check_runtime.py` to check the actual C# puzzle engine with the Unity-bundled .NET compiler, using only file-loading shims. This path does not require an editor license. Results are in `Docs/runtime-validation.txt`.

Reports are in `Docs/opening-validation.json` and `Docs/unity-validation.txt` when Unity validation has run. Preview PNGs are in `Docs/Previews/`.
