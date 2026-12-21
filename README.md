<p align="center">
  <img src="assets/logo.svg" alt="YoRHa Emblem" width="96" height="96" />
</p>

<h1 align="center">agy-nier — NieR:Automata YoRHa Plugin for Antigravity</h1>

<p align="center">
  <em>Glory to Mankind.</em><br/>
  Dark monochrome UI themes, custom noir wallpapers, responsive auto-hiding A2 stencil chat backdrop, floating 5-petal Lunar Tears particles, and high-contrast syntax palettes for Google Antigravity.
</p>

---

## Included Dark Presets

Built on warm Bunker obsidian (`#161513`), brushed charcoal cards (`#23211D`), crisp YoRHa parchment typography (`#DED8C3`, 12.8:1 AAA contrast), and high-contrast syntax highlighting across all 18 Prism tokens.

| Preset Label | Mode | Home Wallpaper | Chat Wallpaper | Chat Margins (`chatColumn`) |
| :--- | :--- | :--- | :--- | :--- |
| **`NieR:Automata`** | Dark | YoRHa Trio Key Art (`home-trio-dark.jpg`) | Responsive A2 Stencil Noir (`chat-a2-stencil-dark.svg`) | Floating Lunar Tears (`lunar-tears-dark.svg`) |
| **`NieR:Automata — The Tower`** | Dark | The White Tower (`home-tower-dark.jpg`) | Responsive A2 Stencil Noir (`chat-a2-stencil-dark.svg`) | Floating Lunar Tears (`lunar-tears-dark.svg`) |
| **`NieR:Automata — Bunker`** | Dark | The Bunker in Orbit (`home-bunker-dark.jpg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | *(None)* |

*Note: `chat-a2-stencil-dark.svg` uses native SVG CSS `@media` queries to anchor A2 to the bottom-right corner without cropping and smoothly fade out (`140ms`) whenever a side panel narrows the conversation pane.*

---

## Visual Previews

### `NieR:Automata` (Main Preset)

| Dark Home — YoRHa Trio (2B, 9S & A2) | Dark Chat — Responsive A2 Stencil Noir |
| :---: | :---: |
| ![YoRHa Trio](assets/home-trio-dark.jpg) | ![A2 Stencil Noir](assets/chat-a2-stencil-dark.svg) |

### Alternate Dark Presets

| `NieR:Automata — The Tower` | `NieR:Automata — Bunker` |
| :---: | :---: |
| ![The White Tower](assets/home-tower-dark.jpg) | ![The Bunker](assets/home-bunker-dark.jpg) |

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
2. Choose **`NieR:Automata`**, **`NieR:Automata — The Tower`**, or **`NieR:Automata — Bunker`**.
3. Open **New chat** (Home) or any conversation to see the wallpapers and floating Lunar Tears.
4. To revert anytime, select **Default** under **Settings > Appearance > Preset**.

---

## Customization

Changes to theme JSON or SVG files inside the plugin directory reload automatically in Antigravity — no restart required.

### Disable Floating Lunar Tears Particles

If you prefer a completely minimal chat without the floating Lunar Tears in the outer margins, open `themes/yorha-dark.json` (and/or `themes/yorha-tower-dark.json`) and remove the `"chatColumn"` entry inside `"wallpapers"`:

```json
  "wallpapers": {
    "home": {
      "src": "assets/home-trio-dark.jpg",
      "rendering": "auto",
      "opacity": 1
    },
    "chat": {
      "src": "assets/chat-a2-stencil-dark.svg",
      "rendering": "auto",
      "opacity": 0.85
    }
  }
```

To turn them back on later, add `"chatColumn"` back:

```json
    "chatColumn": {
      "src": "assets/lunar-tears-dark.svg",
      "rendering": "auto",
      "opacity": 0.85
    }
```

### Tune Opacity or Animation Speed

* **Particle visibility:** change `"opacity"` on `wallpapers.chatColumn` (any value in `(0, 1]`, e.g., `0.45` for ultra-subtle or `1` for brighter flowers).
* **Float speed:** edit the `--dur` durations (e.g., `24s`–`34s`) inside `assets/lunar-tears-dark.svg`.
* **A2 fade threshold / speed:** edit the `@media (max-aspect-ratio: 142/100)` breakpoint or `140ms` / `180ms` animation timings inside `assets/chat-a2-stencil-dark.svg`.

---

## Repository Structure

```text
agy-nier/
├── plugin.json                    # Antigravity plugin manifest
├── README.md
├── themes/
│   ├── yorha-dark.json            # NieR:Automata (Trio Home + A2 Chat + Lunar Tears)
│   ├── yorha-tower-dark.json      # NieR:Automata — The Tower (White Tower + A2 Chat + Lunar Tears)
│   └── yorha-bunker-dark.json     # NieR:Automata — Bunker (Orbital Bunker + Command Room)
└── assets/
    ├── logo.svg                   # YoRHa geometric emblem
    ├── home-trio-dark.jpg         # Restored 16:9 YoRHa Trio Key Art (Home)
    ├── chat-a2-stencil-dark.svg   # Responsive auto-hiding A2 Stencil Noir (Chat)
    ├── lunar-tears-dark.svg       # Animated 5-petal Lunar Tears margin particles
    ├── home-tower-dark.jpg        # The White Tower (Home)
    ├── home-bunker-dark.jpg       # The Bunker in Orbit (Home)
    └── chat-bunker-dark.jpg       # Bunker Command Room (Chat)
```
