# Game Design Document

## Game Overview

### Introduction
Deeper is a 3D platformer game where you won’t have to go up but down! You will start right at the highest point of the map and you will have to go deeper and deeper.
Explore different paths and solutions to reach the bottom of the map without hitting the ground too hard.

### Objective
The goal of the game is to reach the bottom of the map without dying for the fall damage.
To do this you have to reach and land on different tricky platforms and structures minimizing the fall damage, in fact for each landing you will take damage proportional to the height of the fall. 
For this reason, you have to choose the best way to go down staying alive.

### Features
* 3D
* Third Person view
* Single player
* Platformer

### Look and feel
In this game you will find yourself at the top of an abyss with the only objective of reaching the bottom. When you are on a platform you have to look around the world and choose the next platform to land on.
Your decisions are important and greatly influence the descent: maybe by choosing an easy platform you will find yourself facing a more difficult route than you imagined, 
maybe by risking difficult routes you may come across tools that can help you on the descent... or maybe not! The only certainty is that with every fall you take damage and the higher the fall the more you
get hurt. Your curiosity pushes you deeper and deeper into this abyss, but you won't be able to climb back out. How much are you willing to risk?

### Platform
* PC - Windows, Mac

### Audience
The intended audience is primarily for casual gamers since the mechanic is very simple and there isn't a main story.
Since the game does not include violence or other malicious actions, it can be played also by kids.

### Marketing
The game is a sort of opposite of a classical platformer game like Only Up or Getting Over It.

## Gameplay

### Overview
The gameplay will consist of jumping and landing on platforms around the world, finding useful items, don't dying due to the fall damage and reaching the bottom alive.
The player will control the movement of the main character: he can move around each platform and he can also move in mid air when jumping (but with a very slower speed).
Furthermore the player can use the items he finds along the way to receive great help in the descent. Since there aren't any enemies, attack actions aren’t needed.
At the beginning of the game the player will find himself on a platform at the top of the map, then he has to choose what path is better for him to be crossed and finally jump on the platform.

### Game Difficulties
There is only one level and one open map but it's possible to approach it with 3 types of difficulty:
* Easy: there are more chests in the map + there are some checkpoints in the map where you can re-spawn when you die
* Normal: at the starting platform you will find a "Checkpoint object" + there are fewer chests in the map + no checkpoints in the map
* Hard: no starting help + very few chests in the map + no checkpoints in the map

### Items
On some platforms you can find chests with a random item inside that can be very useful in the game. Inside a chest you can find these types of items:
* Bandages: heal a quarter of life (common)
* Medikit: heal half of life (uncommon)
* Gravity Potion: gravity scale is reduced for 3 seconds at the next jump (rare)
* Fall Potion: fall damage is reduced by 25% for the next significant fall (rare)
* Checkpoint: a checkpoint that you can set wherever you want to respawn from next death (super rare)

### Levels
In this game there is only one level with an open map that can be crossed in multiple ways. The structure of the map can be summarized in:
* The map represents an abyss that goes deeper and deeper, surrounded by mountains and rocky walls.
* The map can be divided in 4 different layers that represent 4 increasing difficulty (the further down you go, the more difficult the game becomes and new obstacles are added).
* Each layer has several paths that can be crossed (except the last one which has only one path).
* Each path is unique and represent a different aspect of the game, the player must decide what path is best to cross depending on the difficulty of the path and the objects he finds.
* At the bottom of the abyss there is a strange fog that instantly kills the player.
* To win the game you need to reach the temple at the bottom of the abyss by following a path.

### Flowchart
Below some screenshots to show all existing paths that can be chosen (names are only indicative):
* Firts Layer:
  * Mountains:
   <br>![Mountains](images/Mountains.PNG)
* Second Layer:
  * Water Path:
    <br>![Water](images/Water.PNG)
  * Lava Path:
    <br>![Lava](images/Lava.PNG)
  * Cave Path:
    <br>![Cave](images/Cave.PNG)
  * Air Path:
    <br>![Air](images/Air.PNG)
* Third Layer:
  * Rocks Path:
    <br>![Rocks](images/Rocks.PNG)
  * Falling Path:
    <br>![Falling](images/Falling.PNG)
  * Running Path:
    <br>![Running](images/Running.PNG)
  * House Path:
    <br>![House](images/House.PNG)
* Fourth Layer:
  * Final Path:
    <br>![Final](images/Final.PNG)
  * Temple:
    <br>![Temple](images/Temple.PNG)

### Controls
Actions | Primary key | Controller (PS4/PS5)
:-: | :-: | :-:
Move Up | W | Left Joystick (Axis Y) 
Move Down | S | Left Joystick (Axis Y)
Move Right | D | Left Joystick (Axis X)
Move Left | A | Left Joystick (Axis X)
Look | Mouse | Right Joystick
Jump | Space | X Button
Sprint | Left Shift (hold) | R2 Button (hold)
Interact | E | SQUARE Button
Inventory | I | TRIANGLE Button
Use Item | Left Mouse Button | X Button

## Story

### Synopsis
CJ is a creepy hunter hungry for adventure and riches. One day he learns of the existence in the world of
a huge hole in the ground of unknown depth. Legends say that at the bottom of this abyss there is the greatest treasure that man could want, however no explorer has ever returned to the surface and for this reason it is said that the abyss is a magical and dangerous place from which to stay far.
CJ doesn't believe in these stories and is convinced that the explorers never returned home because what they found at the bottom was so priceless that they never wanted to return home. So the guy decides to venture into the abyss but what awaits him is very different from what he imagined. 

### Narrative devices
Several backpacks and diaries written by other explorers can be found in different points of the map and tell different stories that describe the truth of the abyss.

### Subplots
In each of these stories, the explorers face unique challenges and embark on personal journeys, in search of meaning, treasures, or simply a way out. However, each of them ultimately confronts death or mystery, highlighting the fleetingness of life and the inevitability of the unknown.

* Marlowe: An enterprising explorer in search of an ancient treasure hidden along a mysterious river. His journey takes him through unknown lands, but ultimately, he finds himself in a dead-end alley with no way out, where he builds a shelter and meets his solitary end.

* Liam and Mia: Two lovers who venture together on an exploratory journey. However, due to Mia's pregnancy, they must separate, with Liam continuing the journey while Mia faces a different path inside a cave. Their bond is evident even after separation, culminating in the discovery of Mia and their child's bones, waiting for Liam in the cave.

* Eamon: A wise explorer who encounters a mysterious place, searching for crucial items that will aid him in his journey. At the end of his path, he finds the bones of Liam, Mia, and their child along with a letter inviting him to join them. His mind is tormented by the inability to understand the strange laws governing the place, questioning his wisdom and intelligence.

## Game Characters

### Character design
![CJ](images/CJ.PNG)

CJ: The protagonist of this game who is a brave explorer that has decided to face the abyss and go deeper and deeper.

![God](images/God.PNG)

Divinity: The divinity of the abyss which tells to the player the true meaning of his journey (when he reachs the end of the game).

## World

### Overview
The world of the main level is composed by a huge abyss that starts with a realistic scenario and becomes more fantasy as you go deeper. In particular the abyss is divided in 4 layers which represent also different levels of difficulty: the first layer is at the start of the map, on the surface, and has the most realistic part of the map. The second layer starts adding fantasy features such as floating platforms, while the others below add different behaviours to the platform (for example they can move). The map presents different path that can be crossed and different unique locations that can be reached.

### Main Features
* Travel:
  * It is only possible to move downwards, i.e. it is not possible to go back up once you have gone down.
  * You can choose different paths but once undertaken it is impossible to go back.
  * There are many intersections where it is possible to switch routes.
* Physics:
  * Physics vary as you descend into the abyss.
  * In the first layer physics of the world reflects reality.
  * In the second layer physics is disrupted and platforms can float.
  * In the third layer physics is rewritten and platforms can move through strange magical forces.
  * In the fourth layer physics is uncontrollable and unpredictable.
* Weather and lights:
  * The map is set during a clear day.
  * Due to a refraction caused by the gases present in the abyss, the sunlight is transmitted along the entire abyss.

## Media List

### Music and Sounds:
Intro Song, Ending Song - Letizia Zanon
<br>Divinity Voice - Elisa Scarlatini
<br>Environment Sounds - https://www.youtube.com/watch?v=DWxgFD5Qgd4&t=1408s , https://www.youtube.com/watch?v=6tElLiciXE8

### Game Assets:
3D Objects:
<br>https://assetstore.unity.com/packages/3d/environments/landscapes/free-rocks-19288
<br>https://assetstore.unity.com/packages/3d/environments/ancient-ruins-in-the-desert-part2-19178
<br>https://assetstore.unity.com/packages/3d/environments/historic/modular-medieval-lanterns-85527
<br>https://assetstore.unity.com/packages/3d/props/lowpoly-fantasy-bags-156997
<br>https://assetstore.unity.com/packages/3d/props/props-3d-221035
<br>https://assetstore.unity.com/packages/3d/environments/fantasy/translucent-crystals-106274
<br>https://assetstore.unity.com/packages/3d/vegetation/mini-nature-pack-54072
<br>https://assetstore.unity.com/packages/3d/vegetation/trees/mobile-tree-package-18866
<br>https://assetstore.unity.com/packages/3d/props/floatingplantpots-141013
<br>https://assetstore.unity.com/packages/3d/characters/humanoids/humans/hunter-159973
<br>https://assetstore.unity.com/packages/3d/props/exterior/modular-wooden-bridge-tiles-29501
<br>https://assetstore.unity.com/packages/2d/textures-materials/stylized-lava-materials-180943
<br>https://assetstore.unity.com/packages/3d/props/exterior/rock-package-118182
<br>https://assetstore.unity.com/packages/3d/environments/fantasy/altar-ruins-free-109065
<br>https://assetstore.unity.com/packages/3d/props/low-poly-trim-sheet-asset-collection-246335
<br>https://assetstore.unity.com/packages/3d/props/interior/animated-pbr-chest-demo-194755
<br>https://assetstore.unity.com/packages/3d/characters/low-poly-skull-111786
<br>https://assetstore.unity.com/packages/3d/environments/landscapes/p-w-temple-edition-33637

Animations:
<br>https://www.mixamo.com/

## Team Organization

### Known problems
1. Controller controls [SOLVED]
2. Camera settings (possible switch between first and third person?) [SOLVED]
3. Movement animations [SOLVED]
4. First layer too dispersive [SOLVED]
5. Checkpoint doesn't go back in time [SOLVED]
6. Players don't understand the rules of the game [SOLVED]
7. UI difficult to see [SOLVED]

### Tasks & schedules
1. Level design (Hanya & Osimo) [COMPLETED]
2. Inventory + storing chests items + UI (Davide) --> drop down menu to visualize all your stored items [COMPLETED]
3. Items [functionality] (Riise & Zanna) [COMPLETED]
4. Assets and animations (Hanya) [COMPLETED]
5. Sounds and music management (Zanna) [COMPLETED]
6. Settings menu [add controls view] (Riise) [COMPLETED]
7. Platforms [spawn and movements] (Osimo) [COMPLETED]
8. Rendering distance, chunk concept (Zanna) [COMPLETED]
9. Implement 3 items: checkpoint and potions (Riise) [COMPLETED]
10. First layer of the map (Hanya) [COMPLETED]
11. Second layer of the map (Osimo and Zanna) [COMPLETED]
12. Third layer of the map (Riise and Davide) [COMPLETED]
13. Moving and timing platforms (Davide) [COMPLETED]
14. UI design (Hanya) [COMPLETED]
15. Game Story (Zanna) [COMPLETED]
16. Fill GDD with more info (ALL) [COMPLETED]
17. Create Endless mode [ABORTED]
18. Create tutorial level [ABORTED]
19. Create different difficulties [COMPLETED]
20. Improve chests (overlay meassages) (Riise) [COMPLETED]
21. Add proper musics and sounds (Osimo) [COMPLETED]
22. Create an image to show a basic tutorial (Hanya) [COMPLETED]
23. Adjust third persona camera (Osimo) [COMPLETED]
24. Create loading bar (Riise) [COMPLETED]
25. Debuff potions (Riise) [COMPLETED]
26. Endgame (Osimo) [COMPLETED]
27. Fix known problems (Zanna) [COMPLETED]
28. Notes UI (Davide) [COMPLETED]
29. Cutscenes (Hanya) [COMPLETED]


### Deadlines
Tuesday, 7th november
* To complete:
  * 2, 5, 6, 8
* As much as possible (aiming to 80%):
  * 1, 3, 7
* On occurence:
  * 4
 
Tuesday 14th november
* To complete:
  * 6, 9, 13
* As much as possible (aiming to 80%):
  * 3, 10, 11, 12
* On occurence:
  * 4, 16

Tuesday 28th november
* To complete:
  * 3, 10, 11, 12
* As much as possible (aiming to 80%):
  * 14, 15
* On occurence:
  * 4, 16

Tuesday 5th december
* To complete:
  * 9, 15, 20, 21, 22, 23, 24
* As much as possible (aiming to 80%):
  * ...
* On occurence:
  * 4, 16
 
After prototype submission (deadline TBD)
17, 18, 19

Saturday 30th december
* To complete:
  * 15, 25, 26, 27, 28, 29

Future deadlines will be defined based on what we have achieved!
