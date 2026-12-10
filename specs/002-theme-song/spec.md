# Feature Specification: EncounterGen Theme Song

**Created**: 2026-12-11 | **Status**: Draft, waiting on the Suno link

EncounterGen gets its theme song, following the DnDGen
[theme song procedure](https://github.com/DnDGen/.github/blob/main/theme-song/README.md#new-theme-songs).
The Soundtrack Plan proposed "epic battle theme", but an encounter is not always a fight (a doctor in a
civilized town, a friendly party, a diplomatic way out of trouble), and combat is the job of the future
BattleGen. The genre is now a **crossroads blues**, in English: the chance meeting with a stranger.

## What is here

- `docs/theme-song`: the record (title, style, lyrics, sources, Suno notes, album art), including which lyric
  and structure choices come from the genre research and which are assumptions.
- The README's Theme Song badge and section, and the tests for them and for the record
  (`Docs/ThemeSong/ReadmeTests.cs`, and the theme song tests in `ReadmeTests.cs`).
- `dnd-gen-github-soundtrack.patch`: the DnDGen/.github change (the profile's Soundtrack table and the
  Soundtrack Plan row). Check it with `git apply --check`, then apply it in a pull request to DnDGen/.github.

## Finishing

`SUNO_LINK` stands in for the Suno link in the record, the README, and the patch. Four tests fail until it is
replaced with the published song's link; that is the signal the song isn't done.
