# GDD

## Game Concept
A single-player idle RPG inspired by old MMORPG progression systems, especially Ragnarok Online. The game replaces long grind sessions with offline farming, while preserving the emotional intensity of manual refinement systems. The core fantasy is waking up to a full inventory and manually risking it all, one refine attempt at a time.
The game is not about constant interaction. It is about anticipation, choice, and consequence.

## Core Loop
The player selects a region and can stay there actively or leave the game. While offline, the character automatically fights enemies in that region, accumulating weapons, refinement materials, gems, and gold. No refinement or gem application happens automatically.
When the player returns, the loop becomes active and intentional. They review what they earned, decide which weapons are worth investing in,, and manually attempt refinements. Progression is validated by pushing regions and defeating bosses that act as DPS checks.

## Regions and Progression
The world is divided into regions. Each region has its own enemy pool, enemies have drop tables, and eggs (can be treated as enemies). Enemies drop both equipment and materials, with higher regions introducing different refines and more dangerous risk–reward opportunities.
Within regions, the player can progress a limited number (four). After that, a boss appears. Bosses do not kill the player. Instead, they must be defeated within a fixed time window, similar to Clicker Heroes. If the timer expires, the boss resets. Defeating the boss unlocks the next region.
Items and Inventory
All items except weapons are stackable. Weapons are unique instances and are the emotional core of the game. Each weapon carries its own history, refine level, gem slots, and bonus attributes.
Weapons drop frequently (also use table drops) but only a few are worth refining. This creates natural selection pressure without explicit rules.

## Weapons and Stats
Each weapon has base attack damage and attack speed. In addition, it rolls a multiple bonus attribute, such as increased damage against specific enemy types or bosses.
Weapons also have between one and three gem slots depending on the level. These slots significantly affect long-term power and define weapon identity.
Refinement primarily only increases damage.

## Refinement System
Weapons can be refined from +0 up to +9.
Each refinement attempt consumes gold and a list of refinement materials. The chance of success depends only on the weapon level, not on the materials used. Early levels have high success rates, while higher levels drop sharply into dangerous territory.
Failure destroys the weapon entirely.
All refinement is manual. Each attempt is a deliberate action with a full animation, sound design, and result reveal. There is no batch refining and no offline resolution.
Every refine attempt must feel like a moment. Surviving high-risk attempts creates emotional attachment and implicit storytelling.

## Player stats
Players only have a level.
Refinement Presentation and Feel
Refinement is intentionally theatrical. Animations vary slightly each time, including timing, sound, and visual effects. Higher refine levels slow the process, darken the screen, and heighten tension.
Destruction is loud, dramatic, and impossible to miss. Silence is never used for failure.

## Eggs and Gems
Egg density varies by region from the enemy pool, treated just like an enemy. Eggs must be destroyed to obtain gems.
Gems provide modifiers such as flat damage, attack speed, damage against enemy types, or rarer special effects. Gems have rarity tiers from +0 to +5.
Weapons have limited gem slots. Applying a gem to a slot has a failure chance. Failure can destroy the gem, damage the slot. This mirrors the refinement system and reinforces the game’s core theme: power is always earned through risk.

##Idle Design Philosophy
Idle time exists to generate opportunity, not outcomes. The player never logs back in to discover silent losses. Instead, they return to a pile of potential and must actively choose how much to risk.
Manual play is intentionally inefficient for farming but efficient for decision-making. Idle play is efficient for accumulation. This preserves agency while respecting limited playtime.

## Emotional Goals
The game aims to recreate the feeling of old MMO refinement systems: tension, superstition, ritual, and loss. Success should feel earned, not guaranteed. Failure should hurt just enough to make success meaningful.
The ideal emotional state is:
“I know this is a bad idea… but maybe this one survives.”

## UI
The game is heavily focused on UI. They must command. The player always sees the region selector and the current level + exp. They can open inventory and refinement screen and equip weapon screen. Inventory must support filtering by refines, weapons, gem and tier level (both for weapons and gems)

## Idle processing 
There's a simulation system to process x hours outside at region y. This calculates each enemy rough time to kill for enemies in that region. Then with the number of killed enemies it processes the drops for that bunch.

## Static Data definition 
There are regions. Regions have a pool of enemies. Enemies have hp, xp when defeated, a type and a drop table. Drop tables have a pool of items that can be dropped, each one with a chance. An enemy can only drop 1 item or none from that pool. Items can be weapons, gems or refines. Weapons have base damage (and increment per level), attack speed, required player level, number of gem slots, and a refine chance table, and a refine requirements + gold array . Refine chance table is a shared data. Gems have a stat modifier, a type. Refines have nothing. Modifiers change the weapon and more. probably some specific class for each

## Instanced Data
Specifics of instanced Data, what is not here is fetched from the static data
- Regions have nothing special
- Enemies have current hp.
- Items are shared children classes
- Weapons have current level, instances of modifiers, gems applied. Not stackable
- Refines are just instances on the inventory, stackable 
- Gems are also stackable per level. The modifiers are static data.

