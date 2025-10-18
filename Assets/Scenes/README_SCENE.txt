PLACEHOLDER: Scene file not included (Unity .unity scenes are binary).
Below are step-by-step instructions to recreate the scene quickly in Unity 2020/2021/2022:

1) Create a new 2D Unity Project.
2) In Project window, create folders: Assets/Scenes, Assets/Sprites, Assets/Scripts, Assets/Prefabs, Assets/Animations.
3) Drag the provided PNGs from Assets/Sprites into the Unity project.
4) Create a new Scene (File -> New Scene). Save it to Assets/Scenes/Main.unity.
5) Create a GameObject -> 2D Object -> Sprite. Name it 'Background' and assign bg.png. Scale as desired.
6) Create a new empty GameObject, name it 'Player'. Add components:
   - SpriteRenderer (assign player_idle.png)
   - Rigidbody2D (set Gravity Scale = 1 for normal, or 0 if you want no gravity)
   - BoxCollider2D (adjust size)
   - Animator
   - PlayerController (assign values: moveSpeed=5, bulletPrefab will be assigned later)
7) Create an empty child under Player named 'FirePoint'. Position at the muzzle location (right side).
8) Create Bullet prefab:
   - Create 2D Sprite (assign bullet.png).
   - Add Rigidbody2D (set Gravity Scale as desired for arc).
   - Add CircleCollider2D.
   - Add Bullet.cs script component (configure lifeTime, gravityScale).
   - Drag into Prefabs folder to create a prefab called 'Bullet'.
9) Assign PlayerController.bulletPrefab to the Bullet prefab and firePoint to the FirePoint transform.
10) Animator setup (create Animator Controller 'PlayerController' in Assets/Animations):
    - Parameters:
        * float Speed
        * trigger Shoot
    - States:
        * Idle (Motion -> player_idle sprite)
        * Run (Motion -> animation clip with player_run_1 and player_run_2 sprites)
        * Shoot (a short shoot animation or an animation that triggers while shooting)
    - Transitions:
        Idle <-> Run based on Speed > 0.1
        AnyState -> Shoot when Shoot trigger fired
    - Ensure Animator is assigned to Player's Animator component.
11) Configure Input: Horizontal axis (default Unity), Fire1 (default left Ctrl / mouse button).
12) Press Play and test:
    - Move left/right with A/D or Left/Right arrows.
    - Fire with left mouse button (Fire1) — bullets spawn and follow initial velocity; set bullet Rigidbody2D gravityScale for arc.

This package contains scripts and placeholder sprites so you can reconstruct scene fast.
