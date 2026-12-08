# Boom Room

VR bomb defusal game for CIS 442. You're in a nightclub and you have to defuse the bomb on the table before the timer runs out.

Made by Jacob Bianco, Adam Walid and Larenz Quashie.

## How to open it

- Unity 6000.5.10f1
- You need Git LFS for the sound files (run `git lfs pull` after cloning)
- Open Assets/BoomRoom/Scenes/BoomRoom.unity and press Play

## Controls

Quest:
- Left stick - walk
- Right stick - turn
- Trigger - use whatever you're pointing at (only the cutters in your right hand can cut wires)
- Grip - pick up the manual, or turn the dial
- X - flashlight
- A - start
- B - restart

Mouse and keyboard (for testing without the headset):
- Left click - use
- Hold right click - look around
- Scroll - turn the dial
- Hold E - hold the manual
- F - flashlight
- Enter - start
- R - restart

## How to play

Read the manual on the table. There are 3 puzzles:
- Wires: shine the flashlight on the serial plate to see the serial number, then use the manual to pick the wire
- Buttons: press them in the order shown above them
- Dial: set it to the last digit of the serial + 3, then press it to check

You have 5 minutes and 3 strikes. Every strike makes the timer go faster.

Answers if you just want to test it: cut the blue wire, press B D A C, set the dial to 5.

## Scripts

- GameManager - timer, strikes, puzzles, winning and losing
- BombPart - goes on the wires, buttons and dial so they tell the GameManager when they get used
- FlashlightClue - shows the serial number when the flashlight hits it
- GrabObject - picking up the manual
- VRPlayer - sets up the OVRCameraRig and moving around
- VRHand - controller buttons and the laser pointer
- DesktopControls - mouse and keyboard controls

## Building to the Quest

File > Build Profiles > Android, plug in the Quest (it has to be in developer mode), then Build And Run.
