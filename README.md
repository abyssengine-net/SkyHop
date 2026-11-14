<img width="1211" height="644" alt="image" src="https://github.com/user-attachments/assets/cc4b9ef9-fdfe-4604-ab4f-09670457a9d8" />

# UiTransitions

The menus of a small game, Sky Hop, made with [AbyssEngine](https://abyssengine.net) to show an
interface that moves: buttons that grow under the pointer, panels that open and close with motion,
switches that slide and lists that unfold. Every move is in its style sheets; its code only adds and
removes classes and hears clicks.

## What is in it

- **The title screen**: the game's name drops in and lands with a bounce, and the menu's buttons rise
  in one after another, each a little later than the one above. Clouds drift and the sun glows.
- **Buttons**: each grows a little under the pointer, with a spring that overshoots and settles, and
  sinks onto its edge as it is pressed. Keys and a gamepad show a ring round the one they reach.
- **Panels**: Settings, Level Select and the quit dialog open over the title screen. The screen behind
  dims, the menu slides back, and the panel springs up from a little smaller; it closes the same way
  backwards, and only then is hidden.
- **Settings**: three tabs, a marker sliding under the one picked and its page sliding in as the last
  one slides out; switches whose knob springs across, sliders whose handle swells as it is held, and
  a dropdown whose arrow turns over and whose list unfolds from its top. **Reduce motion** makes every
  move instant.
- **Level Select**: the level cards are dealt in one after another as the panel opens. A card lifts
  under the pointer, its shadow growing beneath it; a locked one shakes its head when pressed.
- **The loading screen**: Play fades it in over everything, a spinner turning and a bar filling from
  its left edge, then fades it out again.
- **Notes**: a note slides in from the top right, "Settings saved" or a level ready to play, and slides
  away three seconds later.

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Point at and press | Mouse | |
| Move between controls | The arrow keys | Left stick, or the pad's arrows |
| Press | Enter | A |
| Close what is open, or ask to quit | Escape | B |

## Running it

UiTransitions needs AbyssEngine 0.4.0, installed with AbyssHub. Open the project from AbyssHub or in
the editor, open `scenes/Main.scene` and press Play. It uses no packages.

## Where each move is

| File | What it does |
| --- | --- |
| `assets/ui/theme.css` | The colors, the font, every control's look and motion, a panel's opening and closing, and Reduce Motion |
| `assets/ui/main-menu.css` | The sky, the title dropping in, the buttons rising one after another, the menu sliding back behind a panel |
| `assets/ui/settings-panel.css` | The tabs' marker and the pages sliding across |
| `assets/ui/level-select.css` | The cards dealt in one after another |
| `assets/ui/level-card.css` | A card lifting, sinking and shaking |
| `assets/ui/quit-dialog.css` | The dialog popping further than the other panels |
| `assets/ui/loading-screen.css` | The screen fading as one, the spinner and the bar filling from its left |
| `assets/ui/toast.css` | The note sliding in and out |

The documents (`assets/ui/*.ui`) hold the elements and their classes; the scripts (`scripts/`) give
each panel the class `open` as it opens and take it away as it closes, and add the panels to the title
screen as it is shown.

## Credits and licenses

- **Fredoka**, the font every menu is drawn in, by The Fredoka Project Authors
  (https://github.com/hafontia/Fredoka-One), under the SIL Open Font License 1.1:
  `assets/fonts/Fredoka/OFL.txt`.
- **AbyssEngine**, and the software it carries, each under its own license.

Every build writes `THIRD-PARTY-NOTICES.txt` beside the game, with the license of everything it
carries, the font's included.
