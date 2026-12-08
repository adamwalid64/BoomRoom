# Boom Room

A small VR class project: defuse a bomb on a table in a nightclub before the timer runs out.

## Run it

Install Git LFS before cloning. If you already cloned the repository, run `git lfs install` and `git lfs pull` to download the sound clips.

1. Open the `BoomRoom` folder in Unity Hub. The project uses Unity **6000.5.10f1**.
2. Open `Assets/BoomRoom/Scenes/BoomRoom.unity`.
3. Press **Play**, then press **Enter** or use the Start button.

The room and bomb are ordinary scene objects. You can move them in the Scene view and change their settings in the Inspector before pressing Play.

The project includes simple generated sound clips for the music, timer, and puzzle feedback.

## Controls

| Action | Quest | Mouse and keyboard |
| --- | --- | --- |
| Use a control | Aim and press trigger | Left-click |
| Cut a wire | Right-hand cutters + trigger | Left-click the wire |
| Press a puzzle button | Touch it or use the trigger | Left-click |
| Pick up the manual | Hold grip | Point at it and hold E |
| Turn the dial | Hold grip on it and twist | Point at it and scroll |
| Check the dial answer | Aim at the dial and press trigger | Left-click the dial |
| Flashlight | X | F |
| Start | A or Start button | Enter or Start button |
| Restart after a round | B or Restart button | R or Restart button |
| Look around | Move your head | Hold right mouse and move the mouse |

Release grip or E to return the manual to the table. The desktop camera stays in one place.

On Quest, use the controllers: the left tool is a flashlight and the right tool is a pair of cutters. Oculus Touch, Quest Touch Plus, and Quest Touch Pro controllers are supported. Bare-hand tracking is not implemented.

## Puzzles

This version uses the same answers each round so it is easy to test and explain:

- **Wires:** shine the flashlight on the serial plate. The serial is `BR-42`. Its last digit is even, so cut the blue wire.
- **Buttons:** press **B, D, A, C**, following the clue above the buttons. A wrong press resets the sequence.
- **Dial:** add 3 to the serial's last digit. Set the dial to **5**, then check it.

The timer starts at five minutes. A mistake adds a strike. One strike makes the timer run at 1.25x speed; two make it run at 1.5x. Three strikes or no time left loses the round. Solving all three puzzles wins. Restart reloads the scene.

## Scripts

All game scripts are in `Assets/BoomRoom/Scripts`.

- `GameManager`: timer, puzzle answers, strikes, messages, sounds, and win/lose checks.
- `BombPart`: tells the game manager which wire, button, or dial was used.
- `FlashlightClue`: shows the serial when the flashlight reaches it.
- `GrabObject`: attaches the manual to a hand and puts it back when released.
- `VRPlayer`: follows the headset and switches between VR and desktop controls.
- `VRHand`: follows a controller and handles trigger, grip, poking, and dial turning.
- `DesktopControls`: lets you try the same game without a headset.

The scripts use direct references set in the Inspector. To change the round length or puzzle answers, select the GameManager object. If you change the serial, update the wire and dial answers to match the manual's rules.

## Build for Quest

1. Install Android Build Support, SDK/NDK, and OpenJDK for your Unity version through Unity Hub.
2. Open **File > Build Profiles** and select Android.
3. Check that `BoomRoom.unity` is in the scene list.
4. In **Project Settings > XR Plug-in Management**, check the Android OpenXR settings and run Project Validation.
5. Build an APK, or use **Build and Run** with a developer-mode Quest connected.

OpenXR, the Quest controller profiles, ARM64, and IL2CPP settings are already saved in the project. The input actions are in `Assets/BoomRoom/Resources/BoomRoomControls.inputactions`. Head and controller poses use the Input System's position, rotation, and tracking-state actions, following [Unity's OpenXR input setup](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.17/manual/input.html). Each tool uses its own tracking state, and valid head rotation keeps updating if positional tracking is lost. Rebuild and install the APK after changing these scripts or bindings; an already-installed APK will still contain the old code.

Generated APKs are kept locally in `Builds/Quest/` and are not committed. Use the steps above to build your own copy. The scene and gameplay checks passed using the installed Unity 6000.6 editor in a separate copy; the project's saved version is unchanged.

Before presenting, try a win, a three-strike loss, a timeout, and a restart. On the Quest, also check that text is readable, both tools track correctly, the manual can be grabbed, and the dial turns as expected. Physical headset testing is still needed.
