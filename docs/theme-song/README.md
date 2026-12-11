# Who Comes Down the Road -DnDGen.EncounterGen Theme-

[![Who Comes Down the Road album art](cover.png)](https://suno.com/s/6bLd9WlrRIXuNcHG)

The DnDGen.EncounterGen theme song: a slow crossroads blues for the encounter, because an encounter isn't always a fight.
It is the crossroads where you read the signposts, choose your way, and meet whoever comes: a doctor, a friend, a foe, or someone to talk your way around.
Its lyrics come from the [DnDGen.EncounterGen README](https://github.com/DnDGen/DnDGen.EncounterGen/blob/main/README.md), sung in plain English,
and the crossroads is *Enge Nocturne*, EncounterGen's leitmotif from the [DnDGen main theme](https://github.com/DnDGen/.github/blob/main/theme-song/README.md).

**Listen on [Suno](https://suno.com/s/6bLd9WlrRIXuNcHG).**

## Updating

This song follows the [DnDGen.EncounterGen README](https://github.com/DnDGen/DnDGen.EncounterGen/blob/main/README.md).
Every pull request that changes the README gets a song check:

1. If the change rewords or removes a phrase in the Sources table below, the song needs updating.
   The tests catch this one: they fail and list every quoted phrase that is no longer in the README.
2. Otherwise, if the change alters the README's high-level ideas or vibe, the song needs updating.
3. Otherwise, it doesn't. Changes to the README's Theme Song badge or section never need a song update.

When the song needs updating, it happens in the same pull request:

1. The contributor updates the Lyrics and Sources here to match the new README.
   Names are sung as words, never as code. Keep the verse form (the line, the line again, then the answer).
2. The maintainer makes the new song in Suno:
   - **Cover the current song**, so the theme stays recognizably the same song as it evolves.
   - Use the Title, Style, and Lyrics from this page. **Leave the Style as it is**: only the lyrics change.
   - **Turn Variety all the way down**, so Suno keeps to the Style instead of straying from it.
   - Pick the take. The new take replaces the old one.
   - **Publish it**, so anyone with the link can find and hear it.
3. The maintainer updates the Suno link here and in the README, and adds anything learned to the Suno Notes.

## Title

```
Who Comes Down the Road -DnDGen.EncounterGen Theme-
```

## Style

```
Slow Delta blues, twelve-bar, one man alone on a back porch at dusk. A mellow, dry, conversational male blues singer, close to the microphone and unhurried, sings each line and a bottleneck slide guitar on an acoustic resonator answers it, line by line. A stomping foot on wooden boards keeps a steady, lazy pace, with a low thumbed bass string underneath. A reedy harmonica takes the first twelve-bar break alone, the slide guitar takes the second, and the two trade phrases and play together for the third. Loose tuning, bent and held notes, plenty of space between the lines. Warm, dry, intimate, recorded live in one take with a little porch room tone and crickets.
```

## Lyrics

```
[Intro - slow twelve-bar blues, a lone slide guitar and a stomping foot]

[Verse 1 - the slide guitar answers each line]
Well, I'm standing at Enge Nocturne, the crossroads in the night
Yes, I'm standing at Enge Nocturne, the crossroads in the night
An encounter is whatever you run into, and it's not always a fight

[Verse 2 - the slide guitar answers each line]
Well, you might meet a doctor on a quiet city street
Yes, you might meet a doctor on a quiet city street
Or a creature that may help you, distract you, or bring you to defeat

[Instrumental Break - the harmonica takes twelve bars alone over the stomping foot]

[Verse 3 - the slide guitar answers each line]
Well, the signposts at the crossroads ask me where I might be bound
Yes, the signposts at the crossroads ask me where I might be bound
Environment, temperature, time of day, allow aquatic or underground

[Verse 4 - the slide guitar answers each line]
Well, I can filter by creature type, like undead or magical beast
Yes, I can filter by creature type, like undead or magical beast
An encounter must include one of that kind, at the very least

[Verse 5 - the slide guitar answers each line]
Well, some combinations have no encounter, and that can break the road
Yes, some combinations have no encounter, and that can break the road
Always validate first, come on now, it's the least that could be owed

[Instrumental Break - the slide guitar takes twelve bars alone over the stomping foot]

[Verse 6 - the slide guitar answers each line]
Well, every encounter has a level, from one up to twenty-nine
Yes, every encounter has a level, from one up to twenty-nine
Rated Very Easy to Overpowering, but Challenging would be just fine

[Verse 7 - the slide guitar answers each line]
Well, I see big groups and the solitary, creatures by me they scoot
Yes, I see big groups and the solitary, creatures by me they scoot
Full characters and their loadout, and treasure for me to loot

[Verse 8 - the slide guitar answers each line]
Well, we got a module loader, and it loads all the dependencies
Yes, we got a module loader, and it loads all the dependencies
Then Ninject gives them to you, constructing everything it sees

[Instrumental Break - the harmonica and the slide guitar trade phrases, then play together over the stomping foot for the last four bars, building to the finale]

[Verse 9 - the slide guitar answers each line, the last verse swells to a big blues finish]
Well, it's all here at Enge Nocturne, where encounters wait for you
Yes, it's all here at Enge Nocturne, where encounters wait for you
Go on, pick a place now, and see what this generator can do

[Outro - the slide guitar plays one last slow turnaround and the stomping foot stops]
```

*Enge Nocturne* is the crossroads, and the crossroads is EncounterGen itself: the signposts are its parameters and the road it picks is the encounter. It is also EncounterGen's leitmotif from the main theme, so the leitmotif is where the song begins and where it ends.

## Sources

| Lyric | From the README |
|---|---|
| Well, I'm standing at Enge Nocturne, the crossroads in the night<br>Yes, I'm standing at Enge Nocturne, the crossroads in the night | Not from the README: the song's setting, named for Enge Nocturne, EncounterGen's leitmotif from the DnDGen main theme |
| An encounter is whatever you run into, and it's not always a fight | Introduction: "An encounter is whatever the party runs into: a fight, but also a doctor in a civilized town, a missionary on the road, or a creature that might trade, help, or be talked around." |
| Well, you might meet a doctor on a quiet city street<br>Yes, you might meet a doctor on a quiet city street | Introduction: "An encounter is whatever the party runs into: a fight, but also a doctor in a civilized town, a missionary on the road, or a creature that might trade, help, or be talked around." |
| Or a creature that may help you, distract you, or bring you to defeat | Introduction: "An encounter is whatever the party runs into: a fight, but also a doctor in a civilized town, a missionary on the road, or a creature that might trade, help, or be talked around." |
| Well, the signposts at the crossroads ask me where I might be bound<br>Yes, the signposts at the crossroads ask me where I might be bound | Use: "Describe the encounter you want with `EncounterSpecifications`, check it with `IEncounterValidator`, and pass it to `IEncounterGenerator`:" |
| Environment, temperature, time of day, allow aquatic or underground | Specifications: "The environment, from `EnvironmentConstants`. Empty by default", "The temperature, from `EnvironmentConstants.Temperatures`. Empty by default", "The time of day, from `EnvironmentConstants.TimesOfDay`. Empty by default", "Also allows aquatic encounters in a non-aquatic environment. False by default", and "Also allows underground encounters in a non-underground environment. False by default" |
| Well, I can filter by creature type, like undead or magical beast<br>Yes, I can filter by creature type, like undead or magical beast | Constants: "The 15 creature types for `CreatureTypeFilters`, such as `Undead` and `Magical Beast`" |
| An encounter must include one of that kind, at the very least | Specifications: "Creature types, from `EncounterCreatureConstants.Types`. When there are any, an encounter must include at least one of them. Empty by default, and must not be null" |
| Well, some combinations have no encounter, and that can break the road<br>Yes, some combinations have no encounter, and that can break the road | Use: "Always validate first if the specifications come from a user: some combinations, especially with creature type filters, have no encounters, and `Generate` throws an `ImpossibleEncounterException` for them." |
| Always validate first, come on now, it's the least that could be owed | Use: "Always validate first if the specifications come from a user: some combinations, especially with creature type filters, have no encounters, and `Generate` throws an `ImpossibleEncounterException` for them." |
| Well, every encounter has a level, from one up to twenty-nine<br>Yes, every encounter has a level, from one up to twenty-nine | Specifications: "A constant: 1, the lowest level any encounter has" and "A constant: 29, the highest level any encounter has" |
| Rated Very Easy to Overpowering, but Challenging would be just fine | Encounter: "Difficulty compares an encounter level to `TargetEncounterLevel`: 5 or more below is `Very Easy`, 1 to 4 below is `Easy`, equal is `Challenging`, 1 to 4 above is `Very Difficult`, and 5 or more above is `Overpowering`." |
| Well, I see big groups and the solitary, creatures by me they scoot<br>Yes, I see big groups and the solitary, creatures by me they scoot | Encounter: "The encounter that was chosen, one of `EncounterConstants`, such as `Doctor [Level 3 Adept] (Solitary)`. Null by default" and "How many of the creature are in the encounter. 0 by default" |
| Full characters and their loadout, and treasure for me to loot | Introduction: "EncounterGen picks the creatures, rolls how many there are, generates full characters for any that are NPCs, and generates their treasure." |
| Well, we got a module loader, and it loads all the dependencies<br>Yes, we got a module loader, and it loads all the dependencies | EncounterGenModuleLoader: "Loads EncounterGen, and its dependencies, into a Ninject kernel." |
| Then Ninject gives them to you, constructing everything it sees | Getting the Generators: "Load the modules into your Ninject kernel with `EncounterGenModuleLoader`, then ask the kernel for them:" |
| Well, it's all here at Enge Nocturne, where encounters wait for you<br>Yes, it's all here at Enge Nocturne, where encounters wait for you | Not from the README: the song's closing, back at Enge Nocturne, where the song began |
| Go on, pick a place now, and see what this generator can do | Introduction: "Generate random Dungeons & Dragons encounters" |

## Suno Notes

First generation: a fresh generation that Samples the main theme's "Rogante Marendor" snippet (3:00.0 to 3:17.1) with Variety all the way down, per the main theme's [New Theme Songs](https://github.com/DnDGen/.github/blob/main/theme-song/README.md#new-theme-songs). It made two takes of about 4:49 and 4:47. **Version 1 is the song**: version 2 brought in the strings from the main theme, so it was less cleanly blues, and the plainer blues instrumentation of version 1 contrasts better with the Sample.

### What the first generation showed

- **Length was not a concern.** Both takes ran under five minutes, so my 9 to 10 minute estimate was about twice too long. Nine verses and three breaks fit with room to spare.
- **The Sample colours the music, not the genre.** Version 1 loses a little of the normal blues feel, but the voice, the lyric structure and the instruments carry it. The main theme's tune comes through the harmonica break and the outro (the guitar plucks the main theme's arpeggios, and a fiddle-like string holds the long vocal line).
- **The breaks work as signposts for dynamics.** Suno gives each verse its own level: verse 4 is subdued, verse 5 grows, verse 6 quiets after the second break, verse 7 gets a stomp and clap that suits the creatures scooting by, and verse 8 grows again.
- **The guitar did not take the lead in the second break.** The harmonica is still there, so "the slide guitar takes twelve bars alone" is not fully followed. It still sounds good.
- **The third break is the highlight.** The guitar goes all out and the harmonica runs arpeggios.
- **The voice** came out blues-and-country, a little like Chris Stapleton, so "mellow, dry, conversational" and "close to the microphone" work.
- **The answering guitar did not happen inside the verses.** The slide guitar named in every verse tag did not answer between the sung lines. Future songs that need an answering instrument should expect to restructure rather than add emphasis.
- **"Enge Nocturne" was sung like the name of a small Southern town that was given a German name by its settlers, not like German.** Suno pronounced all the other words well, including "Ninject" and "NPCs".
- **The finale did not swell.** Verse 9 comes in quiet after the break, with no stomp and a single plucked guitar string, though its tag asks for a big blues finish. If it is revised, try moving the swell into the Style, or into the third break's tag, as TreasureGen and RollGen did with their unfulfilled cues, before adding emphasis to the verse tag.

### Genre choices and assumptions

What the sources say, and where this draft goes beyond them. **Researched** means a source describes it; **assumed** means it is my reading or a house pattern, for review.

**What "crossroads blues" is.** I found nothing that defines it as a musical form of its own. It is the blues (below) plus a lyric theme: a lone traveler at a crossroads, at dusk, with a chance meeting, a bargain, or desperate loneliness. Johnson's "Cross Road Blues" is read as a historical account of a Black man alone on a rural road at night, a metaphor, or the folklore, and Wald calls its feeling "a desperate loneliness that is the flip side of a traveler's freedom" ([Voices from the Gaps, Pitt](https://voices.pitt.edu/TeachersGuide/Unit7/CrossRoadBlues.htm); [PBS, The Blues: Crossroads](https://www.pbs.org/theblues/classroom/intcrossroads.html); [Shmoop, Cross Road Blues](https://www.shmoop.com/study-guides/cross-road-blues/songwriting.html)). So the sub-genre's pull here is the setting (a crossroads at night, the chance meeting) and the sound named in the Style, not a different lyric form. The Delta sound is an **assumption** about what listeners expect of the name.

- **Researched: the verse is three lines, AAB.** In a 12-bar blues a line fills four bars, returns for the next four, and a longer concluding line closes the last four ([Popular Music, Western Washington University](https://human.libretexts.org/Courses/Western_Washington_University/Popular_Music_(Smith)/01:_Readings/1.03:_The_Blues); [PBS, The Blues: 12-bar form](https://www.pbs.org/theblues/classroom/essays12bar.html)). The Style no longer says so, because the lyrics already show it.
- **Researched: the third line rhymes.** "Cross Road Blues" is described as two antecedents followed by a rhyming consequent ([Pitt](https://voices.pitt.edu/TeachersGuide/Unit7/CrossRoadBlues.htm)). Rhymes: night/fight, street/defeat, bound/underground (slant), beast/least, road/owed, twenty-nine/fine, scoot/loot, dependencies/sees (slant), you/do. Each verse has its own rhyme.
- **Researched: the repeat is varied and keeps its final word.** The second line swaps its first word ("Well," then "Yes,").
- **Researched: strict form is not a rule even in the model song.** Johnson's verses run 14 to 15 bars, not 12, and the progression is often implied rather than stated ([Wikipedia](https://en.wikipedia.org/wiki/Cross_Road_Blues); [Songfacts](https://www.songfacts.com/facts/robert-johnson/cross-road-blues)). So the song's twelve-bar claim in the tags is a target, not something the genre demands.
- **Researched: the form is strophic.** No chorus or bridge, just a run of verses; choruses and bridges are departures ([Carter, Music Theory Online](https://www.mtosmt.org/issues/mto.25.31.1/mto.25.31.1.carter.php)). So the usual "return to the chorus" advice doesn't apply.
- **Researched, but thinly: how many verses.** Johnson recorded the song twice; the second take dropped the first take's fifth verse, so the model song is four or five verses, with no mention of a solo break ([Wikipedia](https://en.wikipedia.org/wiki/Cross_Road_Blues)). Nine verses is therefore long for the genre. I found no source that lists the instrumental breaks of a crossroads blues, so the three breaks are **assumed**. The first two split the song into three sections: the setting (verses 1 and 2), what you ask for (verses 3 to 5), and what you get (verses 6 to 8), then a third break and the finale. The variety is meant to come mostly from the content shifting each verse (the place, the doctor, the signposts, the creature types, the validation, the level, the crowd on the road), not from the music. If a take drags, cut verse 8 first, then one of the breaks; if it feels flat, the breaks are the first place to add something.
- **Researched: the crossroads is a place for chance meetings.** The legend of meeting a stranger or the devil there belongs to Southern and Delta folklore, and was told of Tommy Johnson before Robert Johnson ([Mississippi Encyclopedia](https://mississippiencyclopedia.org/entries/crossroads-myth/); [Ted Gioia](https://tedgioia.substack.com/p/the-real-story-of-blues-legend-robert)). The song itself has no devil, so this song takes the setting, not the bargain. There is no stranger here: the crossroads is EncounterGen, and the signposts are what you choose.
- **Assumed: the guitar answers each sung line.** No source found. It is how I know blues to work, and it is why the Style and each verse tag name the slide guitar. The verse tags say only that, since Suno already sings the lyrics; the contrast is the point.
- **Assumed: line length.** Blues lines are loose about syllables. A lines run 10 to 14 syllables and B lines run longer, 12 to 17.
- **Assumed: plain English.** Conversational ("Well," "Yes,") but standard grammar, no "ain't".
- **Assumed: the leitmotif opens and closes the song.** *Enge Nocturne* is the crossroads in verse 1 and again in the outro. The main theme glosses it as "a narrow pass at night: an ambush". The Leitmotifs row may want a new meaning, such as "a narrow pass at night, where you meet whoever comes". Yours to decide.
- **Assumed: the signposts.** The README says nothing of signposts. They stand for the Specifications the caller sets (environment, temperature, time of day, and whether to allow aquatic and underground); the signs ask "where I might be bound".
- **Assumed: the verse order.** Three sections, each closed by an instrumental break, and a finale. The setting: the crossroads and the examples of an encounter (verses 1 and 2). What you ask for: the signposts, the creature type filters, and validating first (verses 3 to 5). What you get: the level and difficulty of the encounter, the creatures and how many, and the module loader and Ninject behind it (verses 6 to 8). Strictly only verses 6 and 7 are outputs; verse 8 is technical detail, so that grouping is debatable. Verse 6 sings the level of the generated encounter and its difficulty against the party, not the level you ask for. Verse 9 is the finale.
- **Choice: vibes over technical detail, with one exception.** The song mostly sings the user experience, the contract, and leaves out the runtime version and NuGet. Verse 8 is the exception, at the maintainer's request. It does not name the dependencies (RollGen, TreasureGen, CharacterGen, and later CreatureGen), so it survives them changing; it sings that a module loader loads them and Ninject constructs everything. Naming them by their leitmotifs from the main theme (Grollen, Argenteus Re, Erchant Grace) was the alternative; I leaned away from it because three more foreign words risk being mispronounced, and CreatureGen would need a fourth. Verse 8 is the first to cut or rewrite.
- **Assumed: the ending.** I found no genre convention of a spoken or sung outro line. Blues endings are musical: a turnaround, or a last ending lick played after the final verse ([Guitar World](https://www.guitarworld.com/lessons/learn-five-classic-blues-turnarounds-bars-11-and-12-delta-blues-style); [Dummies](https://www.dummies.com/article/academics-the-arts/music/instruments/guitar/adding-intros-turnarounds-and-endings-to-the-12-bar-blues-progression-198092/)). So the earlier sung outro line was my invention and is gone. Verse 9 is a last AAB verse that bookends *Enge Nocturne*, and the outro is the guitar's turnaround and a stop. I found nothing on a lyric refrain or "repeat the last line" ending, so the verse's big finish is **assumed**.
- **Assumed: the instrumental breaks.** The first is the harmonica and the second is the slide guitar, since the slide guitar is the song's lead voice and the harmonica is the lighter colour. A third, shorter break (about eight bars) before verse 9 has the two trading phrases and then playing together, so the finale stands out and the two have a payoff after their solos. No new instrument, to keep the one-man porch setting. The Style names all three. It is the maintainer's idea; nothing researched backs break placement.

## Album Art

[cover.png](cover.png) is rendered from [cover.html](cover.html), which you can open in any browser.
To render it again at 1500 × 1500, from this folder:

```
msedge --headless --hide-scrollbars --allow-file-access-from-files --window-size=1500,1500 --screenshot=cover.png cover.html
```

If Edge reads `cover.html` as a web address, pass it as a full `file:///` URL instead.

- It is the main theme's [cover](https://github.com/DnDGen/.github/blob/main/theme-song/cover.html), recoloured for dusk at a crossroads.
  The d20 is the last light of the day, and the ghost copies behind it are its tumble toward the place where two roads meet.
  The title is the song's, *Who Comes Down the Road*.
- The d20 is the dndgen.com loading spinner, from [DnDGen.Web](https://github.com/DnDGen/DnDGen.Web/blob/main/dndgen-web/src/assets/loadingDice.svg), originally from [a gist by hperantunes](https://gist.github.com/hperantunes/f4c2fd407c2ea74c6c9d).
- The title is set in [Cinzel](https://github.com/NDISCOVER/Cinzel), included as [Cinzel.ttf](Cinzel.ttf) under the [SIL Open Font License](Cinzel-OFL.txt).
