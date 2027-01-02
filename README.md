# Open Wide (SPT 5.0)

Force open key-locked doors by shooting them with the right ammo or hitting them with the right melee weapon. One hit opens the door by default, or you can make it take several hits or a shot on every hinge.

Which ammo and melee weapons work is set from the Server Information Center (SIC), so you can change it without touching any files, and other mod authors or users can add their own ammo.

**Compatible with:** SPT 5.0.x (EFT 1.3.5)

## What it does

- A bullet from a listed ammo type, or a hit from a listed melee weapon, opens a **key-locked** door in a single hit. "Hits to open" can raise that number.
- **Hinge Mode** makes you shoot every hinge instead, in any order.
- Doors that use a **keycard** stay closed, unless you turn on "Keycard doors can be opened".
- Doors that aren't key-locked stay closed, unless you turn on "Blast open any door".
- Car trunks and safes can be opened the same way, each with its own switch ("Open containers", "Open safes"). Both are off by default.
- You can blacklist doors by their **key or keycard** (every door using it stays locked) or by **door ID**, and switch the blacklists off without deleting them.
- Save several sets of settings as **presets** and switch between them.
- Works in solo play. There is no multiplayer (Fika) sync, so other players won't see the door open.

## Installation

The mod has a server part and a client part. Extract the release into your SPT folder so the files end up at:

```
BepInEx/plugins/OpenWide/OpenWide.deps.json
BepInEx/plugins/OpenWide/OpenWide.dll
BepInEx/plugins/OpenWide/OpenWide.pdb
SPT_Runtime/user/mods/OpenWide/config.json
SPT_Runtime/user/mods/OpenWide/OpenWide.Server.dll
```

Updating from an older version? Keep your own `config.json`, or your current settings go back to the defaults.

## Settings (SIC)

Start the server and open the Server Information Center, then choose **Open Wide**. Put one item ID per line.

| Setting | Description |
|---|---|
| Enabled | Turns the mod on or off. |
| Keycard doors can be opened | Off by default. Keycard doors open the same way as key-locked doors. |
| Blast open any door | Off by default. Any door opens, including doors without a key. Keycard doors stay closed unless "Keycard doors can be opened" is also on. |
| Ignore Key/Keycard list | Off by default. Ignores the blacklists (keys, keycards and doors) without deleting them. |
| Open containers | Off by default. Any trunk, locked or not, opens when hit. Safes are a separate setting. |
| Open safes | Off by default. Any safe, locked or not, opens when hit. |
| Use any ammo/Melee weapon | Off by default. Any ammo and any melee weapon to open doors. Ignores the ammo and melee lists without deleting them. |
| Disable melee weapons | Off by default. Melee weapons can't open doors, trunks or safes, even when "Use any ammo/Melee weapon" is on. The melee list is kept. |
| Hits to open | 1 by default. How many hits a door takes before it opens. Not used while "Hinge Mode" is on. A whole shotgun shell counts as one hit, and hits reset every raid. Trunks and safes always take one. |
| Hinge Mode | Off by default. Shoot every hinge to open a door, in any order. Melee weapons still work anywhere on the door, and so does any hit on a sliding door. |
| Shots per hinge | 1 by default. How many shots each hinge takes while "Hinge Mode" is on. Melee weapons and sliding doors take this many hits in total. |
| Ammo that opens doors | Ammo template IDs that open doors. |
| Melee weapons that open doors | Melee weapon template IDs that open doors. |
| Blacklisted keys and keycards | Key and keycard IDs whose doors are never opened. |
| Blacklisted doors | Optional. Door IDs that are never opened. |

Changes apply at the start of your next raid. The settings in use are saved in `user/mods/OpenWide/config.json`, which you can also edit by hand.

**Reset to Default** fills the page with the settings the mod ships with. Nothing is stored until you press **Save**.

### Presets

Pick a preset at the top of the page to switch all settings at once.

- **Create Preset** makes a new preset from the settings on the page, and you can name it right away.
- Presets you create can be renamed and deleted. **Default** can't, but you can change its settings.
- **Save** saves to the preset that is selected.
- Presets are saved in `user/mods/OpenWide/presets.json`. If you edit `config.json` by hand, the edit goes to the selected preset the next time the server starts.

### Finding item IDs

- Look items up on [Tarkynator](https://tarkynator.com) (ammo, melee weapons, keys, etc).
- Or turn on **Log Door Hits** in the plugin's advanced client settings (F12, "Show advanced settings"). Every door you hit is printed to `BepInEx/LogOutput.log` with the ammo, weapon, key and door IDs. This setting is off by default.

## Notes

- Another mod that changes how doors or hits work may conflict.
- If the server config can't be read, the mod does nothing and logs one warning.

## Credits

This mod stands on other people's work:

- **dvize**, author of [BackdoorBandit](https://github.com/dvize/BackdoorBandit). The way Open Wide detects a door from a hit and forces it open is adapted from Backdoor Bandit's code.
- **v-engelowski** and **thuynguyentrungdang**, who maintained forks of Backdoor Bandit for newer SPT versions. The version I studied and adapted from is [thuynguyentrungdang/backdoorbandit](https://github.com/thuynguyentrungdang/backdoorbandit).
- **ArchangelWTF** and **RainbowPC**, authors of [Lots of Loot Redux](https://github.com/ArchangelWTF/LotsofLoot). The server mod's setup for SPT 5.0 and its SIC settings page follow how that mod is built.
- **MoxoPixel** (Emil Andersson), for [Tarkynator](https://tarkynator.com), used for looking up item IDs.
- The **SPT** team and the SP-Tushonka maintainers, for the SPT 5.0 server, client modules and Server Information Center, and the **BepInEx** team.

If I've missed you, please open an issue and I'll add you.

## Building from source

Requirements: Visual Studio 2022+ (or the .NET 10 SDK). Packages come from the SP-Tushonka NuGet feed set in `NuGet.Config`.

1. Clone the repo.
2. Build `Server/OpenWide.Server.csproj` and `Client/OpenWide.Client.csproj` in Release.
3. Outputs: `Server/bin/Release/net10.0/` and `Client/bin/Release/net10.0/OpenWide.dll`.

## License

MIT. See [LICENSE](LICENSE).
