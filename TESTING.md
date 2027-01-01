# Testing

What was tested, how, and what was not. Last updated 2026-12-31, 0.1.0-beta.1.

**Nothing here was tested on a real Xbox yet.**

The game code is the same as in the PS4 project. Its tests, with random input, memory-error checking and all the game modes, are in [that project's record](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4/blob/main/TESTING.md). This page covers only what is different on the Xbox.

## The cores, on a PC

The finished Xbox core files are Windows libraries, so they were run on a Linux computer with Wine, by a small program without a screen.

| Check | Result |
|---|---|
| Stable core, 6,000 frames with random input | same pictures as the normal Linux build at every point compared (4 of 4) |
| Online core, the same | same pictures (4 of 4) |
| Online, two players, 6,000 frames: Linux core as host, Xbox core as friend | no checksum differed |
| Earlier build of the same code: Main Event Heroes, 7,000 frames, Linux host and Xbox friend | no checksum differed, same final picture |
| Earlier build of the same code: Tag Match, 5,000 frames with delay, Xbox core as host | no checksum differed, same final picture |
| Save file with everything unlocked | loaded, and unchanged afterwards |
| Windows functions the cores use | only groups that Xbox apps may use |

The public services for online play were replaced by small stand-ins. Wine is not an Xbox, so this says nothing about speed or limits on the console.

## The app file

| Check | Result |
|---|---|
| Every file against the package's own list of checksums ([`scripts/check_package.py`](scripts/check_package.py)) | all match |
| Signature | valid, and matches the publisher name |
| Changes to RetroArch | each text replaced was found exactly as often as expected; the build stops otherwise |

## Not tested

- Installing and starting the app on an Xbox
- Speed, sound, controllers, USB drives, save states and saved unlocks on an Xbox
- Online play between real consoles, through the real public services and real routers
