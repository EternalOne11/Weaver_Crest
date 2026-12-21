# Version History

## 1.0.0
Public Release

### 1.0.1-1.0.11
- **X.1** Fixed binding timings... I forgot to fix this oops...
- They should now both properly line up timing wise, in the same way the vanilla ones do.
- Plus the tiny half frame display of the vanilla bind effect should be removed.
- **X.2** Fixes weird error that was causing some people's builds to not work correctly... 
Tied to either thunderstore.toml or ResourceUtils.cs. (probably system language issue)
- **X.3** Fixes issue with R2Modman, breaking the language file folder... (causing bugged text)
- **X.4** Fixed a stupid mistake and cleaned up a small amount of unused code. (I accidentally removed the deps.json *facepalm*)
- **X.5**  Fixed it so half silk disappears once you unequip the weaver crest... (has this previously but removed it accidentally during cleanup)
- Changed the display health value of the noodlevyrm to be accurate. (This is for health viewers and debug mod)
- **X.6**  Fixed invincibility frames upon a down attack hitting an enemy not activating...
- **X.7** Fixed hunter's jounrnal text... I made a mistake in 1.0.3 that caused this issue and the 1.0.4 issue.
- **X.8** Made it so the charge slash swipe now deals heavy damage
- **X.9** Buffed horizontal slash range by ~7.4-8% (7.4 total hitbox size, but 8% relative to hornet)
- **X.10** Parries now will refund silk.
- A bugfix for an occurance that can cause multiple of the crest to appear in the inventory.
- **X.11** Hotfix for Needleforge 0.10.0

## 1.1.0
- Added a corpse in Mount Fay, to bind for the crest. (chapel not done yet)
- Now requires Modmenu 0.8.0 as a dependency
- Now requires Needleforge 0.10.0 and removed unneeded bugfixes that are now included in it, due to my pull request.
- Added a config to swap the middle red tool slot with either of the silk slots.
- Changed the slash effects of slash alt, charge slash and down slash, to be thicker.
- A config option to unlock the crest without binding the corpse
- Merged half silk after bind, into essential refunds.
- Moved parry refunds to function under the essential refunds option
- Updated Italian translation made by Banana Joe
- Config option reordering (in the next modmenu update, implementing my pull request)
- Improved item pickup logic, so it can be made compatible with Randomizers. 

### 1.1.1-1.1.9
- **X.1** Fixed Respawn point on binding the crest being wrong...
- **X.2** Turned hold bind on by default (will require manual change in config settings for people updating) **major gameplay change... honestly should have enabled it from the start.**
- Expanded parry refunds to many projectiles from bosses and enemies.
- Added more objects to refunds, like chests, bells, and bellbeast babies.
- Fixed the visual annoyance of half silk use spamming the spool animation, when you reach the spool limit.
- Adjusted ordering system to match changes in modmenu config sorting logic.
- **X.3** Fixes down attack pogos not providing the correct amount of height, in some instances.
- **X.4** Now requires Mod menu 1.0.0
- Silk refunds now apply to rosary and shellshard objects. (had a change of opinion)
- Many missed and misc objects added, including weavenest doors, shakra rings, and moss berries.
- **X.5** Added a few more things I missed to refund system, mainly floating objects which you can pogo.
- **X.6** Mistake upload no changes from 1.1.5
- **X.7** Removed half silk after bind. Given the context of vanilla gameplay, along with the buffs to the refund system, switching to hold bind, and the half silk heart, this feels unneeded... (also didnt like how it played during testing... just wait for the silk hearts to regenerate) 
- **I compiled the wrong build so it was not in 1.1.5 oop, and failed to replace it... causing 1.1.6)**
- **X.8** Reworked half silk cost timing... (to fix bugs and make it follow the hitbox, which fixes many visual and timing issues) **Overall its now delayed until after the attack ends, instead of happening instantly**
- This also includes additions to refunds, like breakable and hittable signs.
- **X.9** Cleaned up the refund system a bit, and also added some new things to the system.
- Removed hit logger I accidently left in 1.1.9

## 1.2.0-1.2.3
- Sea of Sorrow Compatability (new refunds not included)
- **X.1** Added silk refunds to new things added in Sea of Sorrow
- Fixed some issues tied to binding the crest (due to dlc)
- **X.2** Added compatability to Crest Wheel.
- **X.3** Refund additions, including door clanks, npcs that you can hit, void masses, and a few oversights and bugs fixed. 
- Added Config option for all breakable objects to refund silk... Off by default
- Added compatability with debug mod menu
- Hopefully fixed bug causing weaver corpse to not spawn. 
- (I decided to include things I had decided against, due to plans to semi nerf the bind to make it more distinct from seafarer)


## Playtests pre 1.0.0
### PT1
First playtest

### PT2
- Slowed down the attacks. (up and slash)
- Down attack cooldown reduced.
- The mask break now causes the screen to go to black
- The sister splinter vines and wood wasp nests no longer give silk.
- Removed glow from hitting enemies (was an oversight on my part)
- removed half silk when switching off the crest
- Half silk now merges with silk hearts (also bench regen, capping silk at 1 per silkheart like vanilla, instead of keeping the half)
- Muckmaggot degredation speed is now doubled for half silk notches. (attacking resets - it still, because silk hearts reset degredation effect) 
- Brought back the dash slash grunts...

### PT3
-  Mossberry+halfsilk merge interaction
- Fixed white flash spam at 9 silk, with no silk extensions)
- Bind cancel included (config option) (disabled by default)
- Mask break removed for lifeblood (config option) (Allowed by default)
- 0.5 silk upon reaching 0 silk from a bind. (config option) (disabled by default...)
- 15% Silk skill damage reduction. (config option) (disabled by default...)
- Audio now scales with volume settings (I think) 
- Several Translations thanks to Ansbach and Mudkip2302

### PT4
- Updated bind to finish the bind, before it cancels.
- Half knockback (config option) (disabled by default)
- Barnicles now can be attacked properly
- Experimental Needolin Half silk (uses acid filter)
- hurt grunt sounds now follow voice toggle.
- The last mask effect now triggers when you trade your 2nd to last mask
- Removes a grunt sound during charge attacks. (was having issues)

### PT5
- Experimental build with silk refunds...
- (essential ones are the only ones enabled by default)
- Known missing things are the white flowers in shellwood
- the red balloons in huntersmarch/marrow, and levers.
- breakable config uses all that have bounce mechanics on it. (on the chopping block)
- Parry refunds haven't experimented much
- 1 bug fixed this time. (silkthread 9 silk spam) 
- And a config for which slot, the silk slot binding puts it into. 

### PT6
- Icon.png now included
- Silkspeed anklets now use the same logic as needolin)
- Lifeblood changed to only give 1 mask upon conversion. (Lifeblood config removed.)
- Down attack into water fixed.
- Bind Sound issues, upon cancel are fixed.
- Weird audio bug with empty crest fixed
- Some minor value tweaks and minor code cleanup...

### PT7
- Added inherit half silk heart, which regenerates 0.5 silk, when you have no silkhearts. (bind 0.5 silk config feature removed)
- Set silk skill damage to 85% (removed config) 
- Spa's now have a minor interaction with half silk, like Sylphsong
- Wraiths and Clawmaidens can now take your last half silk
- Wisp Lantern can now use only 1 half silk. (config option off by default)
- Fixed charge attack voice lines not scaling with settings

### PT8
- Replaced the Placeholder Acid filter for half silk use, with a proper animation.
- Yellow and Blue slots are now locked.
- 4 memory lockets have been added across the map.
- Mt. Fay, Citadel Spa, Putrified Ducts, and Wisp/Underworks connection.
- Many refund fixes...

### PT9
- Eva wire walls, prison walls, coral tree pearls... and cages now refund silk.
- Finalized Memory locket locations...  (besides spa)
(new custom platform in ducts...)
- Moved MT fay one, and added a corpse behind it.
- Removed Parry refunds... (I don't like gameplay it would provide... and its too tedious to code)

### PT10
- Refunds should be finalized now...
- Only exeptions I can think of are red memory and new act 3 obsticles... But I think they should work out of the box...
- Also made it so half silk can start needlin and silkspeed anklets.
- Also minor up attack speed increase.

### PT11
- prevented platform disapears when exiting the same room in a save then rentering upon reloading...
- Locketplatform also fails to line up on the bottom side.
- default slashes can be turned around,and cause a minor visual issue.
- Charge attack might need a minor windup hitbox change...
- Down attack visual misalignment
- Down attack dash bug.
- Down attack drifters bug
- Mask trade on final mask... during dash attack and charge causes hornet to freeze...  Probably from the changes in hit trade behavior I did previously to make the last mask effects work
- Down attack minor hitbox adjustments? 
- Plus noodlevyrn hunters journal entry. 

### PT12
- Added Readme file...
- Improved down attacks logic... (to match vanilla)
- down attack and slashes now have the traditional followup dash to idle animation...
- Dashattack slight tweaks and cleanup.
- Damage effects redone.
- it should has removed the delay of the last mask effect...
- Basically the damage is treated the same way as normal, without the invicibility or the freeze.
- Some minor silk mechanical behavior changing... 
- Minor Dash attack improvements
- small typo fix. 

### PT13
- Added back in the half silk config bind
- Added in the noodlevyrm... WIP (a placeholder can be found in bonebottom)
- Fixed a minor up attack visual bug.
- Hunters journal has a placeholder image...

### PT14
- Now requires Assethelper
- noodlevyrm fully implemented, and has 3 spawn locations... Memorium, voltnest after voltwyrm death, and spa guarding memory locket.
- changed config defaults
- half silk after bind is true by default
- hold to bind is disabled by default.
- Up attack bugfix... (no more canceling by jumping)

### PT15
- Fixed up slash animation sometimes canceling...
- Fixed up slash cooldown reset on hitting the ground.
- Improved sound logic for noodlevyrm
- Fixed charge attack slightly accelerating fallspeed.
- Lowered charge attacks being effected by gravity to 25% when falling from it.. (you  can gain a slight amount of height with certain timing)

### PT16
- Changed charge attack gravity to 40% from 25*%... reduction. (to compensate for a change) (was closer to 30% before due to a bug)
- Added config to switch between 40%, 80% gravity reduction.
- Removed the 15% silk skill damage nerf.
- Reworked clawmirrors reducing its hitbox by 20%. (and fixed a damage bug)
- Fixed being able to pogo on sawtooth circlet...
- Rewrote the slash attack...
- To fix dash not being able to be used in the oposite direction you attack.
- the slash effect turning around, with you...
- Also making it more in line with vanilla attacks.
- Made the attack speed slightly faster... from 0.48 to 0.47 seconds per attack (maybe set recovery from 15 to 13...)
- Fixed audio issue with noodlvyrm

### Thunderstore release
Changes since final playtest.
- Minor hitbox improvement... (timing wise) extened by 2 frames to match slash effect... 
- plus expanded the hitbox by like 4%... (and improve slash animation placement)
- fixed the up slash not having a hitbox during the final slash effect frame.
- You no longer take damage during silkheart scenes and widow memory.
- Noodlevyrm has a proper journal picture
- New corpse assets in mt fay and ducts
- Weaver crest no longer gives 1% (for now) will be added back with chapel.
- Added 2 oversights to the refund system.
- Fixed a bug where the moveset reverts to hunters, when you enter on a save not on a bench.
- Cleaned up a tiny bit of code...
