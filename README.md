# Moonfletch

Archery at night, drawn like an engraving. You have a handful of arrows, the wind has its own ideas, and at the end of every place there is something big waiting.

[**Download for Windows**](https://github.com/cxnieto/Moonfletch/releases/latest): unzip it and open the game, there is nothing to install.

![In the gold](Docs/bullseye.jpg)

Started as a physics exercise (ArcheryPhysics) for class and kept growing.

## What is in it

- 5 places with 8 stages each: a meadow, a pine wood, a harbour, an abbey and a mountain top
- Paper faces that swing, run away or come at you, balloons, lanterns that give an arrow back, and wooden hares, boars, stags and owls on wheels
- 5 big ones, from a scarecrow to the Moon Hare. They light up for a moment, and if you are late they take an arrow
- Cups against five archers, a Long Watch with one arrow for every mark, and a stage of the day
- 6 bows and 8 kinds of arrow
- 30 trophies, English and Spanish, mouse, keyboard and gamepad

| | |
|---|---|
| ![The Long Watch](Docs/watch.jpg) | ![A cup](Docs/cup.jpg) |

## Controls

| | Mouse and keyboard | Gamepad |
|---|---|---|
| Look | Mouse | Right stick |
| Aim | Right button or Shift | LT |
| Draw and loose | Hold and let go of the left button or Space | RT |
| Let the cord down | E while drawing | B |
| Special arrow | Q or the wheel | Y |
| Pause | Esc | Start |

## How it is made

Unity 6000.3.15f1 (URP). Open `Assets/Moonfletch/Scenes/Game.unity` and press Play.

Every place is a scene that loads next to `Game`. A stage is one line of text in its place's asset, like `face d28 r1 swing3 s.22`, so a new one takes a minute. The arrows fly in plain C#, with drag and wind, and the tests use an archer with better or worse hands to check that every stage can be done. The look is one full screen shader that turns light into lines.

Nature models are from Kenney's Nature Kit (CC0). Fonts are Cinzel and Cormorant Garamond (OFL). See `CREDITS.txt`.
