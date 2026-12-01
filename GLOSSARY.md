# Lumen Stones

Terms for the mod's restorative stone and hospital furnishings. These describe the agreed design, including content awaiting implementation.

## Language

**Lumenstone**:
The raw, uninfused base resource that every other light stone is a type of. It comes from rare veins and surface stacks, the Lumenstone ritual, and expensive fallback traders.
_Avoid_: Lumen chunk, its retired term; lumen stone as a separate family name.

**Infused Lumenstone**:
The family name for Glacite, Vitalite, Serenite, Verdite, Aegite, Ferrite, Sunstone, Animastone with Royalty, and Pyrinth when present.

**Infusion**:
A crafting bill at the Lumen ritual circle or Lumenstone altar that turns Lumenstone and any reagent into an infused Lumenstone, one for one, with no cooldown.
_Avoid_: Cutting; ceremony.

**Reverting**:
A bill at the same hosts that turns 10 infused stones of any allowed mix back into 8 Lumenstone. The reagents are lost, so reverting is never a source of Lumenstone. Pyrinth, Lunite and the dark stones can't be reverted.
_Avoid_: Uninfusing; refund.

**Darklight**:
A fixture's optional deeper crystal light, retaining its stone's hue. A roofed lit tile counts as darklight only when darklight sources illuminate it without any normal light reaching it.

**Lumen ritual circle**:
The cheap floor building that works infusion bills, and with Ideology hosts the Lumenstone ritual at reduced yield, with no room or fixture bonus.

**Lumenstone altar**:
The Ideology-only 3x3 upgrade to the Lumen ritual circle. It works the same bills and hosts the Lumenstone ritual at full yield, with room and fixture bonuses.

**Lumenstone ritual**:
The Ideology ceremony at a Lumen ritual circle or Lumenstone altar that turns ordinary stone chunks into Lumenstone on a settlement cooldown. It is the only sustainable source.

**Lumenstone shrine**:
An enclosed room containing a Lumenstone altar and at least one Lumenstone fixture, without beds, unrelated worktables, or a Sacrificial altar or Dark Stone fixture. A Lumen ritual circle in the room neither qualifies nor disqualifies it.

**Lumenstone ritual support**:
The weighted contribution of nearby Lumenstone fixture categories to a Lumenstone altar's ceremony quality and Lumenstone yield, at full strength in a shared enclosed roofed room and half strength outdoors.

**Glacite**:
A blue cooling infused Lumenstone adapted from Epochs - Pyrinth. The starter stone: its infusion needs no reagent.
_Avoid_: Crynth, its retired internal name.

**Verdite**:
A green and chartreuse infused Lumenstone associated with farming and plant growth.

**Ferrite**:
A slate-silver and copper infused Lumenstone associated with slow repair of buildings and gear.

**Vitalite**:
A pearl-white infused Lumenstone with a pale rose core, associated with restoration and sterility.
_Avoid_: Healing stone as a separate material name.

**Restorative cluster**:
A Vitalite hospital furnishing consisting of several crystals in a low, rounded housing.
_Avoid_: Vitalite cooler.

**Vitalite inlaid bed**:
A stone bed with a Vitalite crystal headboard and gold band.

**Vitalite bed**:
A bed made entirely from crystalline Vitalite, with stronger restorative support than the inlaid bed.
_Avoid_: Restorative casket, coffin.

**Fixture category**:
One of the four kinds a supporting fixture counts as: column, lamp (floor or wall), pylon (or Serenite's sanctuary shrine) and cluster. Support takes the highest weight in each category and adds them. Vitalite beds have no category: they give their own bonus but don't count towards support.
_Avoid_: fixture index.

**Support kind**:
Whether support comes from an enclosed room or a ritual radius. Room support is zero outside an enclosed roofed room. Ritual support counts fixtures in the host's room within its radius and is halved when that room isn't enclosed.

**Settings tab**:
A group of tunables in the mod settings window, such as Sunstone or Implants. Each tunable belongs to exactly one tab, and resetting a tab removes only the overrides it owns. A tab's availability switch is separate from the stone that gates an item: implant parts sit on the Implants tab but follow their stone's switch.

**Room support**:
The weighted restorative benefit supplied by an enclosed room's distinct Vitalite fixture categories: pylon, restorative cluster, column, and lamp (floor or wall).

**Serenite**:
A lavender infused Lumenstone with a deep amethyst core, associated with tranquility and restful rooms.

**Serenite room support**:
The weighted tranquility benefit supplied by an enclosed room's distinct Serenite fixture categories: sanctuary shrine, soothing cluster, column, and lamp (floor or wall). This is separate from Vitalite's medical room support.

**Aegite**:
A champagne-gold infused Lumenstone with a white-gold core, associated with fire suppression and gradual purification.

**Aegite ward**:
An active Aegite column, tripod cluster or sentinel pylon. The strongest covering tier alone services each fire or filth target; lamps provide illumination only.

**Lunite**:
A pale silver-blue crystal with a moonlit-indigo core, converted from Sunstone at night at a Lumen ritual circle or Lumenstone altar. It only goes into Lunite stabilizers.
_Avoid_: Moonstone.

**Lunite conversion**:
The nocturnal turning of 25 Sunstone into 25 Lunite, startable between 20:00 and 04:00 and run as a ritual with Ideology or a four-hour job at the circle without. The Sunstone is spent only on success, which also starts a settlement cooldown.

**Active-effect gate**:
The single rule, per fixture, that decides whether its active effect may run and who pays: toggled on, not interrupted, and paid from its network's energy account. With Sunstone off, Solar active effects are free; Warp ones never are. A fixture with a continuous drain is polled by its network every pass.
_Avoid_: Solar toggle logic, powered check.

**Effect switch**:
A global mod setting, keyed `<Tab>.effect.<id>`, that turns one effect off for everything, including fixtures already built, worn gear and implants. It differs from availability, which only blocks new content, and from the per-building Solar or Warp active effect button. Most apply at once; those that change definitions need a restart.
_Avoid_: effect toggle, which reads like the building button.

**Energy account**:
The per-map ledger behind each network (Solar or Warp) that holds the depletion state and takes payments per event or continuously. The network decides only where stored energy lives and how a withdrawal is spread across its collectors and batteries.

**Settlement cooldown**:
A ritual recharge shared by every circle or altar on one map, such as the Lumenstone ritual, Lunite conversion, Crystallize Dark Stone, Harvest Warp Energy, Raise a work husk, Attunement and Binding.

**Active effect interruption**:
A map event, registered once for the Solar network, the Warp network or both, that pauses fixture active effects. A solar flare interrupts both networks and stops Sunstone collection. Passive effects, implants, prosthetics and worn gear are unaffected.

**Lunite stabilizer**:
A 1x1 fixture that links one-to-one to a Solar or Warp active-effect fixture within 4 tiles so that fixture keeps running through interruptions. It draws no energy and never links to collectors or arrays.

**Ferrite warhammer**:
The Ferrite melee weapon that can stun living targets and slowly mends itself and the wielder's worn apparel and weapons for free.

**Aegite shield**:
The Aegite utility-belt shield giving +25 percentage points of sharp and blunt armour and immunity to catching fire.

**Aegite shield charm**:
A smithy-made utility-belt personal shield in the style of a shield belt. It needs no Solar energy and ignores interruptions, and shares the belt slot with the Aegite shield.

**Aegite shield projector**:
The 2x2 Solar fixture, unlocked by Aegite bastion, that raises a 10-tile dome stopping hostile projectiles, mortar shells and bombardments and crushing hostile drop pods and tunneling infestations at a cost in dome hit points.

**Sunstone**:
An amber-citrine infused Lumenstone with a blazing solar-gold core, used to build sunlight-harvesting collectors (`Sunstone collector` and `Sunstone array`), wireless storage batteries (`Sunstone vessel` and `Sunstone obelisk`) and the `Sunstone axe` rather than decorative lamps or columns.

**Solar energy**:
The natural daylight harvested by unroofed Sunstone collectors and stored in Sunstone batteries across the map to wirelessly power the active effects of infused Lumenstone fixtures.
_Avoid_: Sun charge, Lumen power.

**Animastone**:
A seafoam-teal infused Lumenstone with a pale opal core, associated with psycasters, meditation and anima trees. It exists only with Royalty. Its fixtures are meditation foci for tribal and noble psycasters, and anima trees don't treat them as artificial buildings.
_Avoid_: Anima stone, Animite.

**Animastone room support**:
The weighted meditation benefit supplied by an enclosed room's distinct Animastone fixture categories: pylon, cluster, column, and lamp (floor or wall). It speeds psyfocus gain and neural heat recovery only while a pawn meditates in the room. This is separate from the Solar active effects of the cluster and pylon, which work by radius and outdoors.

**Anima attunement**:
The research project that unlocks Animastone infusion, its fixtures, the Animastone circlet and the Animastone staff.

**Dark Stone**:
The raw smoke-violet and eclipse-charcoal crystal of the dark stones, made by converting Lumenstone in a sacrifice ritual. It never spawns or sells.
_Avoid_: Dark lumen chunk, dark Lumenstone.

**Sacrificial altar**:
A dark ritual building where a bound prisoner, slave or colonist is sacrificed to convert a set amount of Lumenstone into Dark Stone or to harvest Warp energy. Its bills turn Dark Stone into the dark stones.
_Avoid_: Dark ritual circle, blood altar.

**Dreadstone seed**:
A stake of Dreadstone seed crystal hammered into a pawn's chest. It keeps them alive while it grows through their organs over about four days, with pain nothing relieves and random bleeding cuts, and it can't be removed or cured. A pawn who survives to full growth is consumed and leaves more Dark Stone than the crystal cost. A pawn who dies earlier leaves none.
_Avoid_: Dark seed, Dark Stone parasite, infection.

**Dark Stone shrine**:
An enclosed room containing a Sacrificial altar and at least one Dark Stone fixture, without beds, unrelated worktables, or a Lumen ritual circle or Lumenstone fixture.

**Dark Stone ritual support**:
The weighted contribution of nearby Dark Stone fixture categories to a Sacrificial altar's ceremony quality, Dark Stone conversion and Warp energy harvest, at full strength in a shared enclosed roofed room and half strength outdoors.

**Warp energy**:
The stolen life force harvested at a sacrificial altar and stored in nearby Bloodstone batteries to wirelessly power active Sanguinite, Dreadstone and Hollowstone fixtures.
_Avoid_: Animus, Vitae, Harrow, Soul charge.

**Bloodstone**:
A clotted-garnet dark stone with a magenta-violet core, used to build Warp energy storage batteries (`Bloodstone vessel` and `Bloodstone obelisk`) rather than decorative lamps or columns.
_Avoid_: Tetherstone, Noctolith.

**Sanguinite**:
An arterial-crimson dark stone with a scarlet-ruby core, associated with slowed bleeding and the Warp-powered regeneration of permanent scars and missing body parts.
_Avoid_: Vitae-clot.

**Dreadstone**:
An obsidian-black dark stone with a smoldering blood-orange core, associated with prisoner and slave subjugation, hostile combat terror and siphoning Warp energy from dying enemies.
_Avoid_: Malachor.

**Hollowstone**:
A bleached bone-ivory dark stone with an abyssal-cyan hollow core, associated with pain and mental-break suppression and the binding of tireless Work husks.
_Avoid_: Morbidite, Ossuarite, Vesperite.

**Work husk**:
A sacrificed humanlike raised at a Sacrificial altar and bound to a Hollowstone pylon. It works only hauling and cleaning, can be drafted, and has no food, rest or pain while sustained by Warp energy. It collapses unconscious if Warp energy is depleted or its pylon is lost. Needs Anomaly.

**Stone implant**:
An infused Lumenstone or dark stone set in a pawn's torso, giving one benefit and one matching drawback. A pawn can hold one light and one dark implant.
_Avoid_: Stone graft, attunement stone.

**Crystal prosthetic**:
A replacement body part made from an infused Lumenstone or dark stone. Light parts have no drawback. Dark parts are stronger and carry one.

**Dormant**:
The state of an implant, crystal prosthetic or Dreadstone seed after surgery and before activation. A dormant part has no stone effect, except that a dormant Dreadstone seed still causes its lodged pain.

**Attunement**:
The ritual at a Lumen ritual circle or Lumenstone altar that activates dormant light implants and crystal prosthetics. Without Ideology, it is a job at the circle.

**Binding**:
The ritual at a Sacrificial altar that activates dormant dark implants, dark crystal prosthetics and the Dreadstone seed.

**Twinstone cell**:
A carried cell holding solar and Warp energy, charged only at home, that eases implant drawbacks for pawns away from home.
_Avoid_: Mixed battery, portable vessel.

**Sunstone cell**:
The Solar-only carried cell made without Ideology, with two Sunstone crystals. With Ideology the Twinstone cell replaces it.
_Avoid_: Sunstone battery, which suggests the Sunstone vessel and obelisk.

**Add-on**:
A separate mod built on Lumen Stones, such as Lumen Golems, that plugs in only through Lumen Stones' public extension surface.

**Add-on settings tab**:
An add-on's own tab in the Lumen Stones settings window, with an optional availability switch, effect switches and tunables. Its values are saved with Lumen Stones' settings under the add-on's key prefix, and its reset clears only those.

**Add-on cooldown**:
A settlement cooldown an add-on owns for its own circle or altar ritual or job. Like Attunement's, one runs per settlement and every circle and altar shares it.

**Room fixture query**:
What an add-on reads about a room's light-stone fixtures: whether the room is enclosed and roofed, whether it holds a Dark Stone fixture, and the strongest fixture weight per family and category. Ferrite, Verdite, Aegite and Glacite fixtures appear in it although they give no room support of their own.

## Artwork process

These terms apply from 2026-11-12 ([ADR 0001](docs/adr/0001-artwork-approval-is-the-release-contract.md)). Earlier records often say "selected" for what is now approved; read them as written.

**Candidate**:
A generated or edited image offered to the user for a choice. Rules and measurements are reported beside it.

**Selected**:
A candidate the user has chosen to keep refining. Nothing about it is protected yet.

**Approved**:
Final. The user's approval binds the source image, its recipe and the export they were shown. Its design pixels never change afterwards unless the user names the piece for a redo.
_Avoid_: accepted, signed off, final selection.

**Derived file**:
A file computed from an approved export by recipe, such as a mirrored view, a charge frame or a UI icon. It adds no new pixels, so it needs no separate approval. A view with new pixels is a candidate.
