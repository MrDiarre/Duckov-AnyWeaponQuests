ANY WEAPON FOR KILL QUESTS    |    Escape from Duckov

To check the installed version, right-click AnyWeaponQuests.dll in Windows
and open Properties > Details > File version.

This mod includes AI-generated code.

Steam Workshop
Subscribe to the mod. Launch Duckov and enable Any Weapon for Kill Quests in
the Mods menu. Disable Ignore Kill Quest Conditions and any other mod that
bypasses kill requirements. Use one copy of this mod at a time.

Manual installation on Windows
1. Disable Ignore Kill Quest Conditions and any other mod that bypasses kill
   rules. Exit Duckov. This mod cannot restore checks skipped by another mod.
2. In your Steam Library, right-click Escape from Duckov and choose Manage
   > Browse local files. Open Duckov_Data and then Mods. Create Mods if missing.
3. Extract the AnyWeaponQuests folder into Mods. Check that the path ends in
   Duckov_Data\Mods\AnyWeaponQuests\info.ini, with both DLLs beside info.ini.
4. Launch the game and enable Any Weapon for Kill Quests in the Mods menu.

What changes
The standard kill counter ignores the specific weapon ID. You still need the
right target, number of kills, map, buff and hit type whenever required.
Generic objectives should hide the weapon line or show the game's equivalent
of "any weapon". Handwritten mission dialogue may still name the weapon.
Delivery, collection and equipment tasks are outside the scope of this mod.

Quick check
Use a quest with a weapon and a second requirement, such as a headshot.
With a different weapon, try a body shot first. The counter should stay put.
A qualifying headshot should then advance it by one.

To remove, disable the mod and quit. Unsubscribe if you installed via Steam.
For a manual installation, remove only the AnyWeaponQuests folder.
Disabling restores the original rules. Progress already earned may stay saved.

Support
The objective display was checked in-game on Official Sniper. Kill credit was
tested in simulation. The game version and other mods can affect compatibility.
If the counter does not move, look for [AnyWeaponQuests] in
%USERPROFILE%\AppData\LocalLow\TeamSoda\Duckov\Player.log

Technical notes
This independent mod was inspired by KangyuPL's Ignore Kill Quest Conditions.
It replaces only the read of withWeapon in Health_OnDead and two quest text
getters. It never writes the quest flag. Harmony 2.4.1 (net48) is included
under the MIT license. See Harmony-LICENSE.txt.

Optional rebuild
The included DLL was built with Mono using stand-ins for the game and Unity
references. No stand-in DLLs are distributed. To compile against the actual game,
copy the mod folder outside the game, then run this from its source directory
with a .NET SDK installed, substituting your actual path as needed.

dotnet build -c Release -p:DuckovPath="C:\Program Files (x86)\Steam\steamapps\common\Escape from Duckov"

Replace only AnyWeaponQuests.dll with the result from bin\Release\netstandard2.1.

License
The original mod code is free to use, modify and distribute under the MIT
License. See LICENSE for the copyright and permission notice. Harmony has
its own notice in Harmony-LICENSE.txt.
