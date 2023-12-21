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
* PC - Windows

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

### Game Modes
There are two main game modes:
* Levels: in this game mode the maps are "fixed" and they remain the same at each new game. There are two levels: a smaller one which is a tutorial for the player and a huge one which is the main level.
The goal of this mode is reaching the end of the map without dying, note that there are multiple ways to reach the bottom depending on the choices player takes in the game.
In this game mode there's also a timer, so player needs to complete the level within a certain amount of time.
* Endless: in this game mode the map has no end and it changes at each new game, so the platforms and the items in the map spawns randomly (within certain probabilities). The goal of this mode is
going as deep as you can and beating every record, to do this you need to find specific necessary items like objects to heal your life. 
In this game mode there isn't any time bound, so you can take as time as you want.

For the main map of the first game mode there are 3 types of difficulty:
* Easy: at the starting platform you will find a random object + in the map there are some checkpoints where you can re-spawn when you die
* Normal: at the starting platform you will find a random object + no checkpoints in the map
* Hard: no starting help + no checkpoints in the map + the map has to be completed within a certain amount of time

### Items
On some platforms you can find chests with a random item inside that can be very useful in the game. Inside a chest you can find these types of items:
* Bandages: heal a quarter of life (common)
* Medikit: heal half of life (uncommon)
* Gravity Potion: for a limited amount of time gravity scale is decreased (rare)
* Fall Potion: you can prevent falling damage for a limited amount of time (rare)
* Checkpoint: you can set a checkpoint for only one death (super rare)

### Levels
[TODO]
[DESIGN OF LEVELS]

### Flowchart
[TODO]
[FLOWCHART SHOWING ALL THE AREAS AND SCREENS NEEDED]

### Controls
Actions | Primary key | Secondary key | <ins>Controller<ins>
:-: | :-: | :-: | :-:
Move Up | W | &#8593; | Left Joystick (Axis Y) 
Move Down | S | &#8595; | Left Joystick (Axis Y)
Move Right | D | &#8594; | Left Joystick (Axis X)
Move Left | A | &#8592; | Left Joystick (Axis X)
Look | Mouse | | Right Joystick
Jump | Space | | Joystick button 1 
Sprint | Left Shift | | Joystick button 7
Interact | E | | Joystick button 0
Inventory | I | | Joystick button 3
Use Item | Left Mouse Button | | <ins>...<ins>

## Story

### Synopsis
CJ is an ordinary suburban guy hungry for adventure and riches. One day he learns of the existence in the world of
a huge hole in the ground of unknown depth. Legends say that at the bottom of this abyss there is the greatest treasure that man could want, however no explorer has ever returned to the surface and for this reason it is said that the abyss is a magical and dangerous place from which to stay far.
CJ doesn't believe in these stories and is convinced that the explorers never returned home because what they found at the bottom was so priceless that they never wanted to return home. So the guy decides to venture into the abyss but what awaits him is very different from what he imagined. 

### Backstory
[TODO]

### Narrative devices
Several backpacks and diaries written by other explorers can be found in different points of the map and tell different stories that describe the truth of the abyss.

### Subplots
[TODO]

## Game Characters

### Character design
[IMAGE]

CJ: The Protagonist of this game who is a brave street boy that has decided to face the abyss and go deeper and deeper.

### NPCs
[TODO]

## World
We consider only the world of the main level because the map of the <ins>tutorial level is a simple temple and the map of the endless mode is set in the space<ins>.

### Overview
The world of the main level is composed by a huge abyss that starts with a realistic scenario and becomes more fantasy as you go deeper. In particular the abyss is divided in 4 layers which represent also different levels of difficulty: the first layer is at the start of the map, on the surface, and has the most realistic part of the map. The second layer starts adding fantasy features such as floating platforms, while the others below add different behaviours to the platform (for example they can move). The map presents different path that can be crossed and different unique locations that can be reached.

### Main Features
[TODO]

* Key locations
* Travel
* Mapping
* Scale
* Physical objects
* Weather conditions
* Day and night
* Time
* Physics
* Society/culture

## Media List
[LIST ALL THE MEDIA REQUIRED: interfaces, environment, characters, animations, music and sound effects]

### Known problems
1. Controller controls
2. Camera settings (possible switch between first and third person?) [SOLVED]
3. Movement animations
4. First layer too dispersive 
5. Checkpoint doesn't go back in time [SOLVED]
6. Players don't understand the rules of the game
7. UI difficult to see [SOLVED]

### Tasks & schedules
1. Level design (Hanya & Smus) [COMPLETED]
2. Inventory + storing chests items + UI (Davide) --> drop down menu to visualize all your stored items [COMPLETED]
3. Items [functionality] (Riise & Zanna) [COMPLETED]
4. Assets and animations (Hanya) [IN PROGRESS]
5. Sounds and music management (Zanna) [COMPLETED]
6. Settings menu [add controls view] (Riise) [COMPLETED]
7. Platforms [spawn and movements] (Smus) [COMPLETED]
8. Rendering distance, chunk concept (Zanna) [COMPLETED]
9. Implement 3 items: checkpoint and potions (Riise) [COMPLETED]
10. First layer of the map (Hanya) [COMPLETED]
11. Second layer of the map (Smus and Zanna) [COMPLETED]
12. Third layer of the map (Riise and Davide) [COMPLETED]
13. Moving and timing platforms (Davide) [COMPLETED]
14. UI design (Hanya) [COMPLETED]
15. Game Story (Zanna) [IN PROGRESS]
16. Fill GDD with more info (ALL) [IN PROGRESS]
17. Create Endless mode [ABORTED]
18. Create tutorial level [ABORTED]
19. Create different difficulties [COMPLETED]
20. Improve chests (overlay meassages) (Riise) [COMPLETED]
21. Add proper musics and sounds (Smus) [COMPLETED]
22. Create an image to show a basic tutorial (Hanya) [COMPLETED]
23. Adjust third persona camera (Smus) [COMPLETED]
24. Create loading bar (Riise) [COMPLETED]
25. Debuff potions (Riise) [IN PROGRESS]
26. Endgame (Smus) [IN PROGRESS]
27. Fix known problems (Zanna) [IN PROGRESS]
28. Notes UI (Davide) [COMPLETED]
29. Cutscenes (Hanya) [IN PROGRESS]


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
