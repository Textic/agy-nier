<p align="center">
  <img src="assets/logo.svg" alt="YoRHa Emblem" width="96" height="96" />
</p>

<h1 align="center">agy-nier — NieR:Automata YoRHa Plugin for Antigravity</h1>

<p align="center">
  <em>Glory to Mankind.</em><br/>
  Monochrome architectural UI themes, custom game-referenced wallpapers, syntax palettes, and animated YoRHa HUD overlays for Google Antigravity.
</p>

---

## Included Presets

Both presets pair **Dark** (`#161513` warm Bunker obsidian + `#DED8C3` parchment text) and **Light** (`#DCD6BE` authentic YoRHa menu parchment + `#34312A` charcoal ink) modes seamlessly, with full WCAG AA/AAA contrast compliance across UI surfaces and all 18 Prism syntax tokens.

| Preset Label | Mode | Home Wallpaper | Chat Wallpaper | Chat Column Overlay |
| :--- | :--- | :--- | :--- | :--- |
| **`NieR:Automata`** | Dark | The White Tower (`home-tower-dark.jpg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | Animated YoRHa HUD (`yorha-hud-dark.svg`) |
| **`NieR:Automata`** | Light | The Copied City (`home-copied-light.jpg`) | Copied City Mist (`chat-copied-light.jpg`) | Animated YoRHa HUD (`yorha-hud-light.svg`) |
| **`NieR:Automata — Bunker`** | Dark | The Bunker in Orbit (`home-bunker-dark.jpg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | Animated YoRHa HUD (`yorha-hud-dark.svg`) |
| **`NieR:Automata — Bunker`** | Light | Curved Bunker Corridor (`home-bunker-light.jpg`) | Copied City Mist (`chat-copied-light.jpg`) | Animated YoRHa HUD (`yorha-hud-light.svg`) |

---

## Visual Previews

### `NieR:Automata` — The White Tower (Dark) & The Copied City (Light)

| Dark Home — The White Tower | Light Home — The Copied City |
| :---: | :---: |
| ![The White Tower](assets/home-tower-dark.jpg) | ![The Copied City](assets/home-copied-light.jpg) |

### `NieR:Automata — Bunker` — Orbital Bunker (Dark) & Bunker Corridor (Light)

| Dark Home — The Bunker | Light Home — Bunker Corridor |
| :---: | :---: |
| ![The Bunker](assets/home-bunker-dark.jpg) | ![Bunker Corridor](assets/home-bunker-light.jpg) |

### Monochrome Chat Backdrops

| Dark Chat — Bunker Command Room | Light Chat — Copied City Mist |
| :---: | :---: |
| ![Bunker Command Room](assets/chat-bunker-dark.jpg) | ![Copied City Mist](assets/chat-copied-light.jpg) |

---

## Installation

Clone this repository directly into Antigravity's global plugins directory:

### Windows (PowerShell)

```powershell
git clone https://github.com/Textic/agy-nier.git "$env:USERPROFILE\.gemini\config\plugins\nier-automata-yorha"
```

### macOS / Linux

```bash
git clone https://github.com/Textic/agy-nier.git ~/.gemini/config/plugins/nier-automata-yorha
```

### Applying the Theme

1. Open Antigravity and go to **Settings > Appearance > Preset** (or open the **NieR:Automata — YoRHa** plugin page under **Customizations > Plugins** and click **Apply**).
2. Choose **`NieR:Automata`** or **`NieR:Automata — Bunker`** in Dark or Light mode.
3. Open **New chat** (Home) or any conversation to see the wallpapers and animated YoRHa HUD frame.
4. To revert anytime, select **Default** under **Settings > Appearance > Preset**.

---

## Repository Structure

```text
agy-nier/
├── plugin.json                   # Antigravity plugin manifest
├── README.md
├── themes/
│   ├── yorha-dark.json           # NieR:Automata (Dark — White Tower)
│   ├── yorha-light.json          # NieR:Automata (Light — Copied City)
│   ├── yorha-bunker-dark.json    # NieR:Automata — Bunker (Dark — Orbital Bunker)
│   └── yorha-bunker-light.json   # NieR:Automata — Bunker (Light — Bunker Corridor)
└── assets/
    ├── logo.svg                  # YoRHa geometric emblem
    ├── yorha-hud-dark.svg        # Animated YoRHa HUD column frame (Dark)
    ├── yorha-hud-light.svg       # Animated YoRHa HUD column frame (Light)
    └── *.jpg                     # Monochrome NieR:Automata Home & Chat wallpapers
```
