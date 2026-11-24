<img width="1211" height="644" alt="image" src="https://github.com/user-attachments/assets/cc4b9ef9-fdfe-4604-ab4f-09670457a9d8" />

# SkyHop

The menus of a small game, Sky Hop, made with [AbyssEngine](https://abyssengine.net) to show animated UI. All the
motion is in style sheets. The C# code only adds and removes classes and handles clicks.

## Features

- A title screen where the name drops in with a bounce and the buttons rise in one by one.
- Buttons that grow on hover and sink when pressed.
- Settings, Level Select and Quit panels that spring open and closed.
- Animated tabs, switches, sliders and a dropdown.
- Level cards that deal in, lift on hover, and shake when locked.
- A loading screen and pop-up notifications.
- A **Reduce motion** setting that turns the animation off.

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Select | Mouse or arrow keys | Left stick or D-pad |
| Press | Click or Enter | A |
| Close, or quit | Escape | B |

## Run it

1. Open the project in AbyssHub. The Hub installs the engine version the project uses.
2. Open `assets/scenes/Main.scene` and press **Play**.

## Where the animations are

| File | Contains |
| --- | --- |
| `theme.css` | Colors, the font, every control, panels opening and closing, Reduce motion |
| `main-menu.css` | The sky, the title and the menu buttons |
| `settings-panel.css` | The tab marker and the pages |
| `level-select.css` | The cards dealing in |
| `level-card.css` | A card's hover, press and shake |
| `quit-dialog.css` | The quit dialog |
| `loading-screen.css` | The loading screen, its spinner and its progress bar |
| `toast.css` | Notifications |

These files are in `assets/ui/`, next to the `.ui` documents they style. The scripts in `scripts/` add the `open`
class to a panel when it opens and remove it when it closes.

## Credits

- **Fredoka** font by The Fredoka Project Authors (https://github.com/hafontia/Fredoka-One), under the SIL Open Font
  License 1.1. See `assets/fonts/Fredoka/OFL.txt`.

Each build writes `THIRD-PARTY-NOTICES.txt` next to the game, with the licenses of everything it includes.
