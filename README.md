# The Misadventures of Timmy Turnip

A 2D platformer developed in **Unity and C#** as a collaborative final project for Game Design Fundamentals at Clark University in Fall 2025.

The game follows Timmy Turnip, a living vegetable attempting to escape a pursuing farmer and navigate increasingly dangerous environments. It features two levels with different gameplay styles, combining an endless runner with a traditional platformer.

I served as the primary programmer, implementing and adapting gameplay systems while collaborating with teammates responsible for artwork, level design, and other aspects of development.

## Gameplay Demonstration

### Screenshots

![Level 1: Endless Runner](Screenshots/level1.png)

![Level 2: Platformer](Screenshots/level2.png)

### Playable Windows Build

[Download the Latest Release](https://github.com/westwardo5/Misadventures-of-Timmy-Turnip/releases/tag/v1.0)

Download and extract the ZIP file, then launch the executable.

### Gameplay Video

[Watch Gameplay Demonstration](https://youtu.be/hwIQQO9gDX4)

## Gameplay Features

### Level 1: Endless Runner

The first level follows Timmy as he attempts to escape a pursuing farmer.

Features include:

- Automatic forward movement and double jumping.
- A pursuing farmer that threatens the player.
- Destructible terrain removed as the farmer advances.
- Obstacles and platforming challenges requiring precise timing.

### Level 2: Platformer

The second level introduces more traditional platforming gameplay, allowing players to explore different routes.

Features include:

- Player-controlled movement and double jumping.
- Moving and falling platforms.
- Wolf enemies and environmental hazards.
- Collectible seeds.
- Platforming challenges requiring careful timing and navigation.

### Additional Systems

The game also includes:

- Main menu and pause menu.
- Health and damage mechanics.
- Level progression.
- Gameplay interface elements.

## Technical Implementation

The game combines custom C# scripts with Unity's built-in physics, animation, and Tilemap systems.

### Player Movement

The player controller manages movement and jumping across both levels.

For the endless runner, existing movement systems were adapted to support automatic forward movement, creating a different gameplay experience from the second level.

**Relevant script:** `PlayerController.cs`

### Enemy Behavior and Terrain Destruction

The endless runner features a farmer that pursues the player while destroying terrain.

The farmer's movement is controlled through C# scripting, while a separate hitbox interacts with Unity's Tilemap system to remove tiles as the enemy advances.

**Relevant scripts:**
- `FarmerController.cs`
- `TileDestroyer.cs`

### Platforming Mechanics

The second level includes moving and falling platforms that introduce additional traversal challenges.

These mechanics use Unity components and C# scripts to control platform behavior and interactions.

**Relevant scripts:**
- `MovingPlatform.cs`
- `FalllingPlatform.cs`

### Gameplay Management and Interface

Additional scripts support level progression, gameplay interactions, menus, and interface elements.

**Relevant scripts:**
- `LevelManager.cs`
- `HUD.cs`
- `MainMenu.cs`
- `PauseMenu (4) (2).cs`
- `Damage.cs`
- `Target.cs`

## Technologies Used

- **Unity:** Game development, scenes, physics, animation, and Tilemaps.
- **C#:** Gameplay programming, enemy behavior, and interactive systems.
- **Unity Physics:** Player movement and collision interactions.
- **Unity Tilemaps:** Level construction and terrain destruction.
- **Git and GitHub:** Version control and project management.

## Running the Project

### Playable Build

1. Download the Windows build from the [Releases](INSERT_RELEASE_URL) page.
2. Extract the ZIP file.
3. Open the extracted folder.
4. Launch the game's executable.

### Unity Source Project

To open the project in Unity:

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
5. Open the project using the Unity Editor version specified in `ProjectSettings/ProjectVersion.txt`.
6. Open the main menu scene or one of the gameplay scenes.
7. Press Play to test the game.

The project includes the following build scenes:

- `main menu`
- `Copy of Prototype FInal Game Design Project`
- `MTT Level 2`
- `MTT End Screne`

The scene names have been preserved from the original project.

## Development and Contributions

The project began with a Unity platformer developed through Game Design Fundamentals coursework, using programming concepts and gameplay systems introduced during class.

For the final group project, the team expanded the original game with two additional levels and new gameplay mechanics.

As the primary programmer, I was responsible for the project's coding, including adapting existing systems for the endless runner and implementing gameplay functionality for the final project.

I also contributed to Level 1 design, menus, and debugging.

## Credits and Acknowledgments

**Course:** Game Design Fundamentals  
**Institution:** Clark University  
**Project Type:** Final Group Project  
**Date:** Fall 2025

### Development Team

- **Adam Smulovics:** Programming, partial Level 1 design, menus, and bug fixing.
- **Jasper F:** Backgrounds and graphical assets.
- **Maxwell B:** Level 1 layout and partial design, Level 2 layout and design, menus, bug fixing, and game design documentation.
- **Riley C:** Sprites and sounds.

All team members contributed to general debugging.

### Coursework and Third-Party Assets

The project builds upon programming concepts and gameplay systems introduced during Game Design Fundamentals coursework at Clark University.

Some third-party graphical assets were also used, including `TX Tileset Ground.png`. These assets were not created by the development team.

The original artwork, sprites, sounds, and other creative contributions belong to their respective creators.

## Project Scope

This project was developed as an academic game rather than a commercial release.

The repository contains the completed Unity project, including its gameplay scenes, C# scripts, and supporting assets.

## Author

Adam Smulovics  
Clark University