<div align="center">

# 🖱️ Mouse-hotkey-manager
### Fast, Native & Lightweight Mouse Button & Keyboard Hotkey Remapper for Windows

[![Windows Support](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://microsoft.com/windows)
[![C# / .NET](https://img.shields.io/badge/C%23-.NET%20Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-F59E0B?style=for-the-badge)](LICENSE)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-Zero%20(Native%20Win32)-10B981?style=for-the-badge)]()
[![Memory Footprint](https://img.shields.io/badge/RAM-%3C%2015MB-blueviolet?style=for-the-badge)]()

**Ditch the heavy, bloated proprietary mouse software.**  
A standalone, ultra-low-latency Windows utility that lets you bind **any keyboard combination** with **any mouse button** to trigger over 30+ productivity, media, clipboard, navigation, and system actions.

[Quick Start](#-quick-start) • [Features](#-key-features) • [Supported Actions](#-supported-actions) • [Tutorial](#-step-by-step-tutorial) • [Why This Tool?](#-why-choose-mouse-hotkey-manager) • [Architecture](#-how-it-works-under-the-hood)

</div>

---

## ⚡ Why Choose Mouse-hotkey-manager?

| Feature | ❌ Heavy OEM Software (G HUB / Synapse / iCUE) | ✅ Mouse-hotkey-manager |
| :--- | :---: | :---: |
| **RAM Consumption** | ~300 MB – 800 MB | **< 15 MB** |
| **Background Processes** | 5 – 12 telemetry & update services | **1 Single Lightweight Thread** |
| **Account / Login Required** | Yes (Cloud requirement) | **No (100% Offline & Private)** |
| **Any Keyboard Key Modifier** | Often limited to Ctrl/Alt/Shift | **Entire keyboard supported (A-Z, 0-9, F1-F12, Space, etc.)** |
| **Two-Phase Click Suppression** | Often leaks browser back/forward | **100% Block on both DOWN & UP events** |
| **Installation** | ~500 MB installer | **Single 50KB executable (Zero Dependencies)** |

---

## ✨ Key Features

- 🎯 **Simultaneous Multi-Button Profiles:** Configure independent hotkeys & actions for all 5 mouse buttons at the same time:
  - **Mouse Button 4** *(Back / Side Button 1)*
  - **Mouse Button 5** *(Forward / Side Button 2)*
  - **Middle Click** *(Scroll Wheel Click)*
  - **Right Click**
  - **Left Click**
- ⌨️ **Full Keyboard Key Support:**
  - Standard modifiers: `ALT`, `CTRL`, `SHIFT`, `WIN` (combine as you like).
  - Any single keyboard key: `A–Z`, `0–9`, `F1–F12`, `Space`, `Enter`, `Tab`, `Esc`, `Delete`, `Arrows`, `Numpad`, and localized OEM keys (`Ä`, `Ö`, `Ü`, `ß`, etc.).
- 🛡️ **Two-Phase Clean Click Suppression:**
  - Intercepts and consumes both the button press (`DOWN`) and button release (`UP`), completely preventing unwanted default browser history navigation or context menus.
- 🚀 **Native Win32 `SendInput` Engine:**
  - Automatically releases physical modifier states before injecting target commands, preventing modifier collisions (e.g. converting `Alt + Mouse4` cleanly into `Ctrl + Z` without stray `Alt`).
- 💬 **Non-Intrusive Toast OSD:**
  - Displays a clean visual heads-up display (Toast HUD) above your taskbar whenever an action triggers.
- 📋 **Real-Time Live Diagnostics:**
  - Built-in live logging console shows real-time hook triggers, suppression events, and executed commands.
- 🔄 **One-Click Windows Autostart:**
  - Runs silently in your System Tray and starts automatically with Windows.

---

## 🎯 Supported Actions

Over 30+ native actions ready out-of-the-box:

```
├── 🎵 Media Control
│   ├── Play / Pause
│   ├── Stop
│   ├── Next Track / Previous Track
│   └── Volume Up / Volume Down / Mute
│
├── ✂️ Editing & Clipboard
│   ├── Copy (Ctrl + C) / Cut (Ctrl + X) / Paste (Ctrl + V)
│   ├── Undo (Ctrl + Z) / Redo (Ctrl + Y)
│   ├── Select All (Ctrl + A) / Find (Ctrl + F)
│   └── Save File (Ctrl + S)
│
├── 🖱️ Mouse & Scrolling
│   ├── Double Click / Middle Click / Right Click
│   ├── Scroll Up / Scroll Down (Smooth 240 delta)
│   ├── Scroll Left / Scroll Right (Horizontal)
│   └── Browser Back / Browser Forward
│
├── 🖥️ Windows & Navigation
│   ├── Instant Screenshot (Snipping Tool)
│   ├── Show Desktop (Win + D)
│   ├── Task View (Win + Tab) / Switch Windows (Alt + Tab)
│   ├── Close Tab (Ctrl + W) / New Tab (Ctrl + T)
│   ├── Close Window (Alt + F4) / Refresh (F5)
│   ├── Lock Workstation (Win + L)
│   └── Open File Explorer / Open Windows Settings
│
└── 🚀 Custom App Launcher
    └── Launch any .exe, .bat script, or shortcut (.lnk) via file picker
```

---

## 🚀 Quick Start

### Option 1: Automatic Installer (Recommended)

1. Clone or download this repository.
2. Right-click **`install.ps1`** ➔ **Run with PowerShell** (or run from terminal):
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\install.ps1
   ```
3. The executable installs cleanly to `%APPDATA%\MouseHotkeyManager\`, registers Windows Autostart, and immediately launches the configuration overlay.

### Option 2: Standalone Portable Run

Double-click `MouseHotkeyManager.exe` to run portably with zero installation.

---

## 📖 Step-by-Step Tutorial

### 1. Open the Overlay
- Click or double-click the **System Tray icon** near the Windows clock.
- Select **`⚙️ Open Overlay & Settings...`**.

### 2. Select a Mouse Button
At the top of the interface, switch between the 5 mouse button tabs:
```
[ Mouse 4 (Back) ]  [ Mouse 5 (Forward) ]  [ Middle Click ]  [ Right Click ]  [ Left Click ]
```

### 3. Enable & Choose Your Hotkey
- Check **`⚡ Enable Hotkey for this button`**.
- Select your modifier keys: `ALT`, `CTRL`, `SHIFT`, or `WIN`.
- *(Optional)* Pick any specific key from the **`⌨️ + Custom Keyboard Key`** dropdown (e.g. `Key 'W'`, `Space`, `F5`).

### 4. Assign an Action
- Pick your desired action from the dropdown (e.g., `🎵 Play / Pause`, `📸 Screenshot`, `📋 Copy`, `🔼 Scroll Down`).
- If you select **`🚀 Start-App`**, browse to your favorite `.exe` or game launcher.

### 5. Save & Apply
- Click **`💾 Save & Apply All Hotkeys`**.
- The overlay confirms with **`✅ Successfully Saved!`** and stays open so you can test immediately or map remaining buttons.
- The **`📌 ACTIVE MOUSE BUTTON ASSIGNMENTS`** card at the top instantly updates to reflect all active profiles.

---

## 🛠️ How It Works Under The Hood

```mermaid
flowchart TD
    User([User presses Keyboard + Mouse Button]) --> Hook[Low-Level Hook: WH_MOUSE_LL]
    Hook --> Check{Matches Active Profile?}
    Check -- No --> Passthrough[CallNextHookEx: Normal Mouse Event]
    Check -- Yes --> Suppress[Two-Phase Block: Consume DOWN + UP]
    Suppress --> Worker[Async ThreadPool Worker]
    Worker --> ModRelease[Neutralize Physical Modifiers VK_LMENU/LCTRL]
    Worker --> ClearMenu[Dismiss Windows Alt Menu State]
    Worker --> SendInput[Win32 SendInput Batch with Scan Codes]
    Worker --> OSD[Show Floating Toast OSD]
    Worker --> Log[Async In-Memory Live Log]
```

1. **Sub-Millisecond Low-Level Hook:** The hook executes pure in-memory bitwise evaluations in under `0.05ms`, preventing Windows `LowLevelHooksTimeout` disconnects.
2. **Modifier State Decoupling:** When you hold `Alt` and click `Mouse 4` for `Undo`, the engine releases physical modifier states (`VK_LMENU`, `VK_RMENU`) before dispatching `Ctrl + Z`.
3. **Internal Watchdog:** A background watchdog timer verifies hook health and transparently re-engages if Windows resets display stations or returns from sleep.

---

## 🔧 Building from Source

No Visual Studio installation required! You can compile directly using the built-in Microsoft .NET Framework C# compiler:

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /out:MouseHotkeyManager.exe MouseHotkeyManager.cs
```

---

## 📁 File Locations

- **Executable:** `%APPDATA%\MouseHotkeyManager\MouseHotkeyManager.exe`
- **Configuration INI:** `%APPDATA%\MouseHotkeyManager\settings.ini`
- **Real-Time Actions Log:** `%APPDATA%\MouseHotkeyManager\actions.log`
- **Autostart Registry Key:** `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MouseHotkeyManager`

---

## ❓ FAQ

<details>
<summary><b>Does this work inside full-screen games and applications?</b></summary>
Yes! The Win32 low-level mouse hook operates globally across all full-screen games, media players, web browsers, and desktop software.
</details>

<details>
<summary><b>Will my mouse buttons still work normally when no modifier is pressed?</b></summary>
Yes. If you map <code>Alt + Mouse 4</code> to Play/Pause, clicking <code>Mouse 4</code> alone will still perform standard browser back navigation.
</details>

<details>
<summary><b>How do I reset a button to default?</b></summary>
Open the overlay, select the button tab, uncheck <code>⚡ Enable Hotkey for this button</code>, and click <b>Save & Apply</b>.
</details>

---

## 📄 License

This project is licensed under the [MIT License](LICENSE) - feel free to use, modify, and distribute for personal and commercial projects.

<div align="center">

**⭐ Star this repo if you find it helpful!**

</div>
