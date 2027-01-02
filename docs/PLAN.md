# Plan

Each stage ends with something to look at and choose from.

## 1. A brute that stands still (done)

Three takes on body and style: hauler, glutton, stalker. Tom likes all of them, so all three stay.

## 2. The brutes move (done)

First the machinery, with the few clips every game needs, then the many. Each take moves in its own way.

- Walk cycles come from planted feet: the foot stays where it is on the ground, the body rides over it, the legs are solved from both. So `speed` in the file is exact and nothing slides. Weight shows as timing: long contact, a drop after each step, soft tissue and arms that follow late.
- Done: `Idle-loop`, `Walk-loop`, `Run-loop`, `Attack`, `Death`. In place, with `loop`, `speed`, `contact` and `heading` in `extras`.
- Done: more idles, sprint, sneak, stepping back and aside, turning, three attacks each, noticing, roaring, threatening, hit reactions, stagger, jump and landing, sleeping and waking, a second death, and one of its own for each take.
- Possible later: climbing, being carried off the ground, more of its own for each take.
- Done: playing clips in the app, and a check that measures sliding feet, and feet under the ground.
- Size changes timing: a giant swings its legs slower, by the square root of its height.

## 3. Aliens (done)

Moved forward at Tom's wish. Bodies that follow other rules: tripod, gaper, drifter, with light under the skin.

- Done: three takes, glow as an emissive texture, a night view. All limbs, fins, feelers and snouts are one kind of thing, a *stalk* (`AlienMaker.Grow`), so more bodies are cheap to add.
- Done: movements for all three (Tom likes all of them): gaits for three legs, a gallop on two big arms, hovering with fins and feelers that trail behind.
- Ideas for later: see-through skin, more of them in other shapes.

### Old ones (done)

Tom asked for Lovecraftian monsters. The family `old` (dreamer, brood, thicket) is grown by the alien maker and moved by the alien rig: `Bodies/Old.cs`, `AlienMaker.Old.cs`, `AlienMoves.Old.cs` and one file of movements each. Our own designs, in the spirit of the stories.

- New pieces that others can use: `Tentacle` with two rows of suckers, `Maw` (a round mouth anywhere on a body), `Writhe` and `Bow` for tentacles.
- Ideas for later: fish people for a harbour town, something that is mostly angles.

### The wailer (done)

The first of the family `ghoul`, after concept art that Tom brought: pale, starved, screaming. It shares limbs, rig and most fights with the brutes and has its own trunk, skull, open mouth, sinew, hair and gaits.

- New pieces that others can use: `Sinew` and `Raw` marks for skin, blotches, open hands on the ground, `HairSwing`, climbing.
- Not done from the art: hanging head first over a ledge. `Climb-loop` goes up a wall instead.
- Known: hair tips sink a few centimetres into the ground under its dead head; with the longest legs `Sprint` scrapes its knees through the ground by about 8 cm.

### The lasher (done)

A fourth alien: slim, hard shell, long tail, a head of our own design (wedge skull, three eyes a side, mandibles, a crest split in two and laid back). Two legs when it has time, all fours when it has none.

- New pieces that others can use: `Blade` and `Rod`, shell in belts (`Slick.Belts`), hands that are legs carried most of the time (`arm.Free`), a tail stiff enough to strike with (`Chain.Calm`).
- `check` now names the part that slides, and when.
- Known: it sleeps with its eyes open, it has no lids. With the longest legs `Death` pushes a knee 12 cm into the ground for a moment.

### The mauler (done)

The first of the family `beast`: a mutated bear, our own answer to "like the beast of an old game". Built by the alien maker (`AlienMaker.Mauler.cs`, `AlienMoves.Mauler.cs`).

- New pieces that others can use: `Pelt` (matted fur along a grain, bald patches, raw flesh, open bone), tufts, a jaw that spreads as it opens, standing up and dropping back.
- Known: the inside of the mouth is plain and has no tongue. With the shortest legs `Leap` and `Eat-loop` go 6 to 8 cm into the ground.

### Neck sliders and the war bear (done)

Every beast has a group "Neck and shoulders": `neck` (length), `nape` (thickness), `carry` (how high the head is), `muzzle`, `hump`, `slope` (fills the dips before and behind the hump, so that the back is one line), `front` (chest and front legs against rump and hind legs). At 0 they change nothing, not a byte of older recipes.

Take `mauler_war`: `AlienMaker.Harness.cs`. It starts with other values of the same sliders (see `Way_` in `AlienMaker.Mauler.cs`), so 0 is its own usual shape. A pronounced hump was tried and thrown out.

- New in `Workshop`: `Strap`, `Chain`, `Skull`, and `Covers`, which tells the coat where a plate lies so that fur does not grow through it. Finishes in `Straps.cs`.
- `AlienRig.Chain.Hangs`: a chain that wants to hang straight down instead of keeping its shape.
- Plates on a shin go by a shin alone, not by the whole leg: otherwise they run out onto the foot and into the ground.

### The mauler, half machine (done)

Take `mauler_biomech` of the family `beast`. The machine parts are a layer of their own, `Workshop.cs`: it only knows a skeleton, a list of parts and a skin to bolt things to, so any maker can use it. What the bear wears is in `AlienMaker.Machine.cs`, what it does with that in `AlienMoves.Machine.cs`.

- For others: `Turned` (anything round, also hollow), `Beam`, `Sheet` (a bent plate with four bolts), `Hammered` (a plate that follows every dent, for faces), `Band`, `Blade`, `Piston`, `Cable`, `Lens`; the finishes `Steel` (paint, rust, bolts, scratches, blood, fire behind it), `Hose` and `Lens`.
- `Pistons.Aim` turns both halves of each piston toward each other in every frame; a rig calls it last. So far only the alien rig does. The brutes, the wailer and others with their own rig need that one line.
- A finish can say how much metal it is (`Texel.Metal`, blue in the surface texture). `Body.Own` gives a single take sliders of its own.
- To wear it, another monster still needs its own list of what goes where.
- Known: the saw is slow for a saw, because thirty pictures a second show no more. With a much larger saw it cuts into the ground.

### Next, in Tom's order

1. Bugs for Lantern War, see below. All five are done: skitter, slinger, scorcher, brute and lantern moth, all also armored, the moth also with the wings of a bat. Not yet tried in the game: scorcher, brute, moth.
2. More sliders, at Tom's wish. Done (`Proportions.cs`): thickness, length and size of single parts for all monsters, next to the ones there were, and no slider has an end any more. They are put on the finished body, so texture layout and triangles never change. While parts are resized the rigs give way more (`_resized` in both rigs): feet that are too near push the body up, and the body stays above the ground in every movement. `Motion.Trouble` says what no longer holds.
   Known: a hauler or mauler whose arms are not of one length sinks when it runs; a brute (bug) with tiny feet or very thick legs sinks up to 35 cm when it dies; a moth with longer front wings sleeps up to 44 cm above the ground, lying on their tips.
   Also done: fur for any monster (`Fur.cs`), off unless asked for. It grows on the sculpted body after the levels are made and is stretched with it, so nothing else knows about it. It sways by itself in the app; games need a shader for it, and `docs/godot` has one (tried in Godot 4.0).
3. Biomechanical parts as a layer that other monsters can wear. Done, first on the bear: see above.
4. An undead variant of the bear.

### Bugs for Lantern War

A hive of insects that carry lamps. At 60 m you see the light first, so every kind has its own light, place and outline. The player often looks from above: back and top outline matter most.

- Together: hard overlapping plates in worn petrol teal (#12454A, ridges #338075), soft joints in dark plum (#332133), six jointed legs with knees above the back, amber light (#FF9424) through thin veined skin. No fur except on the moth, no faces with expressions, no cyan on living bugs, amber only on what lives.
- Up to 520 at once: one material, one texture set, four levels. The lamp has to survive in the last one. Legs, tail, stalk and wings have their own bones.

| Kind | Long x wide x high, m | Run, m/s | Triangles | What it must keep |
|---|---|---|---|---|
| Skitter (done), three of four on the field | 2.3 x 2.0 x 1.3 | 10.5 | 3000 / 1200 / 400 / 120 | Lantern on a stalk above its back, two sideways shears |
| Slinger (done) | 2.3 x 2.5 x 3.8 | 6.2 | 4500 / 2000 / 700 / 200 | Stilts, tail over its head with a glob of green acid (#B8FF33) about 3.5 m up |
| Scorcher (done) | 3.1 x 2.7 x 2.0 | 6.8 | 4500 / 2000 / 700 / 200 | Orange (#FF520D) in the gaps between charred plates, mouth 0.95 m up and 1.75 m ahead |
| Brute (done) | 4.5 x 4.6 x 2.6 | 5.4 | 6000 / 2700 / 1000 / 300 | Shovel head, four plates that look chippable, three upright lanterns |
| Lantern moth (done) | 2.0 x 3.2 x 0.9 | 9.5 | 3000 / 1200 / 400 / 120 | Four ragged wings with eye spots, a long lantern with a sting; the file says how high it flies |

- Movements for all: idle, walk, run, attack, hit from four sides, death, dragging somebody home. Stagger for scorcher and brute, a throw for the slinger, a fire breath loop for the scorcher, gliding, a dive with a sting and falling for the moth.
- The skitter (`Bodies/Bug.cs`, `BugMaker*.cs`, `AlienMoves.Skitter.cs`): 2750 / 1120 / 400 / 150 triangles, runs 10.4 m/s. Its height is measured to the top of the lantern. The others can use `Hull` (a plate or a piece of a leg), `Carapace` (shell with ridges or belts, chalk, mud, light in the gaps), `Lantern` and `Far` (a simple body for the last level). Seeds make more of a difference than with other families.
- Known: the skitter sleeps with its lamp and eyes lit, because glow is painted; a game can dim it. With the largest lantern a dead one on its back pushes it 3 cm into the ground.
- The slinger (`BugMaker.Slinger.cs`, `AlienMoves.Slinger.cs`): 4440 / 2040 / 910 / 210 triangles, runs 6.1 m/s. New for others: bones that change their size in a clip (`swells` in `AlienRig`, a pull named `Bone.Size`), hooked feet that close on landing, acid that drips and bleaches (`Carapace`).
- The armored kinds (`BugMaker.Armour.cs`): `Scale` lays one hard-edged tile on any hull. The next bugs can wear it too. Its colour is old bone on both, so that an armored bug is told from a plain one at a glance and from above. From far away only a pale, belted back is left of it.
- Known: with the shortest legs the slinger crouches less in its throws, because its shins are too long for the room. With sliders at their ends a dead one pushes its tail about 2 cm into the ground.
- The scorcher (`BugMaker.Scorcher.cs`, `AlienMoves.Scorcher.cs`): 4180 / 1830 / 760 / 180 triangles, runs 6.8 m/s. New for others: `Pipe` (a tube that is open at its end and burns inside) and `Cinder` (burnt shell; its `Heat` says how far it has cracked over the fire). Its body never sinks below the ground, whatever the sliders say, because its belly hangs so low.
- Known: a dead scorcher still glows, because glow is painted; a game should dim it after the blast.
- The brute (`BugMaker.Brute.cs`, `AlienMoves.Brute.cs`): 4770 / 2180 / 900 / 240 triangles, runs 5.5 m/s. New for others: `Battered`, a finish that lies over a `Carapace`: dents, bullet holes with bare rims, gouges, moss on top, caked mud where it digs. The take `brute` is in the family `bug`; the family that is also called `brute` holds hauler, glutton and stalker.
- The moth (`BugMaker.Moth.cs`, `AlienMoves.Moth.cs`): 2790 / 1010 / 370 / 110 triangles, flies 9.5 m/s. Its origin is on the ground, its middle 1.3 m above (`middle` in the file). New for others: `Fan` with `Membrane` (a ragged wing with veins and an eye spot), `Sail` with `Leather` (a bat's wing), `Ringed` (a lamp in dark rings), `Solid` on a part (what a single side of something thin takes its shade from), and `WingBeat` below the keys of a movement, which stops with the pull `Held`. The bat wing is Tom's idea; it is not in the brief.
- Known: with a large body or some seeds a wing of a moth that is shot down dips up to 5 cm into the ground for a moment.
- Nest and cocoon (`Hive.cs`, `BugMaker.Hive.cs`, `AlienMoves.Hive.cs`), each also fed: a family of their own, `hive`, because they do not walk. Nest 5780 / 2550 / 910 / 290, cocoon 2500 / 1280 / 660 / 80 triangles. The nest is sculpted at a quarter of its size. New for others: `Wall` (rings that follow several bones), `Thread` (hangs between two bones and follows both), `Egg`, `Crust` (chewed rock with resin and glowing cracks) and `Silk`, which looks into a second clay figure and paints what lies behind the surface, so no transparency is needed.
- Known: a cocoon that is opened collapses but shows no cut, and the trooper's outline stays on the empty silk.
- Seven more, from the list of ideas in the brief: mite, burrower, weaver, mirrorback, choir, leech ray and broodmother, the boss. One file each in `BugMaker.*.cs` (mite and burrower share `BugMaker.Small.cs`) and `AlienMoves.*.cs`. Numbers are in the README. None tried in the game.
  - What they share: `BugMaker.Kin.cs` has a whole leg (`Stand`), a lamp (`Glim`) and a plate across a back (`Dome`). `AlienMoves.Kin.cs` has all common movements, made from a `Manner` that says how large, how quick and how it opens and closes. A new bug needs a body, a manner and only what is its own.
  - New for others: `Spun` (silk with light in it) and `Mirror` (dark glass) in `Spun.cs`, `Mantle` (one sheet from wingtip to wingtip), `Clutch` (skin with eggs behind it), hulls that bend over several bones (`Hull` with `bones`), `AlienRig.Chain.Low` for something heavy that lies on the ground.
  - A bone that swells hands its size on to all that hangs on it. See `Swell` in `AlienMoves.Broodmother.cs` for how to take it off again.
  - Known: the choir's lamp and the eggs of a dead broodmother go on glowing, because glow is painted. The weaver's and the choir's legs are thin enough to flicker far away.
- The fed bugs (`BugMaker.Fed.cs`): one layer over the same five makers, so there is one body to look after. `_fed` is 0 for a plain bug and everything it adds is nothing then. The brute's front legs are only a fifth thicker, or its feet go under the ground when it dies.

### From Tom's sheet of creature concepts

- The wirewasp (`BugMaker.Wirewasp.cs`, `AlienMoves.Wirewasp.cs`, finishes in `Vespid.cs`): 2810 / 1170 / 460 / 180 triangles. Done, not tried in the game. New for others: `Slot.Wings` with `Texel.Clear` (see-through parts, a second blended primitive, `Level.Solid` says where it begins), and one monster with two sets of movements. The root bone never turns, so its angles carry signals: `Held` stops the wings, `Landed` puts the feet down.
- Known: from far away its legs are thin enough to flicker, like the weaver's.
- The brine maw (`AlienMaker.Brinemaw.cs`, `AlienMoves.Brinemaw.cs`, finishes in `Brinehide.cs`, family `deep`): 5090 / 2480 / 1350 / 380 triangles, 49 bones, 50 movements. Done, not tried in the game. `brinemaw_wide` is the same with `corners` at 1 (`Lips` pulls the sides of the ring back, a wedge opens the cheeks, the teeth look for the gum). `Run` and `Sprint` bend from side to side, `Gallop` and `GallopFast` up and down (`Lope`). `Swimming` writes one wave from nose to tail. Its mouth is one ring instead of two jaws; it is modelled wide open and `_ready` closes it a little. New for others: `Clip.Swims` (no ground under it) and `Sculpture.Waterline`, both in the file. The origin is the same in the water as on land.
- Known: with bulk, mouth and body at their upper ends and the shortest legs its feet slide a little in `Attack` and `Swallow`.
- The ironback (`AlienMaker.Ironback.cs`, `AlienMoves.Ironback.cs`, `Slab.cs`, finishes in `Ironstone.cs`, family `iron`): 5730 / 2870 / 1470 / 740 triangles, 38 bones, 43 movements. Done, not tried in the game. Stance and proportions were measured on a model Tom made from the concept; no mesh or texture of it is used. New for others: `Slab`, an armour plate that lies on any shape, with `Teeth`, `Curl` (they bend up) and `Flare` (one edge stands off like a roof).
- Known: with short legs, much bulk and a low head all at once its feet slide up to 10 cm in `Attack3`, `Slam` and `Eat`. It sleeps with its eyes open. `ironback_longtail` is the same with five tail bones on springs (the chain is called `Tail`, so the movements pull at it as at the one bone; `FitIronback` makes that less).
- Leaps (`AlienMoves.Leaps.cs`): `Leaping` is one sprint in leaps for everything on four legs, and a `Spring` says how big. The rig pulls a body down to feet it cannot reach, so what stands wide gathers its legs first (`Arms`, `Legs`), and what has short arms folds them as soon as they leave the ground (`Fold`).
- Known: the biomech leaps shorter than the other maulers (6.7 m/s), because its leg pistons come apart when the left hind leg reaches far ahead.
- Picked colours (`Swatch.cs`, `Recipe.Colours`): each maker has one place, `Coloured` or `_look`, that gives the colours after seed, sliders and picks. Do not tint what comes from there again. `Swatches` lists what can be picked; a test fails if one of them is nowhere on the monster.
- Eyes of all monsters: `Alien.Gaze` holds the sliders `sockets` and `angry`; `AlienMaker.Eye` and the brutes' own maker follow them.
- The shade (`AlienMaker.Shade.cs`, `AlienMoves.Shade.cs`, finish `Starved.cs`, family `pack`): 3940 / 1810 / 780 / 170 triangles, 26 bones. Cheap, because it comes in numbers. Done, not tried in the game. The herd is in the seeds: `Vary` moves the proportions, `Coat` the colour, `fights` the wounds; seed 1 is the design without any of it. New for others: `Starved` (strands along the limbs, splits over raw flesh), ears with bones, `Stalk.Instep` (flat feet), and `AlienRig.ChinUp`, which lifts the neck exactly as far as the chin would be in the ground, whatever the sliders say.
- Known: a long frayed tail of some seeds dips up to 4 cm into the ground in `Sprint` and `Death`.
- Staggered gallops (`Staggered` in `AlienMoves.Leaps.cs`): an idea of Tom. He chose to keep both, so the usual ones stay as they are and a new gallop on four legs gets a `2` as well.
- The hollow stalker (`Lurker.cs`, `AlienMaker.Hollow.cs`, `AlienMoves.Hollow.cs`, family `lurker`): 4360 / 2000 / 880 / 260 triangles, 51 bones. Done, not tried in the game. Modelled upright so that it can stand; `Crouched` is the pose it waits in and every movement counts from there, `Up(...)` turns upright values into that. New for others: `Starved.Holes` (eaten through, with a raw rim), `Spread` (long toes) and `Shred` (torn strips), both shared with the shade.
- Known: with very short legs and arms together its knees dip up to 9 cm into the ground in the bite and the pounce.
- The fungal siren (`Shelf.cs`, `Spore.cs`, `AlienMaker.Siren.cs`, `AlienMoves.Siren.cs`, family `spore`): 5722 / 2575 / 893 / 279 triangles, 58 bones of the 60 a monster may have. Done, not tried in the game. New for others: `Shelf` (a bracket of fungus with a wavy rim, upper and lower side as two parts) and the finish `Fungus` (wrinkles and rings above, gills that fork below, with their own colour and light). Its fingers and the stalker's come from the same `Fingers`.
- The spores themselves are for the game: `Spores` counts at 1.02 s, `Spread-loop` is for as long as they come. The monster has no particles.
- Known: a thread of slime of some seeds dips up to 6 cm into the ground for a moment when it falls in `Death2`.
- **Alien wildlife** (`Wild.cs`, family `wild`): animals from eleven pictures of Tom, one after the other. First the vardik, then Veloran and Brushback; the alien wolf, the Sirlik fox, the hare and the bear; Lumaris and Vaelox; the feathered raptor; the sky manta. They use the fur that is there. Better fur is for later, as Tom decided, and the monsters before them stay as they are.
- The vardik (`AlienMaker.Vardik.cs`, `AlienMoves.Vardik.cs`, finishes `Scales` and `Quill` in `Scales.cs`): 5221 / 2452 / 1229 / 260 triangles, 48 bones. Done, not tried in the game. New for others: `Scales` (each scale has one colour, so the edge of a patch is ragged like they are) and spines in an opener group (`Quills.Open`). Each row needs a hinge of its own: two rows on one bone lift out of the skin.
- The veloran (`AlienMaker.Veloran.cs`, `AlienMoves.Veloran.cs`, finishes `Furrowed`, `Lobed` and `Wick` in `Furrowed.cs`): 5120 / 2200 / 810 / 180 triangles, 37 bones. Done, not tried in the game. New for others: `Frond` (a thin curved and cupped leaf, for crests and large ears), `Pieces.Pebble` (nails as wide as the toe, drops), `Shine` (spots of light on a skin), and `AlienRig.ChinFirst` (a long neck gives way before the body is lifted). Its tail is sculpted halfway between how it hangs and how it lies, or the skin under the rump would stretch. What a slider can take away, like the moss, has to stay as a part under the skin, because the places in the texture are fixed.
- A body that kneels: bend the spine, not `Pitch`, because knees follow the hips; and lay the feet flat (`leg*.p` 2.55), or it stands on its toes and the knees go into the ground.

## 4. Czerw

The giant sand worm: no legs, no neck, no left arm. The design survived it. Our own animal, not Dune's: a blind plough for a skull, sandstone tiles, spades along its sides, and a mouth that is no hole at its end but a seam under its throat. Ten ribs close it like a zip and unfold like a hood.

- Family `worm` (`Worm.cs`, `BugMaker.Czerw.cs`, `WormMoves.cs`), 5200 / 2380 / 900 / 280 triangles, 45 bones. New for others: `Sandhide` and `Sandstone`.
- `WormMoves` does not use the rig of the others. A movement is a path in space and how far along it the snout has got; the bones follow. `Digs` on a clip lifts the rule that nothing goes under the ground, and a test asks instead that it goes through one hole.
- Decided without the game, so open to change: it steers with clips for a bend to either side, and the game makes the sand. Not tried in a game yet.

## 5. Many legs

Spiders and mantises. Chitin instead of skin, hard joints, gaits for six and eight legs from the same planted feet. Climbing, leaping, spitting.

## 6. Humanoids

From goblin to ogre, near the brute but upright and quicker, with hands that hold weapons: attachment points for the props of the other generators.

## 7. Small and gigantic

Swarms of a few hundred triangles, and colossi with more texture and their own levels. Proportions and timing already follow size; here they get their extremes.

## Always

- Low triangle cost first. The budget of a body is written in its code and checked by tests.
- A take's texture layout does not change once somebody may have painted on it. If it has to, the take gets a new name.
- Known and open: with several sliders at their ends parts of a body can sink about 6 cm into the ground; about forty small triangles are creased, between the fingers and in the mouth, not seen from outside so far; ears and teeth are simple; no texture compression (KTX2), because it needs a glTF extension.
