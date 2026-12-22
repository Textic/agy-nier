<p align="center">
  <img src="assets/logo.svg" alt="YoRHa Emblem" width="96" height="96" />
</p>

<h1 align="center">agy-nier — NieR:Automata YoRHa Plugin for Antigravity</h1>

<p align="center">
  <em>Glory to Mankind.</em><br/>
  Dark monochrome UI themes with native animated SVG wallpapers, live-synced YoRHa HUD &amp; composer aura, floating 5-petal Lunar Tears, and an interactive pixel-art <strong>NieR Companion</strong> MCP App (<strong>A2</strong>, <strong>2B</strong>, <strong>Kainé + Grimoire Weiss</strong>, and <strong>Devola &amp; Popola</strong>) for Google Antigravity.
</p>

---

## Included Dark Presets

Built on warm Bunker obsidian (`#161513`), brushed charcoal cards (`#23211D`), crisp YoRHa parchment typography (`#DED8C3`, 12.8:1 AAA contrast), and high-contrast syntax highlighting across all 18 Prism tokens.

| Preset Label | Mode | Animated Home Wallpaper | Chat Wallpaper | Chat Margins, HUD & Mascot (`chatColumn`) |
| :--- | :--- | :--- | :--- | :--- |
| **`NieR:Automata`** | Dark | Animated YoRHa Trio (`home-trio-dark.svg`) | Responsive A2 Stencil Noir + Tactical Arcs (`chat-a2-stencil-dark.svg`) | Live-Synced Top-Right YoRHa HUD Emblem + Breathing Composer Aura + Floating Lunar Tears + Animated NieR Chat Mascot (`lunar-tears-dark.svg`) |
| **`NieR:Automata — The Tower`** | Dark | Animated White Tower (`home-tower-dark.svg`) | Responsive A2 Stencil Noir + Tactical Arcs (`chat-a2-stencil-dark.svg`) | Live-Synced Top-Right YoRHa HUD Emblem + Breathing Composer Aura + Floating Lunar Tears + Animated NieR Chat Mascot (`lunar-tears-dark.svg`) |
| **`NieR:Automata — Bunker`** | Dark | Animated Orbital Bunker (`home-bunker-dark.svg`) | Bunker Command Room (`chat-bunker-dark.jpg`) | *(None)* |

*All three Home wallpapers (`home-trio-dark.svg`, `home-tower-dark.svg`, `home-bunker-dark.svg`) pair 1080p key art with native CSS SVG animations (viewport-pinned top-left YoRHa HUD badge, floating Lunar Tears & rising glass diamonds, White Tower light streaks, and orbiting Bunker beacons — all `< 512 KiB`, zero external scripts). `chat-a2-stencil-dark.svg` adds subtle pulsing YoRHa orbital arcs and corner geometry behind A2, who stays cleanly anchored in the bottom-right corner and smoothly fades out (`140ms`) whenever a side panel narrows the conversation pane. `lunar-tears-dark.svg` renders 100% natively inside Antigravity with a live-synced top-right YoRHa reticle HUD (`UNIT // A2`, `2B`, `KAINÉ`, `TWINS`), a soft breathing parchment glow + multi-depth rising diamonds behind the composer, floating 5-petal Lunar Tears in the margins, and your active **NieR** character + companion patrolling right above your chat input box.*

---

## Interactive MCP App: NieR Companion (`v3.4.1`)

Open **NieR** directly from the **side pane `+` menu** or the **left sidebar** (requires Node.js 20+; zero `npm install` needed — both server and UI are pre-bundled).

### Playable Roster & Dynamic Outfits

| Unit | Companion | Selectable Outfits | Models |
| :--- | :--- | :--- | :--- |
| **`A2`** | **Pod 042** | `ORIGINAL` · `SHORT HAIR` · `SELF-DESTRUCT` | `YORHA` & `CHIBI` |
| **`2B`** | **Pod 042** | `YORHA` · `NO VISOR` · `SELF-DESTRUCT` | `YORHA` & `CHIBI` |
| **`KAINÉ`** | **Grimoire Weiss** *(animated open/closed)* | `REPLICANT` · `YORHA` | `YORHA` & `CHIBI` |
| **`DEVOLA & POPOLA`** | **Popola** *(walks, sits & casts beside Devola)* | `AUTOMATA` · `REPLICANT` | `YORHA` & `CHIBI` |

* **Full-body YoRHa walks, authentic NieR palettes & canonical A2 B-Mode:** All 12 **`YORHA`** (tall stylized) outfits feature full-body 4-frame hip/thigh/arm walk cycles, while all 12 **`CHIBI`** outfits feature hair-locked 4-frame walks — preserving authentic muted *NieR* accents (warm pale android skin across A2 & 2B, Kainé's pale celeste slip dress & spiked twin blades, Devola & Popola's distinct crimson/auburn hairstyles & cool blue-gray Replicant eyes, and A2-exclusive **Berserk (`B-MODE`)**).
* **Live Chat Mascot Sync (`CHAT: ON / OFF`):** Choosing any unit, outfit, or model (`YORHA` / `CHIBI`) inside **NieR** instantly hot-swaps the animated mascot patrolling right above your Antigravity chat composer (0 extra tokens, 100% native SVG, no restart needed).
* **Canonical *NieR:Automata* & *NieR Replicant* banter:** Two-beat exchanges tailored to each unit, outfit, and backdrop (click the dialogue bar to advance).
* **3 monochrome pixel-art backdrops:** **Lunar Void**, **The Tower**, and **The Bunker**.
* **Focus Protocol (Pomodoro 25/5 & 50/10):** Your active unit keeps watch during focus intervals and sits to rest during breaks; preferences and session counts persist automatically in `${PLUGIN_DATA}/state.json`.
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

### Applying the Theme & Opening NieR

1. Open Antigravity and go to **Settings > Appearance > Preset** (or open **NieR:Automata — YoRHa** under **Customizations > Plugins** and click **Apply**).
2. Choose **`NieR:Automata`**, **`NieR:Automata — The Tower`**, or **`NieR:Automata — Bunker`**.
3. Open **NieR** from the side pane **`+`** button or the left sidebar to launch the interactive pixel-art companion.
4. To revert the theme anytime, select **Default** under **Settings > Appearance > Preset**.

---

## Customization

Changes to theme JSON or SVG files inside the plugin directory reload automatically in Antigravity — no restart required.

### Disable Floating Lunar Tears & Chat Mascot

If you prefer a minimal chat without the floating Lunar Tears and animated Chibi A2 above the composer, open `themes/yorha-dark.json` (and/or `themes/yorha-tower-dark.json`) and remove the `"chatColumn"` entry inside `"wallpapers"`:

```json
  "wallpapers": {
    "home": {
      "src": "assets/home-trio-dark.svg",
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
├── mcp_config.json                    # NieR companion MCP server definition
├── README.md
├── mcp/a2-companion/dist/
│   ├── server.mjs                     # Pre-bundled standalone Node MCP server (live chat SVG sync)
│   ├── app.html                       # Self-contained MCP App (all 4 units, outfits, YoRHa + Chibi & SDK)
│   └── roster_sprites.json            # 172 head-anchored pixel sprites for live chat SVG rendering
├── themes/
│   ├── yorha-dark.json                # NieR:Automata (Trio Home + A2 Chat + Lunar Tears & Chibi A2)
│   ├── yorha-tower-dark.json          # NieR:Automata — The Tower (White Tower + A2 Chat + Lunar Tears & Chibi A2)
│   └── yorha-bunker-dark.json         # NieR:Automata — Bunker (Orbital Bunker + Command Room)
└── assets/
    ├── logo.svg                       # YoRHa geometric emblem
    ├── home-trio-dark.svg             # Animated YoRHa Trio Home SVG (HUD + Lunar Tears + glints)
    ├── home-trio-dark.jpg             # Static 16:9 YoRHa Trio Key Art source
    ├── chat-a2-stencil-dark.svg       # Responsive auto-hiding A2 Stencil Noir + YoRHa tactical arcs (Chat)
    ├── lunar-tears-dark.svg           # Live-synced YoRHa HUD + composer aura + Lunar Tears + active mascot
    ├── home-tower-dark.svg            # Animated White Tower Home SVG (HUD + light streaks + glints)
    ├── home-tower-dark.jpg            # Static White Tower source
    ├── home-bunker-dark.svg           # Animated Orbital Bunker Home SVG (HUD + orbital beacons)
    ├── home-bunker-dark.jpg           # Static Orbital Bunker source
    └── chat-bunker-dark.jpg           # Bunker Command Room (Chat)
```
