# Any Weapon for Kill Quests

**[Download AnyWeaponQuests.zip](https://raw.githubusercontent.com/MrDiarre/Duckov-AnyWeaponQuests/refs/heads/main/downloads/AnyWeaponQuests.zip)**

Use your favorite weapon for standard kill quests in **Escape from Duckov**. The mod removes the weapon restriction from the kill counter and the objective list. You still need the right enemy, number of kills, location, buffs and hit type.

![Official Sniper before and after enabling the mod. The StG 77 requirement disappears. Lordon, the Warehouse Area, the required headshot and the VPO hand-in remain.](Steam-gallery/01-Comparison.png)

In **Official Sniper**, you can leave the StG 77 at home. Land a headshot on Lordon in the Warehouse Area and hand in the VPO (Lordon Mod) as usual. Orange's dialogue still suggests the StG-77 because the mod leaves story text alone.

<details>
<summary>View both full quest screenshots</summary>

### Before · Mod disabled

![Official Sniper before enabling the mod. The objectives include Use Weapon StG 77.](Steam-gallery/02-Before.jpg)

### After · Mod enabled

![Official Sniper with the mod enabled. The weapon line is gone. The location, headshot requirement, item hand-in and rewards are unchanged.](Steam-gallery/03-After.jpg)

</details>

## Install

Choose one method. Disable **Ignore Kill Quest Conditions** and other mods that skip kill requirements. This mod cannot restore checks another mod has disabled.

### Manual installation on Windows

1. Close Duckov. Download **AnyWeaponQuests.zip** above and double-click it in File Explorer.
2. In your Steam Library, right-click **Escape from Duckov** and choose **Manage → Browse local files**.
3. Open `Duckov_Data\Mods`, creating `Mods` if needed. Drag the single `AnyWeaponQuests` folder from the ZIP into `Mods`.
4. Check for `Duckov_Data\Mods\AnyWeaponQuests\info.ini`. Start Duckov and enable **Any Weapon for Kill Quests** under **Mods**.

If you used GitHub's **Code → Download ZIP**, open `Duckov-AnyWeaponQuests-main` and copy just the [AnyWeaponQuests](AnyWeaponQuests/) folder. Both downloads use the same mod files.

Keep the folder named `AnyWeaponQuests` when updating. To check the installed version in Windows, right-click `AnyWeaponQuests.dll` and choose **Properties → Details → File version**. The first release shows `1.0.0.0`.

### Steam Workshop

If you installed via Steam Workshop, enable **Any Weapon for Kill Quests** in **Mods**. Harmony is included.

## What stays the same

- Your character must get credit for the kill. The target and required kill count still matter.
- Both headshot rules work. Some quests require headshots and others forbid them.
- Map and buff conditions still apply. Item deliveries, equipment tasks and rewards are unchanged.

To turn the mod off, disable it in **Mods**. Future kills will use the original weapon rules. Progress already earned may stay saved.

## Troubleshooting

If a kill does not count, check the remaining objective lines first. Confirm that only one copy of this mod is active. For loading errors, search for `[AnyWeaponQuests]` in `%USERPROFILE%\AppData\LocalLow\TeamSoda\Duckov\Player.log`.

The screenshots show the in-game quest log. Kill credit was tested in simulation across 16,384 combinations of quest and hit conditions. The screenshots do not show a completed kill.

## Build from source

The [C# source](AnyWeaponQuests/source/ModBehaviour.cs) uses Harmony to make three reads of the `withWeapon` flag return false. One controls kill credit and two control objective text. The mod leaves the stored quest flag alone.

To build against your own game files, install a .NET SDK that supports .NET Standard 2.1. From the repository root, run the following command with your game directory.

```powershell
dotnet build .\AnyWeaponQuests\source\AnyWeaponQuests.csproj -c Release -p:DuckovPath="C:\Program Files (x86)\Steam\steamapps\common\Escape from Duckov"
```

With the game closed, copy `AnyWeaponQuests.dll` from `AnyWeaponQuests\source\bin\Release\netstandard2.1\` into the installed mod folder. Keep the included `0Harmony.dll` alongside it.

### Package an update

The `AnyWeaponQuests` directory is the source for both the install ZIP and the local Workshop upload. Keep the public `info.ini` free of a personal Workshop ID. Preserve the `publishedFileId` in the publisher's local copy when updating an existing Workshop item.

For a new version, update `AssemblyVersion` in `ModBehaviour.cs` and rebuild the DLL. After copying the DLL into the repository’s `AnyWeaponQuests` folder, run these PowerShell commands from the repository root. Review the staged files and commit the ZIP together with the mod.

```powershell
git add -- AnyWeaponQuests
git archive --format=zip -o downloads/AnyWeaponQuests.zip (git write-tree) AnyWeaponQuests/
git add -- downloads/AnyWeaponQuests.zip
```

## Credits and license

This independent mod was inspired by KangyuPL's **Ignore Kill Quest Conditions**. It includes AI-generated code.

The original mod code is available under the [MIT License](LICENSE). You can use, modify and distribute it, including commercially, with the copyright and license notices intact. [Harmony 2.4.1](AnyWeaponQuests/Harmony-LICENSE.txt) retains its own MIT notice. The code license does not cover game artwork or the game content shown in the screenshots.
