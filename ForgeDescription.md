Shoot a locked door with the right ammo, or hit it with the right melee weapon, and it opens. One hit is enough by default, or you can make doors take several hits or a shot on every hinge. Car trunks and safes can be opened the same way.

Which ammo and melee weapons work is set in the **Server Information Center (SIC)**, so you can change it without touching any files.

## Features

- Listed ammo and melee weapons open **key-locked doors** in a single hit by default.
- **Keycard doors** stay closed by default. Turn on "Keycard doors can be opened" to include them.
- **Blast open any door** opens any door, including doors with no key. Keycard doors still follow the keycard setting.
- **Open containers** opens any car trunk. **Open safes** opens any safe. Each has its own switch.
- **Use any ammo/Melee weapon** lets any ammo and any melee weapon work, ignoring the lists.
- **Disable melee weapons** stops melee weapons from opening anything, even with "Use any ammo/Melee weapon" on.
- **Hits to open** sets how many hits a door takes, from 1 to 20.
- **Hinge Mode** makes you shoot every hinge to open a door, in any order. **Shots per hinge** sets how many shots each one takes, from 1 to 10.
- Blacklist doors by **key or keycard ID** or by **door ID**. "Ignore Key/Keycard list" switches the blacklists off without deleting them.
- **Presets** let you save several sets of settings and switch between them at the top of the page. **Reset to Default** brings back the settings the mod ships with.
- Everything is off by default except the basic key-locked door opening.

## Default ammo and melee weapons

These work out of the box. You can add or remove any of them in the SIC via ItemID.

**Ammo**

| Type | Ammo |
|---|---|
| 12/70 | AP-20 armor-piercing slug, Grizzly 40 slug, makeshift .50 BMG slug, Poleva-6u slug |
| 20/70 | Dangerous Game Slug, TSS Armor Piercing Slug |
| 23x75mm | Barrikada slug |
| .50 BMG | M21, M33, M903 SLAP |

**Melee weapons**

- Freeman crowbar
- Red Rebel ice pick

## Settings

Start the server, open the Server Information Center and choose **Open Wide**.

Changes apply at the start of your next raid. Find item IDs on [Tarkynator](https://tarkynator.com), or turn on **Log Door Hits** in the plugin's advanced client settings (F12) in game to print the IDs of everything you hit to `BepInEx/LogOutput.log`.

## Installation

The mod has a server part and a client part. Extract the release into your SPT folder.

Updating from an older version? Keep your own `config.json`, or your current settings go back to the defaults.

## Notes

- Works in solo play. There is no Fika sync, so other players won't see the door open.
- Another mod that changes how doors or hits work may conflict.
- If the server config can't be read, the mod does nothing and logs one warning.

## Credits

- **dvize**, author of [BackdoorBandit](https://github.com/dvize/BackdoorBandit). The door detection and forced opening are adapted from its code.
- **v-engelowski** and **thuynguyentrungdang**, for their Backdoor Bandit forks for newer SPT versions.
- **ArchangelWTF** and **RainbowPC**, authors of [Lots of Loot Redux](https://github.com/ArchangelWTF/LotsofLoot). The SPT 5.0 server setup and SIC page follow how that mod is built.
- **MoxoPixel**, for [Tarkynator](https://tarkynator.com).
- The **SPT** team, the SP-Tushonka maintainers and the **BepInEx** team.