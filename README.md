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

# Models & Prefabs COPIED!! not yet changed

| Task | Time it Took (in hours) |
|---|---:|
| Setting up Unity project and initial project configuration | 0.5 |
| Installing and creating the 3D level using ProBuilder | 1 |
| Implementing player movement and camera controls | 1 |
| Creating weapon system and bullet shooting mechanics | 3 |
| Implementing bullet physics using Rigidbody and collisions | 0.5 |
| Creating bullet impact particle effects | 0.5 |
| Implementing bullet holes on walls and targets | 0.5 |
| Creating enemy target and health/damage system | 1 |
| Implementing wall lighting using Spot Lights | 0.5 |
| Setting up NavMesh Surface and baking the navigation mesh | 1 |
| Collisions and bugfixing errors with multiple collisions at once | 0.5 |
| Implementing enemy AI using NavMesh Agent and BotAI | 1.5 |
| Playtesting, debugging and fixing implementation errors | 1 |
| Code documentation | 0.5 |
| Creating README | 1 |
| **All** | **14** |
