# Free Crosshair

A free crosshair overlay for PC games on Windows 10 and 11. It puts a custom crosshair in the middle of your screen, on top of any game.

## Install

Go to **[Releases](../../releases/latest)**. There are two downloads:

| File | Use it for |
|------|-----------|
| **FreeCrosshair.exe** | Games in **Borderless** or **Windowed** mode. Double-click it, nothing to install. |
| **FreeCrosshair-GameBar-Widget.zip** | Games in **exclusive fullscreen** (see [Fullscreen games](#fullscreen-games-game-bar-widget)). |

The first time you run the exe, Windows may say **"Windows protected your PC"**. Click **More info → Run anyway**. (This shows up because the app isn't code-signed, not because something is wrong.)

Tip: put the exe somewhere permanent (like `Documents\FreeCrosshair`) before ticking **Start with Windows**.

## Using it

| Key | Does |
|-----|------|
| **F8** | Show / hide the crosshair |
| **F9** | Switch to the next profile |
| **F10** | Open settings |

You can change these keys in settings. Closing the settings window keeps the crosshair running: find it in the system tray (bottom-right, near the clock). Right-click the tray icon to quit.

**The desktop app needs the game in Borderless or Windowed mode.** A normal overlay can't draw over *exclusive* fullscreen. For that, use the Game Bar widget below.

## Fullscreen games (Game Bar widget)

The widget draws the crosshair through Xbox Game Bar, which can show on top of fullscreen games.

1. Download **FreeCrosshair-GameBar-Widget.zip**, extract it, and double-click **Install-Widget.bat**. Windows asks for permission once (to trust the widget's certificate). Click **Yes**.
2. Start the game, press **Win+G**, open the widget menu and choose **Free Crosshair**.
3. Click the **pin** icon on the widget, then press **Win+G** to go back to the game.
4. The **gear** icon opens settings: presets, or paste a code from the desktop app (**Copy crosshair code**).

Turn on **mouse click-through** in Game Bar so the crosshair never catches clicks. Remove the widget with `Uninstall-Widget.bat`.

Each build signs the widget with a brand-new certificate and deletes the private key right after, so the certificate you trust can't be used to sign anything else.

If the widget doesn't appear in a fullscreen game, Game Bar is blocked there. Check by pinning Game Bar's own **Performance** widget.

## Features

- Styles: cross, T-shape, X, dot, circle, circle + cross, or your own PNG image
- Color, line length, thickness, center gap, center dot (square or round), outline color and thickness
- Opacity, nudge left/right/up/down, pick which monitor
- Any number of profiles
- **Share codes**: "Copy crosshair code" gives a line of text a friend can paste into their app
- Live zoomable preview

## Is it safe with anti-cheat?

The app never touches the game. No injection, no memory reading, no file changes. It's a separate see-through window on top of the screen, like a Discord overlay. Still, some competitive games or tournaments have their own rules about crosshair overlays, so check the rules of the game you play.

## Where settings are saved

`%APPDATA%\FreeCrosshair\config.ini`. Delete that folder to reset everything.

## Building from source

Desktop app (needs the .NET SDK on Windows):

```
dotnet build FreeCrosshair.csproj -c Release -o out
```

Game Bar widget (needs Visual Studio with the UWP workload): open `widget/FreeCrosshairWidget.csproj`.

Every push is built and tested by GitHub Actions. To ship an update, bump `<Version>` in `FreeCrosshair.csproj` and push to `main`: the build publishes a new release with the exe automatically.

## License

MIT
