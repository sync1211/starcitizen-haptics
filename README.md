# Haptics for StarCitizen

Haptic integration for StarCitizen using the telemetry added in 4.10.3.

Supports both the [OWOSkin](https://owogame.com/) and [bHaptics TactSuit and x40](https://www.bhaptics.com/de/) haptic vests.</br>
Support for more haptic systems may be added in the future.

![screenshot](./.github/screenshot.png)

## Sensations

* Environmental pressure
* G-Force
* High Heart rate
* Suffocation
* Radiation
* Death
* Downed
* Boost
* Heal
* Quantum Acceleration, Deceleration and Travel (Still WIP for OWO)
* (Planned) Firing ship weapons

## Setup

### Enabling the local Telemetry API
See [Enable the Service](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/#enable-the-service)

Example `user.cfg`:
```
server.game.telemetry.enabled = 1
server.game.telemetry.passphrase = please-change-this-passphrase
server.game.telemetry.stream.interval.ms = 50
server.game.telemetry.debug.displayinfo = 1
server.game.telemetry.trigger.actions.enabled = 1
```

### Setting up SC-Haptics

Copy the value of `server.game.telemetry.passphrase` into the `settings.json` file using the key `TelemetryPassphrase`.

The program will prompt you for the passphrase in a future version.

## Configuration

Settings are stored within `settings.json` generated on first startup.

Overview of important settings:
* `<Effect>Enabled`: Determines if a specific effect (e.g, Boost) will be played
* `HapticsBackend`: Either `OWO` or `bHaptics
* `OWOAddress`: IP Address of the MyOWO app. Set to `null` to be prompted on startup.
* `UseShipTheme`: Set to `true` to change the color of the CLI based on the ship the player is piloting.
* `UITheme`: Sets the default CLI color when not in a ship. Uses StarCitizen manufacturer names.
* `TelemetryPassphrase`: The value of the `server.game.telemetry.passphrase` from the `user.cfg` file.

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