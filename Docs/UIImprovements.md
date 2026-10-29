# Soluna interface and play-flow improvements

| Request | Implemented behavior |
|---|---|
| Recognizable moon | Crescent mesh formed by intersecting circular arcs, with an inward cutout and joined tips. The sun is unchanged. |
| Avoid a red flash while cycling | Rule feedback waits for a 0.65-second pause after input and stays suppressed during an active drag. A second tap resets the delay. Hint can check a persistent error immediately, without a credit charge. |
| Distinct home screen | Shared violet/gold light and dark palettes across home and gameplay, sun/crescent identity, a compact Continue/Daily/Calendar row, and a winding level road. |
| 50-level phases | Ten roads with exactly 50 levels each. A key overview shows all phases. Every preceding phase must be completed before the next unlocks; existing wins and replay remain. |
| Clearer rules | Visual examples show balanced rows and columns, invalid triples versus valid pairs, matching/opposite links, and the tap cycle. Strategy tips remain for advanced chapters. |
| Old-game cleanup | No Queens gameplay references remain in the runtime code. Removed unused hint-error/group collections, the unused rewarded timestamp, and the old 500-tile grid implementation. Input, rendering, ads and other referenced shared systems are retained. |
| More visible signs | 8×8 link glyphs grow from 26 to 34 design pixels; smaller boards from 30 to 38. Badges use a narrower relative margin, with fixed-clue corner dots clear of vertical signs. |
| Help/action spacing | Help and Undo/Clear/Hint have separate rows with a visible gap. Ad privacy is available inside Settings. |
| Completion ads | Eligible from level 2 when either 60 seconds have passed since a shown fullscreen ad OR two levels have completed. Unavailable/failed ads retain the opportunity for the next completion. Interstitials preload early and reload after use; failed loads retry after 60 seconds. Banner space is reserved only after it has loaded. |
| Action icons | Home, Settings, Undo, Clear, Hint and Help have consistent vector icons that do not depend on emoji fonts. |
| Phone Back | Escape/Android Back, or controller Cancel, closes the top modal first and otherwise returns gameplay to Home. The live keyboard path was tested in Play mode. |

All 500 puzzle JSON files and their metadata remain unchanged. Saved boards, stars, time records, daily challenges, audio/haptics, rewarded hint credits, Undo and undoable Clear remain.

## Verification

- Standalone C# campaign/ad/phase checks: `Docs/runtime-validation.txt`.
- Focused redesign, cadence, banner restoration, phase keys, geometry and delayed-feedback checks: `Docs/redesign-validation.txt`.
- Live input navigation: `Docs/navigation-validation.txt`.
- Full campaign UI checks and all ten roads: `Docs/unity-validation.txt`.
- Portrait captures: `Docs/Previews/redesign-*.png`.

Editor/development builds use test ads. The Android player sources were compiled with `UNITY_EDITOR` removed, so the native SDK paths were checked as well. No Android phone was attached during this run; live banner/interstitial delivery and AdMob no-fill behavior still require a physical-device test. SDK errors are logged with `Soluna ads:` and `Soluna banner:` prefixes. See [ad implementation details](Ads.md) and [Google's interstitial lifecycle guidance](https://developers.google.com/admob/unity/interstitial).

## Theme and play-experience follow-up

- One semantic color palette now covers both screens and overlays. The saved Dark mode toggle applies immediately without reloading the board or clearing Undo.
- Continue, Daily Orbit and Calendar share a 160px-high row; the road gains 160px of vertical space.
- Cell symbol bounds increased from 63% to 84% (33% larger). Fixed labels became 8px corner dots; fixed backgrounds remain subtly tinted.
- Placement animations remain, but placement sounds are removed. A newly valid complete row or column plays one chime per board change; unchanged lines do not repeat. Puzzle completion uses the celebration without a competing line chime.
- Five consecutive offline completions require a connection via a Retry dialog. The count persists across scenes/restarts; successful HTTPS connectivity resets it. Failed Retry keeps progress and re-enables the button. No-fill is independent of this check.
- `Docs/experience-validation.txt` records real Play-mode sound and connection-service checks. Network outcomes are simulated in this deterministic test; native airplane-mode/restored-data behavior remains a phone check.

Connectivity uses a bounded HTTPS request rather than the network-type flag, following [Unity's reachability caveat](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application-internetReachability.html).
