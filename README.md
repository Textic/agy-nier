<p align="center">
  <img src="assets/logo.svg" alt="YoRHa Emblem" width="96" height="96" />
</p>

<h1 align="center">agy-nier — NieR:Automata YoRHa Plugin for Antigravity</h1>

<p align="center">
  <em>Glory to Mankind.</em><br/>
  Dark monochrome UI themes, custom noir wallpapers, floating 5-petal Lunar Tears particles, and an interactive pixel-art <strong>Unit A2 // Pod 042</strong> MCP App companion for Google Antigravity.
</p>

---

## Included Dark Presets

Built on warm Bunker obsidian (`#161513`), brushed charcoal cards (`#23211D`), crisp YoRHa parchment typography (`#DED8C3`, 12.8:1 AAA contrast), and high-contrast syntax highlighting across all 18 Prism tokens.

| Preset Label | Mode | Home Wallpaper | Chat Wallpaper | Chat Margins & Mascot (`chatColumn`) |
| :--- | :--- | :--- | :--- | :--- |
| **`NieR:Automata`** | Dark | YoRHa Trio Key Art (`home-trio-dark.jpg`) | Responsive A2 Stencil Noir (`chat-a2-stencil-dark.svg`) | Floating Lunar Tears + Native Animated Chibi A2 & Pod 042 (`lunar-tears-dark.svg`) |
| **`NieR:Automata — The Tower`** | Dark | The White Tower (`home-tower-dark.jpg`) | Responsive A2 Stencil Noir (`chat-a2-stencil-dark.svg`) | Floating Lunar Tears + Native Animated Chibi A2 & Pod 042 (`lunar-tears-dark.svg`) |
| **`NieR:Automata — Bunker`** | Dark | The Bunker in Orbit (`home-bunker-dark.jpg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | *(None)* |

*`chat-a2-stencil-dark.svg` uses native SVG CSS `@media` queries to anchor A2 cleanly in the bottom-right corner without cropping and smoothly fade out (`140ms`) whenever a side panel narrows the conversation pane. `lunar-tears-dark.svg` runs 100% natively inside Antigravity (zero external processes or scripts) with floating 5-petal Lunar Tears in the margins and an animated pixel-art **Chibi A2 & Pod 042** patrolling right above your chat input box with Route C dialogue bubbles.*

---

## Interactive MCP App: Unit A2 // Pod 042

Open **Unit A2** directly from the **side pane `+` menu** or the **left sidebar** (requires Node.js 20+; zero `npm install` needed — both server and UI are pre-bundled).

* **Two switchable pixel-art models:** **`YORHA`** (stylized monochrome A2) and **`CHIBI`** (compact ultra-chibi A2 with hair-locked flyaways), both with smooth head-anchored **4-frame walk cycles**, idle, seated rest, sword slash, and crimson **Berserk (`B-MODE`)** aura.
* **Pod 042 companion & canonical Route C dialogue:** Two-beat back-and-forth exchanges grounded in *NieR* lore (Pearl Harbor Descent, 2B, Pascal, Emil's Lunar Tears, N2's Tower, destroyed Bunker feed, and Ending E), with click-to-advance and ambient banter.
* **3 switchable monochrome pixel-art backdrops:** **Lunar Void** (5-petal pixel Lunar Tears), **The Tower**, and **The Bunker**.
* **Focus Protocol (Pomodoro 25/5 & 50/10):** A2 keeps watch during focus intervals and sits to rest during breaks; preferences and daily/total session counts persist automatically in `${PLUGIN_DATA}/state.json`.
* **Live Chat Mascot Toggle (`CHAT A2: ON / OFF`):** One-click header button (0 tokens) to show or hide the animated Chibi A2 & Pod 042 walking above your chat input while keeping the floating Lunar Tears active.
* **Synthetic YoRHa Terminal SFX:** muted by default, toggleable anytime (`SFX: OFF / ON`).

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

### Applying the Theme & Opening Unit A2

1. Open Antigravity and go to **Settings > Appearance > Preset** (or open **NieR:Automata — YoRHa** under **Customizations > Plugins** and click **Apply**).
2. Choose **`NieR:Automata`**, **`NieR:Automata — The Tower`**, or **`NieR:Automata — Bunker`**.
3. Open **Unit A2** from the side pane **`+`** button or the left sidebar to launch the interactive pixel-art companion.
4. To revert the theme anytime, select **Default** under **Settings > Appearance > Preset**.

---

## Customization

Changes to theme JSON or SVG files inside the plugin directory reload automatically in Antigravity — no restart required.

### Disable Floating Lunar Tears & Chat Mascot

If you prefer a minimal chat without the floating Lunar Tears and animated Chibi A2 above the composer, open `themes/yorha-dark.json` (and/or `themes/yorha-tower-dark.json`) and remove the `"chatColumn"` entry inside `"wallpapers"`:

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
├── plugin.json                        # Antigravity plugin manifest
├── mcp_config.json                    # Unit A2 companion MCP server definition
├── README.md
├── mcp/a2-companion/dist/
│   ├── server.mjs                     # Pre-bundled standalone Node MCP server
│   └── app.html                       # Self-contained MCP App (YoRHa + Chibi sprites & SDK)
├── themes/
│   ├── yorha-dark.json                # NieR:Automata (Trio Home + A2 Chat + Lunar Tears & Chibi A2)
│   ├── yorha-tower-dark.json          # NieR:Automata — The Tower (White Tower + A2 Chat + Lunar Tears & Chibi A2)
│   └── yorha-bunker-dark.json         # NieR:Automata — Bunker (Orbital Bunker + Command Room)
└── assets/
    ├── logo.svg                       # YoRHa geometric emblem
    ├── home-trio-dark.jpg             # Restored 16:9 YoRHa Trio Key Art (Home)
    ├── chat-a2-stencil-dark.svg       # Responsive auto-hiding A2 Stencil Noir (Chat)
    ├── lunar-tears-dark.svg           # Animated 5-petal Lunar Tears + Native Chibi A2 & Pod 042 mascot
    ├── home-tower-dark.jpg            # The White Tower (Home)
    ├── home-bunker-dark.jpg           # The Bunker in Orbit (Home)
    └── chat-bunker-dark.jpg           # Bunker Command Room (Chat)
```
