# combat system

my goal for this combat system is to make it feel intentional and that every move you make has meaning
it should be satisfying and rewarding

my audience is mainly people aged 12-25 years old. many of them would like real-time physical combat probably like gta 6 or ff7 remakes, but i want to take a hybrid approach similar to xenoblade 2. i love the switching mechanic which feels extremely smooth, but wnat to keep the tactical nature of xenoblade 2 and the feel of ff7 as well. the combat system should be layered and complex, but also fun. 

## mechanics

1. normal attacks
    * characters will manually attack enemies to charge up their movesets/abilities
2. abilities
    * characters will have access to 6 abilities at a time (3 to ijk, and 3 to IJK)
    * melee abilities charge from attacks
    * ranged abilities charge over time
3. talents
    * powerful ability that can trigger elemental combos (mapped to l and L)
    * charge using abilities
4. combos
    * physical combos
        * stagger, incapacitate (no aggro), disable (prevent from using last move), fell (big damage)
    * elemental combos (talents only)
        * apply one element, apply another element, and then the combination of the two characters can finish the combo
    * combo combos
        * physical + elemental combos = more damage
        * physical + field entities = more damage
        * elemental + field = enhancement or debuffing
        * all three = more damage + special text/animation
5. environment 
    * applied by finishing elemental combos
    * terrain effects can be used (droughts, storms, spring, earthquakes, charge) 
        * terrain effects hyperbuff 2 elements, and debuff the other three
    * field entities
        * spikes, roots, flames, floods, fissure
        * temporary and apply special effects
6. partner attacks
    * switching: switch between vanguard/rearguard with your partner and attack to switch melee/ranged
    * coordinated attack: replaces (L or shift+l) happens when you get the friendship level up and both talents are ready
        * does massive damage + additional buffs and progresses the combo by 2 stages.
7. buffs
    * stances (per character + only one active at a time + activated through ability)
    * regular buffs + debuffs (damage over time, stat buffs/debuffs, invincibility, etc)
8. morale
    * built through playing (attacking, evading)
    * spent on coordinated attacks, stances, and character switching

## implementation
1. combatant (actor component)
    
