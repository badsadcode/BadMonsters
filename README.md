# BadMonsters

A generator of game-ready monsters. Heavy, simple masses and strong silhouettes, but with believable anatomy, weight and skin.
C# and .NET 10, Avalonia and OpenGL. It uses no scanned, bought or downloaded models or textures: everything comes from code, a recipe and a seed.

**Now:** thirteen families, fifty-two monsters counting the armored and the fed, textured and rigged. Each has 32 to 41 movements (the wirewasp, which walks and flies, 48; the brine maw, which walks and swims, 53; the ironback 44), what is rooted to the ground eight. Other families come next, see [docs/PLAN.md](docs/PLAN.md).

| Take | | Triangles, close to far |
|---|---|---|
| Hauler | All shoulders: hump, long arms, short legs, plates on its back | 5710 / 2660 / 980 / 300 |
| Glutton | All belly: folds, legs like columns, huge jaw | 5710 / 2660 / 980 / 300 |
| Stalker | All sinew: starved, on its toes, long skull and horns | 5870 / 2740 / 1010 / 320 |
| Tripod | Alien: three legs, eyes all around, a mouth on a snout | 5900 / 2830 / 1020 / 320 |
| Gaper | Alien: no head, the chest is a mouth that opens sideways | 5940 / 2940 / 1160 / 320 |
| Drifter | Alien: no legs, hangs in the air on two fins | 5580 / 2610 / 970 / 300 |
| Lasher | Alien: slim, in a hard pale shell, six eyes, a split crest, a tail as long as itself that ends in three blades | 5400 / 2410 / 1020 / 440 |
| Dreamer | Old one: a hunched colossus, tentacles for a face, wings that never grew | 5910 / 2900 / 1090 / 290 |
| Brood | Old one: a heap of flesh with eyes and mouths wherever there was room | 5980 / 3140 / 1000 / 340 |
| Thicket | Old one: a dead tree with hooves, mouths in its bark and thorny tentacles for branches | 5940 / 3120 / 1000 / 310 |
| Wailer | Ghoul: a starved person stretched to 2.5 m, hands at its knees, a mouth that has torn its own cheeks, a few strands of hair | 5830 / 2400 / 940 / 420 |
| Mauler | Beast: a bear once. Spine through its hump, ribs through its side, a growth with eyes and an arm of its own on its shoulder, a lower jaw that spreads apart | 5330 / 2540 / 940 / 360 |
| Mauler Biomech | The same bear, repaired with what lay around: a saw for a paw, a hind leg of steel that pistons bend, an engine with exhausts in its shoulder, half a face of steel with a red lens, bolted plates, hoses. Sliders of its own: `rust`, `cables`, `plates`, and `growth` for the engine | 5880 / 2940 / 1270 / 450 |
| War Bear (`mauler_war`) | A bear that nothing is wrong with. No neck to speak of, one line from its head to its rump, sabre teeth, steel plates with glowing signs, leather straps, a chain with three skulls. Sliders of its own: `rust`, `plates`, `runes`, `fangs`. Looks best with `--fur 1` | 5660 / 2630 / 1090 / 400 |
| Skitter | Bug: low and flat, six legs with knees above its back, two shears that close from the sides, a glowing lantern on a stalk. Made for swarms | 2830 / 1140 / 400 / 150 |
| Skitter Armored | The same skitter with 27 hard, bone-coloured scales that lie over each other on its head, back, wing cases and thighs | 3690 / 1520 / 550 / 150 |
| Slinger | Bug: 3.8 m tall on six stilts with hooked feet, a tail over its head that ends in a cup with a glob of glowing acid | 4510 / 2060 / 900 / 210 |
| Slinger Armored | The same slinger with scales on its head, back, thighs and up its tail | 5210 / 2360 / 1050 / 210 |
| Scorcher | Bug: a living fuel tank as wide as a small car. Charred plates with molten gaps, two chimneys, a muzzle that breathes fire; it bursts when it dies | 4250 / 1860 / 760 / 180 |
| Scorcher Armored | The same scorcher with 29 scales on its head, back and thighs. The fire still shows between them | 5180 / 2260 / 930 / 180 |
| Brute | Bug: a living bulldozer, 4.5 m long. Four dome plates over each other with dents, bullet holes and moss, a wide chipped shovel for a head, three lanterns upright across its back | 4840 / 2200 / 900 / 240 |
| Brute Armored | The same brute with 35 large scales on its skull, plates and thighs | 5960 / 2680 / 1100 / 240 |
| Lantern Moth | Bug: flies. A small body in dark wine-red fluff, four broad ragged wings with an eye that glows on both sides, a hind body that is one long lamp with a black sting | 2860 / 1030 / 370 / 110 |
| Lantern Moth Armored | The same moth with light scales on its head and shoulders and a narrow row down its lamp. The wings stay bare | 3120 / 1130 / 430 / 110 |
| Lantern Moth Batwing | The nasty one: two wings of torn, bare skin between long finger bones, light in their veins, a hook on each wrist, longer fangs | 2900 / 1040 / 340 / 100 |
| Skitter, Slinger, Scorcher, Brute, Lantern Moth Fed (`skitter_fed`...) | The same five bugs after a meal, up to a quarter larger: lamps swollen with something pink in them, plates pushed apart over glowing skin, thicker front legs, scraps of armour and silk on their backs. The slider `fed` goes from lean (-1) to about to burst (0.5) | 3060, 4720, 4450, 5380, 2990 close up |
| Mite | Bug: a tick of 40 cm with one bright spark on its back. Falls out of dead brutes | 1530 / 620 / 240 / 110 |
| Burrower | Bug: a beetle in rings, 3.8 m long, no eyes. Its head is a drill of eight plates that opens like a flower, its lamps hide under a hood. Digs and comes up elsewhere | 2970 / 1280 / 450 / 150 |
| Weaver | Bug: a pale nurse on thin legs, a sack of silk that glows softly, two long arms that end in needles. Wraps the wounded | 2260 / 980 / 400 / 170 |
| Mirrorback | Bug: a flat crab behind two shields of dark glass, 1.9 m high. Others walk behind it; weak from the side | 3080 / 1310 / 480 / 190 |
| Choir | Bug: a stalk on legs, 2.6 m, with eight hollow horns round one large lamp that pulses. Drives the others on | 2630 / 1090 / 390 / 150 |
| Leech Ray (`leechray`) | Bug: a slow, flat flyer, 5 m across, dark above, rows of small lamps below, six clasps to carry skitters with | 2730 / 1140 / 380 / 120 |
| Broodmother | Bug, a boss: 9 m long. A crowned brute in front, behind it a belly that shows the glowing eggs in it and that she can only drag. Six small arms on her back look after three cocoons | 5950 / 2490 / 970 / 280 |
| Wirewasp | Bug: a wasp 0.9 m high that hunts in swarms, on foot and in the air. Black and dark gold, honeycomb under its hind body, wings of amber glass, a curved sting | 2810 / 1170 / 460 / 180 |
| Brine Maw | Sea beast: 10 m long. All of its front is a round mouth full of needles. Whiskers, gill holes in a crust of barnacles, a sail of hooks down to the tip of its tail. Walks and swims | 5230 / 2540 / 1350 / 380 |
| Brine Maw Wide | The same beast with a mouth that is not round: its corners run back along the sides of the head to under the eyes. The slider "Mouth corners" says how far | 5220 / 2510 / 1320 / 380 |
| Ironback | Ironclad: 4.5 m at the back, 9 m long. A dome of rusty stone slabs with broken, upturned points, three rows of swept spikes and an armoured tail, carried low on wide-planted legs, behind a horn. Slow until it charges | 5730 / 2870 / 1470 / 740 |
| Ironback Longtail | The same with a tail nearly as long as the rest of it, 14 m in all, in slabs and points down to the tip. It swings by itself, a moment late | 5880 / 2980 / 1550 / 820 |
| Shade | Pack hunter: a starved hound, 1.9 m at the back. A back like a bow with fifteen hooks, a head that hangs lower than its shoulders, long toes and a frayed tail. Every seed is another one of its herd, in shape, colour and wounds; seed 1 is the design | 3940 / 1810 / 780 / 170 |
| Hollow Stalker (`hollow`) | Ambush predator: 2.3 m when it stands, which it seldom does. Skin over bones with holes eaten through it, arms to its knees, a bare skull with a jaw that hangs too low, a mane of hard spines. Waits on all fours | 4360 / 2000 / 880 / 260 |
| Fungal Siren (`siren`) | Spore entity: 2.5 m with its hat on, only that there is no hat. Caps on its head, shelves on chest, back and hips and a torn skirt of them have all grown out of it, with gills below that glow violet. Lures, sings, blows spores, and crouches down to be a mushroom | 5722 / 2575 / 893 / 279 |
| Vardik | Alien wildlife: a territorial lizard, 1.2 m at the back and 3.8 m long, with the beak of an eagle and a mane of spines that lies flat when it is calm and stands up when it is not. Three coats, and everything between them | 5221 / 2452 / 1229 / 260 |
| Veloran | Alien wildlife: a gentle giant that eats grass, 2.7 m at the back and 5.6 m long, on legs like tree trunks. A crest like two cupped leaves, moss and a row of plates on its back, lights down its neck and at the ends of four feelers | 5120 / 2200 / 810 / 180 |
| Cocoon | Hive: a pod of pale silk tied to the ground with threads, 2.2 m. A trooper shows through it as a dark outline with a cyan visor, young ones glow around its foot | 2500 / 1280 / 660 / 80 |
| Cocoon Fed | The same cocoon late in the meal: fat young, their glow up to the trooper's hips | 2500 / 1280 / 660 / 80 |
| Nest | Hive: 10 m high, 12 m across. Nine chimneys of chewed rock and resin, each grown together from pipes and with a lamp on top, five openings that breathe light, slime between the towers, shells of their dead in the mound | 5780 / 2550 / 910 / 290 |
| Nest Fed | The same nest after it has eaten: fatter, wetter, brighter, 11 m high, swollen lamps, brood on the mound | 5780 / 2550 / 910 / 290 |

## Use

```powershell
dotnet run --project src/BadMonsters.App -c Release
```

```powershell
dotnet run --project src/BadMonsters.Cli -c Release -- make hauler --seed 7 --bulk 0.5 --out H:\somewhere
```

`badmonsters help` lists the rest: pictures, film strips of a movement (`film`), a check of all movements (`check`), texture templates, and how well a painted texture fits after a slider moved.

## Sliders

Each family has sliders that sculpt it: height, bulk, trunk, jaws, light, skin, colours. Next to them every monster has sliders for its **single parts**, 9 to 26 of them, depending on what it is made of:

- *Thickness of parts*: all limbs together, or upper arms, forearms, thighs, calves, fingers, neck, tail, feelers, wings, tentacles, single pairs of legs...
- *Length of parts*: the same parts, longer or shorter.
- *Size of parts*: chest, waist, hips, head, jaw, hands, feet, claws, shears, back plates, tail blades... and the left or the right arm alone.

`badmonsters list` names them all, for example `make stalker --forearm-long 1 --leftarm-size 0.7`. At 1 a part is 1.7 times thicker, 1.4 times longer or 1.5 times larger. The height slider means the monster before its parts were changed, so longer legs make it taller.

**No slider has an end.** From -1 to 1 it is known to look right. Beyond that anything may happen, and is allowed to. In the app, let go of a handle at the end and the slider gets longer, or type any number beside it. Numbers past the usual ends are shown in yellow. *This monster* then lists the movements that no longer hold, and why is written under the movement itself. Only the height has a floor, 0.05 m.

**Eyes.** Every monster with a face has *Eye sockets* (`sockets`: how deep its eyes lie, from bulging at -1 to sunken at 1) and *Angry look* (`angry`: brows down over the eyes and lids half closed). At 0 each keeps the look it was designed with.

**Colours.** Every colour of a monster can be picked: in the app, click a colour under *Colour* (or *Fur*) and choose, or type it as `#3A5F2A`. *Whole skin* recolours all of its skin and keeps light and dark places apart; back, sides, belly, markings, teeth, glow and so on can be picked one by one. What is picked goes onto the texture as it is, whatever seed and colour sliders say; those move the rest. A click on the label gives a colour back. On the command line: `make gaper --colour skin=#4F7A3A,light=#FFE030`; `badmonsters list` names the colours of each monster. A recipe keeps them under `colours`. Sunlight, wrinkles and dirt still make the finished monster lighter or darker than the swatch.

**Armour.** The ironback has *Plates* (how large), *Broken edges* (how long their points are), *Raised plates* (how far they stand off its back), *Horn* and *Head height*; with the long tail also *Tail length*.

**Herd.** The shade has *Arched back*, *Waist*, *Ribs*, *Neck length*, *Head height*, *Ears*, *Hooks* (the row along its back), *Tail length*, *Frayed tail* and *Raw places*. Its seed moves all of them a little, on top of what the sliders say. For a pack, export four or five seeds: they share one skeleton, one texture layout and the same names of movements.

**Ambush.** The hollow stalker has *Waist*, *Ribs*, *Arm length*, *Hands*, *Neck length*, *Skull*, *Mane*, *Rags*, *Holes*, *Rough skin*, *Raw places*, *Wet* and *Dirt*. It is modelled upright but lives in a crouch: `Idle-loop` and all that has no other name starts and ends on all fours. On other legs or shorter arms it crouches higher and takes shorter steps.

**Fungus.** The siren has *Waist*, *Arm length*, *Hands*, *Neck length*, *Cap size*, *Cap shape* (from a plate to a bell), *Wavy rims*, *Mantle*, *Skirt*, *Threads*, *Gills and wrinkles*, *Mould*, *Rough skin*, *Raw places*, *Wet* and *Dirt*, and a swatch for its gills. Chest and hips are grown over at every setting.

**Wildlife.** The vardik has *Neck length*, *Head height*, *Tail length*, *Spines* (how long), *Raised spines* (how far they stand when it is calm), *Rough skin*, *Pattern*, *Wet*, *Dust*, *Eyeshine* and *Coat*: in the middle the red kind, left the yellow one, right the blue one. Spines, their ends, and beak and claws have swatches. The veloran shares the first ones and has *Crest*, *Feelers* (how long), *Moss* and the two for its light; crest, plates, nails, bands, face and moss have swatches.

*Surprise me* stays between the usual ends and also changes up to four single parts.

## Fur

Any monster can wear fur, but none does until its *Fur* slider is raised above 0. It is made of strips of hair (cards) that grow on the finished skin, take their colour from it and move with its bones. They keep off eyes, mouths, wings, lamps and bare or raw skin.

- For all of it: amount, density, length, width, how far it stands up, how tangled it is, its softness, the wind, and its colour.
- For each part (head, neck, chest, trunk, upper arms, forearms, thighs, tail...): how much, where -1 is none, and how long.

With *Fur* at 1 it costs 1900 to 3600 triangles more on the closest level, about 450 to 800 and 140 to 250 on the next two, none on the farthest, and one draw call. *Density* multiplies that: by three at 1, by a third at -1. In the file it is a second part of the same meshes `LOD0` to `LOD2`, with a material `Fur`: cut out (`MASK`), seen from both sides, one small picture of pale hair that is multiplied with the colour of the vertices (`COLOR_0`). A game has to respect vertex colours, or all fur turns out pale. 

It moves: the tips come late after every movement, swing past, and stir in the wind. *Softness* and *Wind* set how much. That is not in the bones, so a game has to do it. The second UV of the fur says how: U is how many metres a point can be blown aside, V a number that tells the strips apart. [docs/godot](docs/godot) has a shader and a script that do this in Godot 4: copy both files into a project and put `fur.gd` on the root of the imported monster. There the fur trails behind the monster as a whole; that it also trails behind each arm and leg is only in the app. Without them the fur is stiff, but otherwise the same.

A colour picture of your own does not change the fur.

## What a file holds

- `name.glb`: metres, right-handed, +Y up, facing +Z, origin on the ground between the feet. One skeleton (39 bones for hauler, glutton and stalker; 24, 19, 43 and 49 for tripod, gaper, drifter and lasher; 54, 44 and 48 for dreamer, brood and thicket; 49 for the wailer, 6 of them for its hair; 25 for the mauler, 32 with its machines; 33 for the skitter, 44 for the slinger, 30 for the scorcher, 31 for the brute, 29 for the moths, 25 for the mite, 37 for the burrower and the choir, 35 for the weaver, 34 for the mirrorback, 26 for the leech ray, 45 for the broodmother, 43 for the wirewasp, 49 for the brine maw, 38 for the ironback, 42 with the long tail, 26 for the shade, 51 for the hollow stalker, 20 of them in its fingers, 58 for the fungal siren, 48 for the vardik, 23 of them in its spines, 37 for the veloran, 12 of them in its feelers; 17 for the cocoon, 43 for the nest; none turned at rest, at most 4 per vertex) and four meshes `LOD0` to `LOD3`, each with `maxDistance` in metres in its `extras`. One material and so one draw call, or one material per slot (`Skin`, `Eyes`, `Teeth`, `Claws`, `Horn`, `Chitin`, `Steel`) with `--separate`. Fur adds one more, and so do the wirewasp's wings: `Wings` uses the same textures, but blends (`alphaMode` `BLEND`, how clear it is stands in the alpha of the colour texture). No glTF extensions.
- The movements, listed below. They stay in place; names of loops end in `-loop`. In the `extras` of each animation:
  - `loop`, and `speed` in metres per second at which the feet do not slide (for the drifter, the moths and the leech ray, whose feet never touch the ground, simply how fast they fly)
  - `heading` where it walks: 0 ahead, 90 to its left, 180 back
  - `turn` for `TurnLeft` and `TurnRight`: degrees per second to its left at which the game has to turn it
  - `climb` for `Climb-loop`: metres per second at which the game has to lift it
  - `digs`: true where a worm or a burrower goes through the ground on purpose
  - `swims`: true where the brine maw is in the water and has no ground under it
  - `contact`, the second that counts: a blow lands, a roar begins, `Throw` lets go, `Jump` leaves the ground, `Land` meets it
- `name.monster.json`: the recipe. The same recipe gives the same bytes.
- `_color`, `_normal`, `_surface`: the textures. Surface is occlusion, roughness, metal in red, green, blue; only what is built of steel has any metal. Normals have green up, as glTF wants.
- `_glow`: the light that a monster sends out itself, only for those that glow. In the GLB it is the emissive texture. `--night` in the CLI and *Night* in the app show it.
- `_uv.png`: the empty layout, with the triangles drawn in, to paint on.

The drifter's origin is on the ground below it; its lowest point hangs about 0.3 m above. The moths' origin is on the ground too: the middle of their body hangs 1.3 m above it, so that their wings can beat without touching it. The leech ray's hangs at 2.2 m. The file says so itself: `middle` in the `extras` of its root node, in metres, after all sliders. Their height slider is that of the animal alone, 0.9 m for the moths, without the air below it.

## What they can do

| | |
|---|---|
| Waiting | `Idle-loop`, `Idle2-loop` (looks around), `Idle3-loop` (its own habit); the thicket also `Pretend-loop` (stands like a dead tree), the dreamer also `Summon-loop`, the wailer and the lasher also `Crouching-loop` (on all fours), the mauler also `Standing-loop` (on its hind legs) and `Dig-loop` |
| Moving | `Walk-loop`, `Run-loop`, `Sprint-loop`, `Sneak-loop`, `WalkBack-loop`, `WalkLeft-loop`, `WalkRight-loop`, `TurnLeft-loop`, `TurnRight-loop`; the wailer and the lasher also `Crouch` (down on all fours), `Rise` (up again), `Climb-loop` (up a wall); the mauler also `RearUp` (onto its hind legs) and `Drop` (down again); the bugs also `Drag-loop` (carries somebody off), the moths and the leech ray also `Glide-loop` (wings held out, 7.5 and 5.5 m/s), the burrower also `Dig`, `Burrow-loop` (out of sight, 6.4 m/s) and `Emerge`, the leech ray also `Carry-loop`, the ironback `Trot-loop`, `Limping-loop` and `Charge-loop`, but no `Sneak`, the siren also `Hide` (crouches down, a mushroom), `Hidden-loop` and `Unfold` (up again with both arms, which can hit), the gaper, the maulers, the brine maw, the shade and the hollow stalker also `SprintLeap-loop`, the hollow stalker also `StandUp`, `Standing-loop`, `WalkTall-loop` and `GetDown` (on two legs), `Climb-loop` and `Drag-loop`, the vardik also `Trot-loop` and `SprintLeap-loop`, the veloran `Trot-loop`, but no `Sneak`, the shade also `Trot-loop`, `CircleLeft-loop` and `CircleRight-loop` (around its prey, which is on that side, without looking away) and `Drag-loop`, the broodmother also `WalkLay-loop`; the wirewasp has a second set for the air and the brine maw one for the water, see below |
| Meeting somebody | `Notice`, `Roar`, `Threaten`; the shade `Howl` instead of `Roar`, and `Threaten-loop` for as long as it takes; the hollow stalker `Roar`, standing up, and `Threaten-loop`; the siren `Sing-loop`, `Lure-loop` and `Threaten-loop`; the vardik `Warn-loop`, `Display` instead of `Roar`, and `Threaten-loop`; the veloran `Call` (for its herd), `Greet` (reaches out with its feelers) and `Threaten-loop` |
| Fighting | `Attack`, `Attack2`, `Attack3`; the hauler also `Throw`, the slinger also `Throw` and `ThrowHigh` (its acid, straight or in an arc), the scorcher also `FireStart` (draws in), `Fire-loop` (breathes fire from side to side, 1.7 s) and `FireEnd`, the brute also `Attack4` (sweeps its shovel to its left) and `BlockStart`, `Block-loop`, `BlockHit`, `BlockEnd` (ducks behind its shovel), the mirrorback also `BlockStart`, `Block-loop`, `BlockWalk-loop`, `BlockHit`, `BlockBreak`, `BlockEnd`, the burrower also `Burst`, the weaver also `Throw` and `Grab`, the moths and the leech ray also `Dive` (up, wings back, down, sting ahead), the stalker, the gaper, the wailer, the lasher, the mauler and the skitter also `Leap`, the shade, the hollow stalker and the vardik `Pounce`, the mauler also `StandingAttack`, the biomech also `Attack4` (leans on its saw for a second), the lasher also `Sweep` (its tail, all around), the wailer also `Reach` (from all fours, with one hand), the drifter also `Sting`, the dreamer and the thicket also `Grab`, the brood also `Engulf`, the siren also `Spores` (a burst all around, counts at 1.02 s), `Spread-loop` (keeps them coming) and `Embrace` (holds on to somebody) |
| Working | the mite `Latch-loop` (holds on and drinks) and `Spill` (tumbles out of a corpse), the weaver `Wrap-loop`, the choir `Sing-loop`, `Call` and `Falter`, the leech ray `Grab` and `Drop`, the broodmother `Lay` and `Call` |
| Being hit | `Hit` (from the front), `HitBack`, `HitLeft`, `HitRight`, `Stagger` |
| In the air | `Jump`, `Fall-loop`, `Land`; not the ironback and the veloran, which are too heavy |
| Resting | `LieDown`, `Sleep-loop`, `WakeUp`; the glutton, the tripod, the gaper, the lasher, the mauler, the vardik, the bugs and all old ones also `Eat-loop`; the veloran `GrazeDown`, `Graze-loop`, `GrazeUp`, and `Browse-loop` (from a tree, head up); the siren does not lie down, it has `Eat-loop` and hides |
| Dying | `Death`, `Death2` |

- One-shots start and end in the pose of `Idle`, except where they lead into another clip: `Jump` into `Fall`, `Fall` into `Land`, `Crouch` into `Crouching`, `Reach` and `Rise`, `RearUp` into `Standing`, `StandingAttack` and `Drop`, `FireStart` into `Fire`, `Fire` into `FireEnd`, `BlockStart` into `Block`, `Block` into `BlockHit` and `BlockEnd`, `LieDown` into `Sleep`, `Sleep` into `WakeUp`. `Death` and `Death2` stay down.
- The game moves the body through the air in `Jump`, `Fall`, `Land` and `Leap`. `Land` begins with the monster's origin on the ground.
- The drifter has the same names, in its own way: `Walk` is a slow glide, `Jump` one strong stroke upward, `Fall` sinking, `Land` catching itself in the air. It only touches the ground in `LieDown`, `Sleep`, `WakeUp` and when it dies.
- `Throw` has no rock in it, and `Grab` nobody. The game puts something between the hands or branches.
- The slinger's `Throw` and `ThrowHigh` make its glob vanish at `contact`: there the game starts one that flies, at the bone `Glob`. A new one grows in the cup before the clip ends. This bone changes its size, so the slinger's movements have `scale` keys for it. All of its clips have them, so a throw that is broken off does not leave the cup empty.
- The scorcher's fire is up to the game: it comes out of the muzzle, 0.46 m ahead of the bone `Snout` (0.95 m up, 1.76 m ahead of its middle when it stands), from `contact` in `FireStart` to the start of `FireEnd`, and once at `contact` in `Attack`. It bursts at `contact` in `Death` and `Death2`: its belly (bone `Belly`, with `scale` keys like the glob) is gone from there on, and the plates of its back fly open. The game puts the explosion there. `HornL` and `HornR` are its chimneys, for smoke.
- The brute's `Sprint-loop` is its charge, with the shovel just above the ground. In `Attack` it throws up at `contact` whatever stands before it. Its lanterns are the bones `Lamp`, `LampL` and `LampR`, its plates `Plate1` to `Plate4` from front to rear. Plates that chip or fall off are up to the game.
- The moths never stand: `Walk` is slow flight, `Run` fast flight, `Jump` one great beat upward, `Fall` sinking with the wings trailing, `Land` catching itself in the air. They only touch the ground in `LieDown`, `Sleep`, `WakeUp` and when they die. In `Drag` somebody hangs from their legs, about 0.35 m below the middle of the body. In `Dive` the clip itself moves the body 1.1 m ahead and back; at `contact` the bone `Sting` is where it hurts. For a dive from high up the game lowers the moth between 0.7 s and `contact`.
- The bat wings hang on the same bones as the moth's four, `ForeWing1`, `ForeWing2`, `HindWing1` and `HindWing2` with `L` or `R`, so all moths share their movements.
- The mite's `Latch` has nobody in it, and neither have the weaver's `Drag` and `Wrap`: the game puts somebody there. The weaver's `Throw` lets go of a net at `contact`, which is up to the game too.
- The burrower goes `Dig`, `Burrow`, then `Emerge` or `Burst`. `Dig` ends and the other two begin out of sight, 2 to 4 m under the origin, so nobody sees the change. The game brings the earth.
- The mirrorback goes `BlockStart`, then `Block` or `BlockWalk`, and `BlockEnd`. `BlockBreak` is for a shield that is beaten aside. What the shields stop is up to the game: they are the bones `ShieldL` and `ShieldR`.
- The choir's lamp is the bone `Lamp`, with `scale` keys. `Sing` pulses twice as fast as `Idle`. In `Falter` its light goes out at `contact`: the lamp shrinks, but the glow is painted, so the game has to dim it.
- The leech ray never stands, like the moths. `Grab` closes its clasps at `contact` and leads into `Carry`, `Drop` opens them at `contact`. What hangs there is up to the game.
- The broodmother does not jump. In `Lay` a lump runs down her belly and at `contact` the egg or skitter is there, at the end of the bone `Belly4`; in `WalkLay` one comes with every half of the loop. Her small arms work on in every movement. Her lamps are `Lamp`, `LampL` and `LampR`, her cocoons `Cocoon1` to `Cocoon3`.
- The wirewasp walks and flies, so it has two sets. On the ground those of every bug. In the air `Hover-loop`, `Weave-loop` (swings from side to side), `Fly-loop`, `FlyFast-loop`, `FlyBack-loop`, `FlyLeft-loop`, `FlyRight-loop`, `VeerLeft-loop`, `VeerRight-loop` (turn on the spot), `FlySting`, `FlyDive`, `FlyHit` and `FlyDeath` (falls and stays down). `TakeOff` goes from `Idle` to `Hover`, `Touchdown` back; its feet leave or meet the ground at `contact`.
- In all of the wirewasp's air clips its origin stays on the ground and the clip itself holds the body about 0.8 m higher than it stands. To fly higher, the game lifts the whole monster, and brings it down again before `Touchdown` and during the fall in `FlyDeath`. Its wings beat 7.5 times a second, the most that 30 frames can show; a real wasp's blur is up to the game. The end of the bone `Sting` is where it hurts at `contact`.
- The wirewasp's wings are really see-through. Engines draw such parts after everything else and without sorting them well, so where two wasps overlap, one wing may show in front of another. A game with a very large swarm can set the material `Wings` to cut out instead.
- The brine maw walks and swims, so it has two sets. On land it goes on its belly in `Crawl-loop` instead of `Sneak`, takes somebody whole in `Swallow`, and does not jump. `Run-loop` and `Sprint-loop` bend from side to side like a crocodile, `Gallop-loop` and `GallopFast-loop` fold and stretch the back like a wolf. In the water: `Float-loop`, `Swim-loop`, `SwimFast-loop`, `SwimBack-loop`, `SwimLeft-loop` and `SwimRight-loop` (curves, with `speed` and `turn`), `FloatLeft-loop` and `FloatRight-loop` (on the spot), `Lurk-loop` (only its eyes and its sail look out), `Sink` and `Rise` (from `Float` to `Lurk` and back), `SwimAttack`, `DeathRoll` (bites and turns twice around itself), `SwimHit` and `SwimDeath` (drifts belly up).
- Three clips lead from one to the other: `Launch` from `Idle` to `Float`, `Ashore` from `Float` to `Idle`, and `Ambush` from `Lurk` out of the water, a bite at `contact`, to `Idle`. The game carries it over the distance. Blend for about 0.3 s at the water end of them: there legs, tail and whiskers hang lower than over ground.
- In the water its origin stays where the ground would be if it stood, so a game can blend from one set to the other wherever its feet lose the ground. `waterline` in the `extras` of the root node says how many metres above the origin the surface has to be for it to float. For deep water the game puts it lower, and tilts it to swim up or down.
- The ironback fights with a charge: `ChargeStart` (paws the ground), `Charge-loop` for as long as the way is, then `ChargeHit` (tosses what it met at `contact`), or `ChargeCrash` into a wall, `Stunned-loop` and `Recover`. Its other defence is `Brace` (down, slabs shut), `Braced-loop`, `BracedHit` and `Unbrace`. `Slam` is for whoever stands beside it. Its `Sprint-loop` is a leap like the ones below. It has no `Jump`.
- `SprintLeap-loop` of the gaper, the maulers, the brine maw, the shade, the hollow stalker and the vardik, and `Sprint-loop` of the ironback, are one long leap after the other. The first paw lands at the start of the loop, the others at 0.13, 0.22 and 0.35 of it: the moments for thuds, dust and a shaking camera.
- **Two gallops.** In the usual gallops the front paws land a tenth of a stride apart, which at full speed looks like both at once. `Sprint2-loop` (gaper, maulers, shade, hollow stalker, vardik, veloran), `Run2-loop` (ironback, vardik, veloran), `Gallop2-loop` and `GallopFast2-loop` (brine maw) leave a fifth between them. Same length and speed as the ones without the `2`, so a game can swap them.
- Its slabs are the bones `Plate1` to `Plate6`, each also with `L` and `R`. They stand up when it is angry and lie flat when it charges or braces. Slabs that break off are up to the game.
- The vardik warns in steps, so that a player can still leave: `Notice` (the mane lifts a little), `Warn-loop` for as long as somebody stands there, `Display` (everything up, mouth wide open, from `contact` on), `Threaten-loop`, and then it bites. Its spines are the bones `Quill1` to `Quill13`, the first five also with `L` and `R`; turning them in the game on top of a clip works too.
- The veloran leaves people alone. It pushes with its head (`Attack`), tramples with both front feet (`Attack2`) or kicks back with a hind leg (`Attack3`) when somebody does not leave after `Threaten-loop`. Its crest is the bones `CrestL` and `CrestR`: turned around the up axis they fan out or fold. `Run-loop` and `Sprint-loop` are a stampede; start each animal of a herd at another moment of it.
- Cocoon and nest are rooted. They only have these: `Idle-loop`, `Idle2-loop`, `Hit`, `Grow` (out of the ground, starts almost at nothing) and `Death`; the cocoon also `Struggle-loop` (elbows, knees and hands push against the silk), `Feed-loop` (the young drink) and `Open` (it swells, and collapses from `contact` on); the nest also `Alarm-loop` (its lamps flutter), `Spawn` (the front opening pushes something out at `contact`) and `Feed` (it swallows, and a glow climbs into the lamps). `Open` ends collapsed, `Death` stays down. All of their clips have `scale` keys.
- The trooper in the cocoon is painted into the silk and is not a figure of its own. At `contact` in `Open` the game puts one there, and it should hide or dim the empty silk soon after, since the outline stays in the picture.
- The nest's front opening is the bone `Mouth1`, the others are `Mouth2` to `Mouth5`, its lamps `Light1` to `Light9` and its towers `Tower1_1` to `Tower9_3`. The slider *Fed* goes from hungry to fed without a step, for a nest that grows; every position is a file of its own.
- Czerw has movements of its own, see [below](#czerw).
- An armored or fed kind has the bones and movements of the plain one, but a texture layout of its own.

## Czerw

40 m long and 4 m high, 45 bones, no feet. Its spine is laid along a path, so it always goes through the ground at one place, and never sideways through the sand. The game brings the sand: a bulge, a hole, dust. All numbers are for its usual height of 4 m and grow with it.

**Out of a hole.** The origin is the hole, the body stands in it, and whatever is not out lies up to 9 m deep behind it. Without solid ground above, that part shows.

| | |
|---|---|
| Coming | `Emerge` (slowly), `Burst` (at once, mouth open). `contact` is when the snout breaks through. Both end in `Idle` |
| There | `Idle-loop`, `Listen` (head to the ground), `Roar`, `Hit` |
| Fighting | `Attack`: comes down with its mouth open and closes it, rib by rib. At `contact` the mouth lies about 17 m ahead, 2 m wide at least: what stands there is caught. `Slam`: 26 m of it fall flat. `Sweep`: its front goes from its left to its right, about 7 m up |
| Eating | `Swallow`: straight after `Attack`; a lump runs down its throat, with `scale` keys on its front bones |
| Going | `Sink` (back down its hole), `Dive` (over and down into a second hole 9.6 m ahead, the whole body after it). Both end with nothing left above the ground |
| Leaping | `Breach`: out of the ground, over, and in again 9.6 m ahead. Begins and ends below |
| Dying | `Death` (falls and stays, ribs spread), `DeathSink` (slides back into the sand) |

**From place to place.** The origin is below the middle of its body. `Walk-loop` crawls on top at 4.2 m/s, `Run-loop` swims half sunk at 11.9 m/s, `Burrow-loop` is out of sight at 12 m/s, its back 2 to 3 m deep.

- To steer, use `WalkArcL`, `WalkArcR` and the same for `Run` and `Burrow`: the body lies in the bend, and the game turns it by `turn` degrees per second (9 crawling, 27 in the sand) while it goes ahead with `speed`. Blend with the straight one for a wider bend.
- `Run` and `Burrow` differ mostly in depth. To come up or go down, blend them.
- From travelling to a hole: go to `Burrow`, put the origin where the hole shall be, play `Emerge` or `Burst`. Nobody sees the change.
- For a bulge above it, take the bones `Head` to `Tail3` and raise the sand where they are less than about 8 m deep.

## How each one moves

| Take | Walk | Run | Sprint | Attacks | Threatens |
|---|---|---|---|---|---|
| Hauler | 1.0 m/s, shoulders rolling | 3.7 m/s, a gallop on its knuckles | 5.7 m/s | Both fists down, a wide swipe, a stomp | Beats its chest |
| Glutton | 0.7 m/s, a waddle | 1.9 m/s, hardly faster | 3.0 m/s | A wide swipe, a belly bump, a bite | Drums on its belly |
| Stalker | 1.7 m/s, on its toes | 6.7 m/s, in long strides | 9.0 m/s, on all fours | Both claws, a quick slash, a bite | Weaves with open claws |
| Tripod | 1.2 m/s, one leg at a time, circling | 5.0 m/s, like on crutches | 9.9 m/s | A leg as a spear, a bite from above, both front legs down | Stamps with hooks open |
| Gaper | 0.9 m/s, rolling over its arms | 3.9 m/s, a gallop | 7.3 m/s | A bite with both halves, one arm across, both fists down | Drums on the ground, claps its mouth |
| Drifter | 1.5 m/s, a slow glide | 4.9 m/s | 9.9 m/s, flat and fast | Both claws forward, a wide claw, drops on somebody and closes | Weaves and snaps |
| Lasher | 1.1 m/s, on two legs, the tail as balance | 5.0 m/s, leaning far forward | 6.7 m/s, a gallop on all fours; `Sneak` also on all fours, tail up | Both claws, a bite, the tail stabs over its head | Tail up, blades and mandibles spread |
| Dreamer | 1.3 m/s, leaning over each step | 3.1 m/s | 4.9 m/s | A wide claw, both fists from above, all tentacles at once | Spreads arms and wings, stamps |
| Brood | 0.4 m/s, hauling itself along | 1.2 m/s | 2.2 m/s, in lunges | Its front mouth, two arms from above, a turn with everything out | Beats the ground and swells |
| Wailer | 1.0 m/s, a hanging shamble; `Sneak` creeps on all fours | 5.1 m/s, a lunge with its arms trailing | 6.7 m/s, on all fours | Both claws, a quick slash, a bite | Weaves with open claws |
| Mauler | 0.9 m/s, shoulders rolling, head low | 5.2 m/s, a gallop | 7.9 m/s | A paw across, a bite that shakes, up on its hind legs and down with all its weight | Stands up and spreads its jaw |
| Mauler Biomech | The same, the saw turning slowly | The same | The same | Its saw from above, `Attack4` with the saw held against something, a bite, up and down with all its weight. The saw hangs on the bone `Saw` and turns five times a second at most; a game can turn it faster by itself | Stands up, spreads its jaw and lets the saw run |
| War Bear | 1.0 m/s, as the mauler | 5.7 m/s | 9.1 m/s | As the mauler, with a jaw in one piece. The skulls hang straight down whatever it does, and lie down when it does | Stands up and roars |
| Skitter | 1.8 m/s, three legs at a time | 10.4 m/s, off the ground between two steps | 13.0 m/s | A quick bite, a bite that holds on and shakes, both front legs as hooks | Snaps at the air, wing cases open |
| Slinger | 1.6 m/s, high on its stilts | 6.1 m/s, three legs at a time | 8.2 m/s | A front leg as a spear, both front legs down like hooks, the cup brought down on somebody close; before `Throw` and `ThrowHigh` it hooks its feet into the ground | Stamps with a front leg, tail swaying, shears rattling |
| Scorcher | 1.6 m/s, rolling, belly slapping its plates | 6.8 m/s, three legs at a time | 8.8 m/s | A short burst of fire, a ram with its head and hooks, both front feet down from high up | Paws the ground like a bull |
| Brute | 1.4 m/s, plates clapping | 5.5 m/s, three legs at a time | 7.2 m/s, a charge with its shovel down | Digs under and throws up, rams, both front feet down from high up, sweeps its shovel | Slams its shovel on the ground, twice |
| Lantern Moth, all three | 3.2 m/s, fluttering | 9.5 m/s, leaning into it, legs drawn up | 12.5 m/s | Swings its lamp forward and stings, beats with both wings, grabs with six legs and stings twice, dives | Rears up with its sting ahead and sways |
| Mite | 0.4 m/s | 1.8 m/s | 2.5 m/s | Jumps at somebody and bites, a quick bite, a bite that holds on and shakes | Jaws and hind body up |
| Burrower | 0.9 m/s, rings going from side to side | 4.0 m/s | 5.5 m/s | The drill bursts open and closes, a ram with the drill turning, both spades from above; `Burst` from below | Hood up, drill open |
| Weaver | 1.2 m/s, on her toes | 5.8 m/s, chest low, arms close | 8.1 m/s | Both arms like spears, one long slash, a front leg | Arms spread |
| Mirrorback | 0.8 m/s | 3.0 m/s | 4.0 m/s | A ram with both shields, the edge of one, both from above | Shields apart |
| Choir | 0.9 m/s, stalk swaying | 3.9 m/s | 5.2 m/s | Whips its crown down, a push with a front leg, a blast from all horns | Horns open |
| Leech Ray | 2.4 m/s, rowing slowly | 6.5 m/s | 9.0 m/s | Comes down over somebody, a slap with one wing, its tail over its back, dives | Hangs low with clasps open |
| Broodmother | 0.9 m/s, dragging her belly | 2.2 m/s | 2.9 m/s | A lunge with her jaws, both front legs from high up, sweeps her belly | Jaws and arms open |
| Wirewasp | 0.9 m/s; flies 4 m/s | 3.1 m/s; flies 9 m/s, nose down, legs trailing | 4.6 m/s | Rears up and stings forward under itself, a bite, both front legs; in the air a sting and a dive | Rears up, wings spread |
| Brine Maw | 0.9 m/s, bending from side to side; swims 2.2 m/s | 3.5 m/s; swims 5.9 m/s, legs along its sides | 6.3 m/s, for the beach. A second pair folds its back like a wolf: `Gallop` 5.3 m/s, `GallopFast` 9.5 m/s. In leaps 9.0 m/s | Lunges and shuts its mouth, one hand across, sweeps its tail, swallows; in the water a bite and a death roll | Rears up on its tail and comes down with all its weight |
| Ironback | 1.1 m/s, one leg at a time; trots at 3.7 m/s | 7.9 m/s, a gallop that hardly bends its back | 12.0 m/s in long leaps; `Charge`: 14.1 m/s, horn down | Tosses with its horn, sweeps its head aside, rears up and comes down with both front feet; `Slam` | Slabs up, scrapes the ground |
| Shade | 1.2 m/s, head low and still; trots at 3.6 m/s | 6.4 m/s, a gallop | 10.2 m/s, the back folds and stretches; in leaps 8.7 m/s | Bites and shakes, snaps to both sides, a paw from above, pounces | Low on its front legs, teeth bare |
| Hollow Stalker | 0.9 m/s on all fours, 0.35 m/s sneaking; upright 0.9 m/s | 4.4 m/s, a scuttle close to the ground | 6.9 m/s, a gallop on its hands; in leaps 6.3 m/s | Rakes right and left, bites and shakes, stands up and comes down with both hands, pounces | Still, its head rolling from side to side, jaw open; or up to its full height, screaming |
| Fungal Siren | 0.75 m/s, hips swinging, head level | 3.4 m/s, arms trailing | 5.8 m/s, hands out in front | Rakes with one hand, then the other; both hands from above; pulls somebody in and holds on; a burst of spores | Leans in, hands open, gills showing |
| Vardik | 0.6 m/s, swaying like a lizard; trots at 1.7 m/s | 3.2 m/s, a gallop, spines laid back | 5.2 m/s; in leaps 4.4 m/s | Bites and shakes, claws from above, sweeps its tail from right to left, pounces | Low, mouth open, every spine up and trembling |
| Veloran | 0.9 m/s, heavy, head nodding; trots at 2.3 m/s | 4.5 m/s, a gallop that rocks the whole animal | 7.4 m/s | Pushes with its neck from right to left, rears up and tramples, kicks back | Head low, crest fanned out, scrapes the ground with a front foot |
| Thicket | 0.9 m/s, one hoof at a time | 3.1 m/s, a trot | 5.7 m/s, a gallop | Two branches down, the whole crown as a whip, both front hooves | Stamps left and right |

At their usual size. Speeds and times follow height: a giant is faster over the ground but swings its legs slower. `badmonsters check` measures sliding, parts under the ground and sudden turns. At the usual shape no foot slides more than 3 mm and nothing goes more than 1.2 cm under the ground, except the claws of the drifter with up to 4 cm and the branches of a dead thicket with 2.4 cm. With the longest legs a dying lasher pushes a knee 12 cm into the ground as it falls. With the shortest legs a leaping or eating mauler goes 6 to 8 cm deep. An ironback with short legs, a heavy body and a low head, all at once, slides up to 10 cm when it stomps, slams or eats: its chin is in the way. With several sliders at their ends, parts of a body can sink about 6 cm, and at 9 m tall a dead one about 13 cm. The claws of a 9 m drifter go about 10 cm deep. With very short arms the hauler and the stalker sprint and sneak on two legs.

Single parts from -1 to 1, one at a time (looked at in `Idle`, `Walk`, `Run`, `Attack`, `Sleep` and `Death`): walking holds, but for 4 cm of a mauler's elbow when its right arm is small, and so does most of the rest. What does not is mostly the run of the hauler, the mauler or the thicket when their legs or arms are no longer of one length, a few deaths, and the slinger's feet, which slide 2 to 9 cm while it stands or strikes when its legs are of other lengths. Many parts at once or far past the ends break more.

## Painting your own

Every take has **one** texture layout. All its levels, seeds and slider positions share it, so a painted texture always lands on the right places. How well it *fits* was measured with `badmonsters fit`, here for the brutes:

- One slider at either end: the skin under the painting is at most 1.18 times longer or shorter than on the design (90 % of the skin), and eyes, knees and navel lie at most 4 cm from where they were painted.
- All sliders at their ends at once: up to 1.34 times and 6 cm. Skin still looks fine, but a tattoo or a painted eye would show it.
- Sizes of single parts are put on after the texture, so a painting stretches with them and never moves.
- Sliders far past their ends can shift eyes and mouths under a painting. The app says so.
- Height changes only size, except that giants get thicker limbs and smaller heads.
- Between takes nothing fits: each needs a painting of its own.
- Aliens with all sliders at their ends: up to 1.34 times and 7 cm (the lasher: 1.23 times and 3 cm). Old ones: up to 1.52 times and 9 cm. The wailer: up to 1.23 times and 2 cm. The mauler: up to 1.27 times and 5 cm. The skitter is made of some eighty small pieces. Each keeps its place in the texture, but `fit` only measures the first one, the underside of its breast: up to 1.24 times. The same goes for the other bugs. Cocoon and nest: up to 1.4 times; the visor stays within 1 cm and the front opening within 5 cm, but the tip of the tallest tower moves up to half a metre when the towers get longer. The ironback: up to 1.28 times and 8 cm, with the long tail 1.54 times.

Limits worth knowing: about 0.2 % of the texture is claimed by two places (in the tight folds of the mouth and between fingers), and left and right do not mirror each other, so both sides can be painted differently.

## How it works

1. **Clay** (`Clay.cs`): the body is a function that tells how far any point is from its skin, made of muscles, fat and bones that melt into each other. It has no resolution.
2. **Cage** (`Cage.cs`): a coarse box model with a mouth, eyelids, fingers and toes. It is divided and shrunk onto the clay. Its structure never changes with sliders, which is why textures keep fitting.
3. **Layout** (`Layout.cs`): the pieces are flattened once, on the design of the take.
4. **Levels** (`Simplifier.cs`): points are only taken away, never moved, so all levels share texture and skeleton.
5. **Bake** (`Baker.cs`, `Hide.cs`, `Slick.cs` for aliens and old ones, `Pelt.cs` for fur, `Brinehide.cs` for the brine maw, `Ironstone.cs` for the slabs and the hide of the ironback, `Carapace.cs` for the shell and the lantern of bugs, `Scales.cs` for the skin and the spines of the vardik, `Furrowed.cs` for the hide, the crest and the feelers of the veloran, `Cinder.cs` for burnt shell with fire in its cracks): colour, normals, roughness and occlusion are read straight from the clay, with cracks, folds, plates, warts and scars that the triangles do not have.

   The wailer is built by the brute's maker and rig with parts of its own (`BruteMaker.Gaunt.cs`, `BruteMoves.Gaunt.cs`); its hair swings by itself (`HairSwing.cs`).
   Bugs (`BugMaker.cs`) have no skin that stretches: each plate and each piece of a leg is a closed hull on one bone, and they overlap at the joints. Their last level is a simple body of its own (`Far`), because twenty plates of four triangles each would fall apart. The scales of the armored kinds (`BugMaker.Armour.cs`) are cut from flat faces, and each lies on the shell below it, so they follow every slider.
   The slabs of the ironback (`Slab.cs`) lie on whatever is below them: each starts under the one before it, lifts off toward its free end, and is broken there into teeth that bend up.
   Wings are the exception: two thin sheets, one for each side, that bend over two bones. Their shapes are laid out flat: `Fan` in `Membrane.cs` for the moth, `Sail` in `Leather.cs` for the bat. The leech ray is one such sheet from tip to tip (`Mantle.cs`). The wirewasp's are glass (`Pane` in `Vespid.cs`): what lies in `Slot.Wings` gets a material that blends.
   The broodmother's belly is not transparent: `Clutch.cs` looks into it from every point of the skin and paints the egg that it meets.
6. **Proportions** (`Proportions.cs`): sizes of single parts stretch the finished skin and skeleton along the bones, and set the feet back on the ground. Which sliders a take has follows from the names of its bones, so a new monster gets them for nothing.
7. **Movement** (`Bodies/BruteMoves*.cs`, `Bodies/BruteRig.cs`, `Clip.cs`): a clip is written as where the feet and hands are planted and how the body leans. Legs and arms are solved from that, so it works for every slider position. Aliens, old ones, beasts and bugs have a rig of their own (`Bodies/AlienRig.cs`, `Bodies/AlienMoves*.cs`): any number of legs, and chains (tails, fins, feelers, tentacles) that hang on the body like things with weight, so they come late, swing on and lie down on the ground by themselves.

A new family is a class that derives from `Body`. It returns a `Sculpture` (parts, skeleton, zones) and its clips. Nothing outside `Bodies/` knows about legs.

```powershell
dotnet test tests/BadMonsters.Core.Tests -c Release
```

*A Bad Ideas Works tool, where bad ideas receive suspiciously serious engineering.*
