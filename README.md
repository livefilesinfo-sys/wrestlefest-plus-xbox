# WrestleFest Plus for Xbox Series X|S (Developer Mode)

**Version 0.1.0-beta.1**, for WrestleFest Plus v3.1.5 · [Changelog](CHANGELOG.md) · On a PS4? Use the [PS4 version](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4)

WWF WrestleFest Plus v3.1.5, HeyBotcha's fan expansion of the 1991 arcade game, as a ready-made RetroArch app for an Xbox Series X or S in Developer Mode.

> **This is a first beta and has not been run on a real Xbox yet.** The cores were tested on a PC. If you try it, please [say how it went](https://github.com/livefilesinfo-sys/wrestlefest-plus-xbox/issues), even if everything worked.

The app has two cores built in:

| Core | For |
|---|---|
| **WrestleFest Plus (STABLE)** | Normal play, up to 4 players on one Xbox |
| **WrestleFest Plus (ONLINE BETA)** | The same game plus online play with a code, up to 4 players |

## Install guide

> **Note, December 31, 2026: wait before downloading the newest patch.** The author put out newer files this evening (the title screen says 3.1.5B). Windows Security flagged that patch download as a trojan on our PC. This may be a false alarm, but we don't know yet. Until that is cleared up, please don't download it, and don't turn off or override your antivirus to install it. This version was made and tested with the earlier v3.1.5 files, not with 3.1.5B. If you already have a working `wwfwfestp.zip`, keep using it.

No experience needed. Allow about 30 minutes, more if your Xbox isn't in Developer Mode yet. **You don't have to compile anything:** the download has the finished app. Your computer only has to make the game file, and one command does that.

### What you need

- An **Xbox Series X or Series S in Developer Mode**. If yours isn't yet, follow [Microsoft's guide](https://learn.microsoft.com/windows/uwp/xbox-apps/devkit-activation) first. It needs a developer account. Games from the store don't run while the Xbox is in Developer Mode, but you can switch back.
- A Windows, Mac or Linux computer on the same home network as the Xbox
- Your own **`wwfwfest.zip`** (WWF WrestleFest, World version) and the **WrestleFest Plus patch, v3.1.5**, from [the author's page](https://heybotgaming.itch.io/wrestlefest-plus). It was refreshed on December 31, 2026 under the same number, so download it again if yours is older. Take the download called **WrestleFest Plus Patch (MAME build, Windows)**, also on a Mac or Linux. They are not in this repo and can't be provided here.

### On Windows: double-click and done

Nothing to install and nothing to type. Windows 10 or 11.

1. **[Download the Windows builder](https://github.com/livefilesinfo-sys/wrestlefest-plus-xbox/releases/download/v0.1.0-beta.1/WrestleFestPlus-Xbox-Windows-Builder.zip)**. Right-click the zip and choose **Extract All**.
2. Open the new folder and double-click **`BUILD_FOR_XBOX`**. Windows may ask whether you want to run it, because it came from the internet.
3. Choose your `wwfwfest.zip` in the window that opens. Don't unzip it. The builder finds the patch by itself if its zip is in your **Downloads** folder or next to the builder. If not, it asks for it.
4. Wait about a minute. The folder **`READY_FOR_XBOX`** opens, with the two app files, the finished game and **`HOW_TO_INSTALL_ON_XBOX`**.

Then go on with [Step 3](#step-3-connect-to-the-xbox) below. All the files you need are in `READY_FOR_XBOX`.

The builder takes only the v3.1.5 patch from before the evening of December 31, 2026, not 3.1.5B. It downloads nothing and never runs anything from the patch. You can read what it does in [`windows/`](windows).

**On a Mac or Linux,** do all the steps below.

### Step 1. Put everything in one folder

Mac and Linux. On Windows the builder above does Steps 1 and 2.

1. **[Download the Xbox version](https://github.com/livefilesinfo-sys/wrestlefest-plus-xbox/releases/download/v0.1.0-beta.1/WrestleFestPlus-Xbox.zip)** and unzip it.
2. Open the **WrestleFestPlus-Xbox** folder. The right one has a file called `make_rom.py` in it.
3. Copy your `wwfwfest.zip` into it. **Don't unzip this one.**
4. **Unzip** the WrestleFest Plus patch and copy its whole folder in too.

It should look like this:

```
WrestleFestPlus-Xbox
├── make_rom.py
├── 1_RetroArch_WrestleFestPlus_Xbox.appx
├── 2_Microsoft.VCLibs.x64.14.00.appx
├── wwfwfest.zip                      <- yours, still zipped
└── WrestleFest_Plus_Patch_v3.1.5     <- the patch, unzipped
```

### Step 2. Make the game file

**Already have `wwfwfestp.zip` from the PS4 version 0.1.1 or 0.2.0-beta.2?** It is the same file. Use it and go to Step 3.

Click your system:

<details>
<summary><b>Mac</b></summary>

1. Install Python from **[python.org/downloads](https://www.python.org/downloads/)**. Click the big download button, open the file and click through the installer.
2. Open **Terminal**: press **Command + Space**, type `terminal` and press **Return**.
3. Type `cd` and a space, drag the **WrestleFestPlus-Xbox** folder onto the Terminal window, and press **Return**.
4. Copy this line, paste it with **Command + V**, and press **Return**:

```
python3 make_rom.py wwfwfest.zip . wwfwfestp.zip
```

If the Mac asks whether Terminal may open files in that folder, click **Allow**.

If your Mac unzipped `wwfwfest.zip` by itself, right-click the `wwfwfest` folder and choose **Compress**. That gives you the zip back.

</details>

<details>
<summary><b>Linux</b></summary>

1. Python is almost always there already. If the command below says it isn't found, on Ubuntu, Mint or Debian run `sudo apt install python3`.
2. Open the **WrestleFestPlus-Xbox** folder, right-click an empty spot and choose **Open in Terminal**.
3. Paste this line with **Ctrl + Shift + V** and press **Enter**:

```
python3 make_rom.py wwfwfest.zip . wwfwfestp.zip
```

</details>

Wait a minute or two. When you see **`done: 40 files`**, a new file called **`wwfwfestp.zip`** is in the folder. That is the finished game. Don't unzip or rename it.

### Step 3. Connect to the Xbox

1. **On the Xbox,** in Developer Mode, **Dev Home** opens by itself. Open **Remote Access Settings** and turn on **Enable Xbox Device Portal**. If you set a user name and password there, write them down.
2. Dev Home now shows an address, for example `https://192.168.1.50:11443`. Write it down.
3. **On the computer,** type that address into a web browser, with the `https://` and the number at the end.
4. The browser warns that the connection isn't private. That's normal, because the page comes from your own Xbox. Choose **Advanced**, then continue.

You now see the **Xbox Device Portal**.

### Step 4. Install the app

1. Under **My games & apps**, click **Add**.
2. Choose **`1_RetroArch_WrestleFestPlus_Xbox.appx`** and click **Next**.
3. When it asks for dependencies, choose **`2_Microsoft.VCLibs.x64.14.00.appx`**.
4. Click **Start** and wait until it says it's done.

It gets its own name, **RetroArch WrestleFest Plus**, and doesn't replace a RetroArch you already have.

### Step 5. Set it to "Game"

Don't skip this. Without it the app gets less memory and can't read USB drives.

1. In Dev Home, highlight **RetroArch WrestleFest Plus**.
2. Press the **View** button (two squares) and choose **View details**.
3. Change **App type** from **App** to **Game**.
4. Go back and choose **Restart console**.

### Step 6. Copy the game

1. Start the app on the Xbox once, then close it. This makes its folders.
2. In the Device Portal on the computer, open **File explorer**.
3. Open **LocalAppData**, then the folder that starts with **`5f0e7c1a-3b64-4d1e-9a57-77e5f3a90315`**, then **LocalState**, then **downloads**. If there is no `downloads` folder, stay in `LocalState`.
4. Upload **`wwfwfestp.zip`**. Don't unzip or rename it.

### Step 7. Play

1. Start **RetroArch WrestleFest Plus**.
2. Choose **Load Core** and pick **WrestleFest Plus (STABLE)** or **WrestleFest Plus (ONLINE BETA)**.
3. Choose **Load Content**, go to the `downloads` folder and pick **`wwfwfestp.zip`**. If it asks, choose **Load Archive** (not Browse Archive).
4. **View** inserts a coin. **Menu** is start. Up to four players can play.

If the menu looks plain and has no icons, open **Main Menu → Online Updater → Update Assets** once. This is optional.

**Updating later**
- **New version here:** install the new app file the same way, over the old one. Don't remove the old app first, because that deletes your unlocks.
- **New WrestleFest Plus patch:** make a new game file with the new patch (Steps 1 and 2, or a new Windows builder), then replace `wwfwfestp.zip` on the Xbox.

### If something goes wrong

| What you see | What to do |
|---|---|
| Windows builder: "another version of the patch" | It works only with the v3.1.5 files from before the evening of December 31, 2026 |
| Windows builder: nothing happens, or "unzip the download first" | Right-click the zip, choose **Extract All**, and start `BUILD_FOR_XBOX` from the new folder |
| `python3` is not found | Install Python (Step 2), then close the window and open it again |
| `can't open file ... make_rom.py` | The window is in the wrong folder. Open it from the folder that has `make_rom.py` in it |
| `wwfwfest.zip not found` | Your ROM isn't in that folder, or has another name |
| `install.ps1 not found` | The patch isn't in the folder, or is still zipped |
| `missing from your ROM (World set needed)` | It's a different version of WrestleFest. You need the World set |
| `damaged patch file` | Get the patch again |
| The browser can't open the Xbox's address | Type it with `https://` and `:11443`. Both devices must be on the same network and the Xbox must be in Developer Mode |
| The app doesn't install | Add the second file as a dependency (Step 4). If it still fails, open an issue with the exact error text |
| The app closes by itself, or the game doesn't load | Check that the app type is **Game** (Step 5) and restart the Xbox |
| "Warnings flagged during ROM loading" | The game file and the core are from different versions. Update both |
| A file on a USB drive isn't found | Use the `downloads` folder from Step 6 |

Still stuck? [Open an issue](https://github.com/livefilesinfo-sys/wrestlefest-plus-xbox/issues) and paste what you see.

<details>
<summary><b>Optional: compile the app yourself</b> (most people can skip this)</summary>

You only need this if you want to change the code.

**Linux** (Ubuntu 24.04, 64-bit). About 15 to 20 minutes. Open a terminal and run:

```
sudo apt update
sudo apt install -y git curl make cmake gcc g++ python3 python3-pip openssl osslsigncode
pip3 install --break-system-packages py7zr
git clone https://github.com/livefilesinfo-sys/wrestlefest-plus-xbox
cd wrestlefest-plus-xbox
bash scripts/build_xbox.sh
```

The finished files are in the `out` folder. If it stops with "This is a different RetroArch than the tested one", RetroArch has been updated since. Run `RA_ANY=1 bash scripts/build_xbox.sh` to use the new one.

**Windows.** Right-click **Start**, open **PowerShell (Admin)** or **Terminal (Admin)**, run `wsl --install -d Ubuntu-24.04`, and restart if it asks. Open **Ubuntu 24.04** from the Start menu and run the Linux commands above. `explorer.exe out` opens the folder with the finished files.

**Mac, or any computer: let GitHub do it.** Click **Fork** at the top of this page. In your copy, open **Actions**, enable workflows, and choose **Publish a version → Run workflow** with the version from the top of [CHANGELOG.md](CHANGELOG.md).

</details>

## Play online

Two to four players, in **Tag Match** and **Main Event Heroes** (the two modes the game offers it in). Use the **ONLINE BETA** core.

1. **Host:** insert a coin, press start, pick the mode, then **HOST A GAME**. An 8-character code appears. Send it to your friends any way you like.
2. **Friends:** same menu, **JOIN A FRIEND**. Up and down pick a letter, left and right move, button 1 connects.
3. When everybody shows as HERE, the host picks **START THE GAME**. Everyone uses their own first controller.

**Xbox and PS4 together.** Both use the same online code, and test copies on a PC stayed identical for whole matches. It hasn't been tried between real consoles. PS4 players need [0.2.0-beta.2](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4/releases/tag/v0.2.0-beta.2), and everybody needs a game file made from the same patch.

**How it works.** There is no game server. The consoles use free public services for a few seconds to swap encrypted addresses under the code (MQTT brokers from HiveMQ, EMQX and Mosquitto, and address lookup from Google and Cloudflare). After that, button presses go straight from console to console. Players in the same room can see each other's internet address, as in any direct game.

**Limits**
- Some routers and mobile or shared connections block direct links. The game then says it can't get through; try another player as host.
- The farther apart the players are, the longer a button takes to act: about 50 ms at best, up to 250 ms.
- One slow connection slows down everybody. If a player leaves, the others go on. If the host leaves, the game ends.
- Save states and reset are off during an online game.

## Do I lose my unlocks when I update?

**No, as long as you don't remove the app.** Arenas, outfits and other progress are kept in a small file called `wwfwfestp.nv`, in the app's own `LocalState` folder under `saves`. Installing a new version over the old one keeps it. Unlocks are saved a second or two after you win them, and both cores use the same file.

- **Removing the app deletes its folder,** with your unlocks and the game file. Download `wwfwfestp.nv` with the Device Portal's File explorer first.
- **Coming from the PS4?** The file has the same format. Start the game once on the Xbox, close it, then replace the `wwfwfestp.nv` it made with the one from your PS4.
- **Don't load an old save state** (the RetroArch snapshot feature) after updating. It also brings back the unlocks from that moment.

## What this is

1. **Two MAME cores.** MAME 2003-Plus with a new driver for the extra hardware WrestleFest Plus needs. The source is in the [PS4 project](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4): [`v0.1.1`](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4/tree/v0.1.1) for stable and [`v0.2.0-beta.2`](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4/tree/v0.2.0-beta.2) for online. This repo compiles the same code for the Xbox.
2. **RetroArch's official Xbox Series app,** repacked with those cores inside. An Xbox app may only load cores from its own package, so a core file alone can't be added to a RetroArch you already have.
3. **A ROM script.** It turns your own WrestleFest ROM and the official patch into one `wwfwfestp.zip`. How that works is explained in the [PS4 project](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4#how-the-rom-is-repacked).

> **No game files are in this repo.** You need your own `wwfwfest.zip` (the World set) and the WrestleFest Plus v3.1.5 patch from its author.

**What is changed in RetroArch:** its name and publisher, so it installs next to a normal RetroArch, its link name, and the folder where it looks for core descriptions, which is now inside the app. Nothing else. The package has to be signed again because its contents changed.

## What the build uses

| Source | Version |
|---|---|
| [libretro/mame2003-plus-libretro](https://github.com/libretro/mame2003-plus-libretro) | commit `d97e113` |
| [wrestlefest-plus-ps4](https://github.com/livefilesinfo-sys/wrestlefest-plus-ps4) | `v0.1.1` and `v0.2.0-beta.2` |
| [RetroArch for Xbox Series](https://www.retroarch.com/?page=platforms) | 1.22.2, libretro's build of December 31, 2026 |
| [mstorsjo/llvm-mingw](https://github.com/mstorsjo/llvm-mingw) | 20261215 |
| [microsoft/msix-packaging](https://github.com/microsoft/msix-packaging) | commit `25a65f5` |

## Testing

Summary only. The full record, including what was *not* tested, is in [TESTING.md](TESTING.md).

- **On a PC:** both Xbox cores ran the game and gave the same pictures as the normal version.
- **Online, on a PC:** an Xbox core and a core built for another system played together and stayed identical.
- **On a real Xbox:** not yet.

## Known limits

- Not tested on a real Xbox: installing, starting, speed, sound, controllers, USB drives and online play.
- For Xbox Series X and S. Xbox One is not supported; this uses RetroArch's Series version.
- Left out: controller vibration.
- The first frame can flash red for an instant when the game starts.

## Reporting a problem

Open an issue with your Xbox model (Series X or S), the core (STABLE or ONLINE BETA), the game mode, what happened, how many players, and whether it happens every time. For an install problem, paste the exact error from the Device Portal.

## What's in here

| Path | |
|---|---|
| `scripts/build_xbox.sh` | builds both cores and the app |
| `scripts/make_package.py` | adds the cores to RetroArch's official app |
| `scripts/check_package.py` | checks the finished app file |
| `scripts/make_rom.py` | builds the ROM from your files |
| `windows/` | the double-click builder for Windows |
| `src/` | small pieces the cores need on the Xbox |
| `.github/workflows/release.yml` | builds a version and publishes the download |

## Credits and licenses

- **WrestleFest Plus** and its MAME changes: HeyBotcha
- **WWF WrestleFest**: Technos Japan, 1991
- **MAME** and **MAME 2003-Plus**: MAMEdev and the libretro team. The original WrestleFest driver is by David Haywood
- **RetroArch** and its Xbox version: the libretro team
- **llvm-mingw**: Martin Storsjö. **MSIX packaging** and **VCLibs**: Microsoft

The parts keep their own licenses: MAME 2003-Plus uses the old MAME license, which **does not allow commercial use**. RetroArch is GPLv3; its source is at [libretro/RetroArch](https://github.com/libretro/RetroArch). The WrestleFest Plus MAME changes were published under GPL-2.0. The downloads are built by GitHub from the source in this repo.

Free, not for sale. This is an unofficial package, so please don't report its problems to the RetroArch team. Not affiliated with or endorsed by Technos, WWE, Microsoft, HeyBotcha, or the MAME and libretro teams. All trademarks belong to their owners.
