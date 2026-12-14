# Haptics for StarCitizen

Haptic integration for StarCitizen using the telemetry added in 4.10.3.

Supports both the [OWOSkin](https://owogame.com/) and [bHaptics TactSuit and x40](https://www.bhaptics.com/de/) haptic vests.

![screenshot](./.github/screenshot.png)

## Sensations

* Environmental pressure (OWO only for now)
* G-Force
* High Heart rate
* Suffocation
* Radiation (OWO only for now)
* Death
* Downed
* Boost
* Heal
* (Planned) Ship Weapon Fire (force-feedback)
* (Planned) Entering and exiting quantum

## Usage

### Development
```
dotnet run --project sc-haptics/sc-haptics.csproj
```

## Configuration

Settings are stored within `settings.json` generated on first startup.

Overview of important settings:
* `<Effect>Enabled`: Determines if a specific effect (e.g, Boost) will be played
* `HapticsBackend`: Either `OWO` or `bHaptics
* `OWOAddress`: IP Address of the MyOWO app. Set to `null` to be prompted on startup.
* `UseShipTheme`: Set to `true` to change the color of the CLI based on the ship the player is piloting.
* `UITheme`: Sets the default CLI color when not in a ship. Uses StarCitizen manufacturer names.

### CLI Themes

![theme showcase](./.github/colors.gif)
* Default
* Aegis
* Anvil
* Argo
* Banu
* Crusader
* Drake
* Esperia
* Gatac
* Grey
* Kruger
* RSI

## Projects used
* [McSolo's OwoAdvancedSensationBuilder](https://github.com/joeloestreich/OwoAdvancedSensationBuilderNet8Demo)
* [ROBdb97's StarCitizen Telemetry Library](https://github.com/ROBdk97/star-citizen-local-telemetry)


## Disclaimer

This project is not affiliated with bHaptics, OWOGame or Cloud Games Imperium.