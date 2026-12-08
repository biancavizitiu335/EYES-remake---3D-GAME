# EYES-remake---3D-GAME
<img width="1152" height="605" alt="Screenshot 2026-12-07 at 13 41 21" src="https://github.com/user-attachments/assets/cff7e1fd-98c1-4263-88d4-a667ceeddbf1" />


# Overview of the Game

The idea of the project is a short horror game inspired by EYES - the mobile horror game. The player spawns in a scary hospital, where they can walk around and collect keys, while being able to rotate the camera around by moving the mouse, to see their surroundings.
The goal of the game is to gather all 7 keys hidden across the map, while escaping from a monster patrolling the hallways at random, and chasing the player when found. Genre of the game is a horror game.

# The main parts of the game

* Player – First person player, moved with the keyboard WASD keys. Input key E is used for interaction.
* Camera – A first-person camera that follows the player's movement. Looking around with the mouse.
* Keys - Collectable keys around the map, by pressing E when facing a key. The player visibly holds the keys up, after picking them up.
* Enemies – Monster/scary girl. She is spawned in a corner of the map, at the edge of the play field. The enemy patrols random points across the map, by using NavMesh pathfinding to navigate the environment. When the enemy finds the player, it will follow the player into a "chase".
* Environment – A 3D scary hospital level created using unity cubes as walls, and imported assets from SketchFab. 

# Game features

* First-person player movement and camera controls.
* Interactive sounds when interacting with keys and doors.
* Immersive environment created by background music and aftereffects.
* Custom level design by using pre-made assets, and custom lighting throughout the level, by using different light sources.
* AI-controlled enemy using NavMesh pathfinding.
* Patrol path for the enemy is randomised each time, helping with replayability.
* Navigation around obstacles and walls.

# Running It

1. Download Unity 6000.3.6f1
2. Clone or Download the project
3. The game requires a computer with a mouse and keyboard

# Scripts

* EasyDoor - An easy script used for opening doors, closing them and playing the right sound.
* OutlineEnable - Outline settings. This has been used for the doors and keys.
* EnemyAIPatrol - Controls enemy movement and navigation using NavMesh Agent and NavMesh Surface.
* PlayerCasting - Documents if the player has hit something and how close the player is to different objects by using Raycast.
* KeyPickUp - Controls the key-pick up action and text. Handles the transformation of keys standing on objects, to keys in-hand.
* UIController - Controls the UI for the key-pick up and cursor. 

# Time table
I know the time table seems like a lot of time spent on the game, but I am not yet experienced in using unity and programming, so many simple things took a long time, and many problems and bugs occurred along the way. Therefore, I have spent a lot of time coding and fixing stuff, and even though they may seem simple, it was time-consuming. I also enjoy level development, so the majority of my time has been spent on that, and it has made time go by really fast.

| Task | Time it Took (in hours) |
|---|---:|
| Setting up Unity project and initial project configuration | 0.5 |
| Trying to make a level in blender, without making it work in the end | 2 |
| Installing and implementing player movement and camera controls | 0.5 |
| Searching for 3D models | 2 |
| Creating the floorplan, walls, ground & box colliders | 3 |
| Creating the environment with pre-made assets | 10.5 |
| Creating the door interaction | 3 |
| Creating the key interaction and key-held transformation | 3 |
| Implementing lighting, sounds and camera effects | 3 |
| Setting up NavMesh Surface and baking the navigation mesh | 0.5 |
| Implementing enemy AI using NavMesh Agent | 1.5 |
| Building enemy randomised pathing and chase | 1 |
| Collisions and bugfixing errors with colliders | 4 |
| Making UI elements and TextMesh Pro | 2 |
| Playtesting, debugging and fixing implementation errors | 3 |
| Making GitHub repository work | 3 |
| Creating README & poster | 1.5 |
| **All** | **44** |

# Future work
These are things I would have implemented if I had more time to do so:
* An actual working chase where the enemy runs after the player & sound effect for it
* Enemy losing interest after player has gotten out of chase/range
* Flickering lights set on a timer so it activates randomly
* Flickering lights when monster nearby
* More scary sound effects, especially when monster is nearby
* More UI leading the player through the game, like arrows towards the first key or a light preface over intractable things showcasing that it can be used
* Implement random jumpscares
* Implement ending screen with "you died" when chased and caught by the enemy
* Implement story introduction cutscene in the start
* Make another level on top and stairs so the enemy has a bigger patrol area
* Make an "exit" door for when all the keys are found, and replace sudden end screen with having to go to the door and open it to win
* The "eyes" mechanic from the original game, where you can actively see through the monsters eyes for a limited time
