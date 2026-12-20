<p align="center">
  <img src="assets/logo.svg" alt="YoRHa Emblem" width="96" height="96" />
</p>

<h1 align="center">agy-nier — NieR:Automata YoRHa Plugin for Antigravity</h1>

<p align="center">
  <em>Glory to Mankind.</em><br/>
  Dark monochrome UI themes, custom noir wallpapers, syntax palettes, and an animated YoRHa HUD overlay for Google Antigravity.
</p>

---

## Included Dark Presets

Built on warm Bunker obsidian (`#161513`), brushed charcoal cards (`#23211D`), crisp YoRHa parchment typography (`#DED8C3`, 12.8:1 AAA contrast), and high-contrast syntax highlighting across all 18 Prism tokens.

| Preset Label | Mode | Home Wallpaper | Chat Wallpaper | Chat Column Overlay |
| :--- | :--- | :--- | :--- | :--- |
| **`NieR:Automata`** | Dark | The White Tower (`home-tower-dark.jpg`) | A2 Stencil Noir (`chat-a2-stencil-dark.jpg`) | Animated YoRHa HUD (`yorha-hud-dark.svg`) |
| **`NieR:Automata — Bunker`** | Dark | The Bunker in Orbit (`home-bunker-dark.jpg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | Animated YoRHa HUD (`yorha-hud-dark.svg`) |

---

## Visual Previews

### `NieR:Automata` (Main Preset)

| Dark Home — The White Tower | Dark Chat — A2 Stencil Noir |
| :---: | :---: |
| ![The White Tower](assets/home-tower-dark.jpg) | ![A2 Stencil Noir](assets/chat-a2-stencil-dark.jpg) |

### `NieR:Automata — Bunker`

| Dark Home — The Bunker | Dark Chat — Bunker Command Room |
| :---: | :---: |
| ![The Bunker](assets/home-bunker-dark.jpg) | ![Bunker Command Room](assets/chat-bunker-dark.jpg) |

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
2. Choose **`NieR:Automata`** (or **`NieR:Automata — Bunker`**).
3. Open **New chat** (Home) or any conversation to see the wallpapers and animated YoRHa HUD frame.
4. To revert anytime, select **Default** under **Settings > Appearance > Preset**.

---

## Repository Structure

```text
agy-nier/
├── plugin.json                    # Antigravity plugin manifest
├── README.md
├── themes/
│   ├── yorha-dark.json            # NieR:Automata (White Tower + A2 Stencil Chat)
│   └── yorha-bunker-dark.json     # NieR:Automata — Bunker (Orbital Bunker + Command Room)
└── assets/
    ├── logo.svg                   # YoRHa geometric emblem
    ├── yorha-hud-dark.svg         # Animated YoRHa HUD column frame (Dark)
    ├── home-tower-dark.jpg        # The White Tower (Home)
    ├── chat-a2-stencil-dark.jpg   # A2 Stencil Noir (Chat)
    ├── home-bunker-dark.jpg       # The Bunker in Orbit (Home)
    └── chat-bunker-dark.jpg       # Bunker Command Room (Chat)
```
