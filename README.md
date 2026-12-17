## Tippy Maze
 
**Tilt the world. Roll the ball. Don't fall in.**
 
A 3D tilt-maze game made in Unity

Gameplay video: https://drive.google.com/file/d/1dnD5C7ygoRz9lP3k5tCH75tEUCiJsUox/view?usp=sharing

## Team Members

- **Wannida Polchan** (wannidapolchan)
- **Rachel Rogers** (rachelrgs)
- **Christian Manalo** (covexts)
- **Marie-Jhayne Jacobo** (mayroso4517)

## Roles

**Wannida Polchan: Core Gameplay** 

Built the board tilting, ball physics, jumping and respawning, plus the goal cup and win camera sequence. Made the core prefabs and game events the rest of the team built on.

**Rachel Rogers: Level Design** 

Built the MazeBuilder tool and designed the three levels, including the moving sweepers and pistons. Tuned the difficulty and put everyone's work into the levels.

**Christian Manalo: Art, Lighting and Animation** 

Created the wood theme, materials, lighting and post-processing. Added the spinning animations and particle effects for jumping, falling and winning.

**Marie-Jhayne Jacobo: Camera, UI and Sound** 

Made the camera sweep and follow camera, the main menu, HUD, and pause and win screens. Added all sound effects.
  
## About the Game
 
Tippy Maze is a 3D tilt-maze game. The player never controls the ball directly. Instead, they tilt the whole board with the joystick or keyboard, and the ball rolls using gravity and physics.
 
The goal is to guide the ball through each maze to the exit without falling into holes or touching moving obstacles. The player can jump to hop over holes and obstacles, but the walls are too tall to jump over.

## Controls

- Tilt the board: W A S D or arrow keys (gamepad: left stick)
- Jump: Space (gamepad: A / South button)
- Pause: Esc (gamepad: Start)
- Skip the opening camera sweep: any key (gamepad: A)

The walls are too tall to jump over, but you can jump over holes. Try to get some speed before you jump.

## How to Play

1. Start from the Main Menu and press Play (or read How to Play first).
2. Tilt the board to roll the ball from the start to the glowing goal cup.
3. Falling into a hole, rolling off the board, or touching an obstacle sends you back to the start and adds to your Falls count.
4. Reach the goal to finish the level. The camera circles the goal, then the win screen shows your time and falls.
5. Clear all three levels to win.

## Levels

- **Level 1 (easy):** 11 x 10 maze, 3 holes, 1 slow sweeper. Wide paths, and every hole can be avoided.
- **Level 2 (medium):** 13 x 11 maze, 5 holes, 1 sweeper and 1 piston. Narrow paths and one jump you can't avoid.
- **Level 3 (hard):** 15 x 13 maze, 8 holes, 3 fast pistons. Holes near corners and two required jumps.

Obstacles: sweepers slide back and forth across open areas. Pistons rise and fall in narrow corridors, so roll under them while they're up.

## Features

- Physics-based board tilting with keyboard or gamepad
- Jump with a forward boost, plus a short grace period after rolling off an edge
- Holes, moving sweepers and pistons
- Mazes built from text layouts with a custom MazeBuilder tool
- Camera sweep at the start of each level, a smooth follow camera, and a win camera that orbits the goal
- HUD with level, timer and fall counter; pause menu; win screen
- Wood theme with textures, soft shadows, bloom, a glowing goal with its own light, and particle effects for jumping, falling and winning
- Sound effects for jumping, falling, reaching the goal and button clicks

## Rubric

- **Lighting (at least two types):** directional light with soft shadows (LightingSetup) and a point light in the goal cup, plus post-processing (bloom, tonemapping).
- **Camera movement:** opening sweep, follow camera (CameraFollow) and the win orbit (WinSequence).
- **Animation:** kinematic animation of the board tilt, spinning obstacles and goal (Spinner), and patrolling and piston obstacles (ObstaclePatrol).
- **Enemies or moving obstacles:** sweepers and pistons in every level (ObstaclePatrol).
- **Menus:** main menu with How to Play, pause menu, and win screen with Next Level, Restart and Main Menu.

## Opening the Project

1. Install Unity 6000.6.2f1 (Unity 6) with Unity Hub. The project uses the Universal Render Pipeline (URP).
2. Clone this repository.
3. In Unity Hub, click Add > Add project from disk and select the tippy-maze folder.
4. Open Assets/Scenes/MainMenu and press Play.

Scene order (File > Build Profiles): MainMenu, Level1, Level2, Level3.

## Credits

All third-party assets are free to use.

Textures:
- Wood013 and Wood084B wood textures from ambientCG, https://ambientcg.com (CC0).

Sounds:
- click_005 from Kenney's Interface Sounds pack, https://kenney.nl (CC0).
- phaseJump3, powerUp1 and threeTone1 from Kenney's Digital Audio pack, https://kenney.nl (CC0).

Font:
- Liberation Sans (included with TextMesh Pro), SIL Open Font License.

Engine and packages:
- Unity 6, Universal Render Pipeline, Input System and TextMesh Pro.

AI disclosure:
- Claude was used to assist with code development, debugging, and planning. All team members reviewed the code and ensured they understood its functionality.
