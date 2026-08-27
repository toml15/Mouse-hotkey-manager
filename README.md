# 🖱️ Hotkey & Mouse Action Manager

[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-blue.svg)](https://microsoft.com/windows)
[![Language](https://img.shields.io/badge/Language-C%23%20%2F%20.NET-brightgreen.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-orange.svg)](LICENSE)
[![Autostart](https://img.shields.io/badge/Autostart-Supported-success.svg)]()
[![Zero Dependency](https://img.shields.io/badge/Dependencies-Zero%20(Native%20Win32)-purple.svg)]()

> **Ein leichtgewichtiger, nativer Windows-Manager, um jede Maustaste mit beliebigen Tastatur-Kombinationen und über 30 System-, Medien-, Maus- und Bearbeitungs-Aktionen zu belegen.**

---

## 📑 Inhaltsverzeichnis

- [✨ Highlights & Funktionen](#-highlights--funktionen)
- [🎯 Unterstützte Aktionen](#-unterstützte-aktionen)
- [🚀 Installation & Schnellstart](#-installation--schnellstart)
- [📖 Schritt-für-Schritt Anleitung (Tutorial)](#-schritt-für-schritt-anleitung-tutorial)
  - [1. Overlay öffnen](#1-overlay-öffnen)
  - [2. Maustaste auswählen & aktivieren](#2-maustaste-auswählen--aktivieren)
  - [3. Tastenkombination festlegen](#3-tastenkombination-festlegen)
  - [4. Aktion zuweisen & testen](#4-aktion-zuweisen--testen)
  - [5. Speichern](#5-speichern)
- [🛠️ Architektur & Funktionsweise](#️-architektur--funktionsweise)
- [📁 Dateistruktur & Speicherorte](#-dateistruktur--speicherorte)
- [🔧 Selbst kompilieren](#-selbst-kompilieren)
- [❓ Häufige Fragen (FAQ) & Problembehebung](#-häufige-fragen-faq--problembehebung)

---

## ✨ Highlights & Funktionen

- **⚡ Unabhängige Multi-Tasten-Profile:** Konfiguriere **alle 5 Maustasten gleichzeitig** mit völlig unterschiedlichen Tastenkombinationen und Aktionen:
  - `Maustaste 4` (Seitentaste 1 / Zurück)
  - `Maustaste 5` (Seitentaste 2 / Vorwärts)
  - `Mittelklick` (Mausrad-Klick)
  - `Rechtsklick`
  - `Linksklick`
- **⌨️ Gesamte Tastatur unterstützt:** 
  - Standard-Modifikatoren: `ALT`, `STRG`, `SHIFT`, `WIN` (beliebig kombinierbar)
  - **Jede Taste der Tastatur:** Buchstaben `A–Z`, Ziffern `0–9`, Funktionstasten `F1–F12`, Sondertasten (`Space`, `Enter`, `Tab`, `Esc`, `Entf`, Pfeiltasten etc.), Nummernblock und deutsche Sonderzeichen (`Ä`, `Ö`, `Ü`, `ß`).
- **🛡️ 100% Klick-Unterdrückung (Zwei-Phasen-Blocker):**
  - Fängt sowohl den Mausklick (`DOWN`) als auch das Loslassen (`UP`) sauber ab, sodass Standardfunktionen (wie ungewolltes Vor-/Zurückblättern im Browser) niemals ungewollt auslösen.
- **🚀 Moderne Win32 SendInput-Engine:**
  - Gibt physisch gehaltene Modifikatoren im Bruchteil einer Millisekunde frei, um Tastenkonflikte (wie `Alt + Strg + Z`) zu verhindern.
- **💬 Visuelles OSD-Overlay (Toast-HUD):**
  - Zeigt beim Auslösen einer Aktion eine elegante, nicht störende Benachrichtigung am unteren Bildschirmrand an.
- **📋 Live-Diagnose & Echtzeit-Log:**
  - Integriertes Diagnosefeld im Overlay zeigt in Echtzeit erkannte Klicks, unterdrückte Tasten und ausgeführte Befehle.
- **🔄 Windows Autostart:**
  - Startet auf Wunsch unbemerkt im Hintergrund mit Windows (im Infobereich / System Tray).
- **🪶 Extrem ressourcenschonend:**
  - 0% CPU-Last im Leerlauf, minimaler RAM-Verbrauch (< 15 MB), keine externen Abhängigkeiten oder Framework-Installationen nötig.

---

## 🎯 Unterstützte Aktionen

| Kategorie | Verfügbare Aktionen |
| :--- | :--- |
| **🎵 Mediensteuerung** | • `Wiedergabe / Pause` (Play/Pause)<br>• `Stopp`<br>• `Nächster Titel` / `Vorheriger Titel`<br>• `Lautstärke höher` / `Lautstärke niedriger`<br>• `Lautstärke stumm schalten` (Mute) |
| **✂️ Bearbeiten & Clipboard** | • `Kopieren (Strg + C)`<br>• `Ausschneiden (Strg + X)`<br>• `Einfügen (Strg + V)`<br>• `Rückgängig (Strg + Z)`<br>• `Wiederholen (Strg + Y)`<br>• `Alles auswählen (Strg + A)`<br>• `Suchen (Strg + F)`<br>• `Speichern (Strg + S)` |
| **🖱️ Maus-Aktionen** | • `Doppelklick`<br>• `Mittelklick`<br>• `Sekundäre Klickfunktion (Rechtsklick)`<br>• `Nach oben / unten scrollen` (240 Delta)<br>• `Nach links / rechts scrollen`<br>• `Browser Zurück / Vorwärts` |
| **🖥️ Windows & Navigation** | • `Screenshot (Snipping Tool)`<br>• `Desktop anzeigen (Win + D)`<br>• `Task-Ansicht (Win + Tab)`<br>• `Fenster wechseln (Alt + Tab)`<br>• `Tab schließen (Strg + W)` / `Neuer Tab (Strg + T)`<br>• `Fenster schließen (Alt + F4)`<br>• `Seite neu laden (F5)`<br>• `PC sperren (Win + L)`<br>• `Windows Explorer öffnen`<br>• `Windows Einstellungen öffnen` |
| **🚀 Start-App** | • Startet eine beliebige `.exe`, Batchdatei (`.bat`) oder Verknüpfung (`.lnk`) über den integrierten Dateibrowser. |

---

## 🚀 Installation & Schnellstart

### Automatische Installation (Empfohlen)

1. Repository herunterladen oder klonen.
2. Rechtsklick auf **`install.ps1`** ➔ **Mit PowerShell ausführen** (oder im Terminal ausführen):
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\install.ps1
   ```
3. Das Programm wird nach `%APPDATA%\MediaPauseAlt\` kopiert, in den Windows-Autostart eingetragen und startet sofort mit geöffnetem Einstellungs-Overlay.

---

## 📖 Schritt-für-Schritt Anleitung (Tutorial)

### 1. Overlay öffnen
- Nach dem Start findest du das Programmsymbol im Windows-Infobereich (System Tray neben der Uhr).
- **Öffnen:** Klicke mit der linken oder rechten Maustaste auf das Icon und wähle **`⚙️ Tasten-Overlay & Einstellungen öffnen...`** (oder Doppelklick auf das Icon).

---

### 2. Maustaste auswählen & aktivieren
Ganz oben findest du die Reiter für die 5 Maustasten:

```
[ Maus 4 (Zurück) ]  [ Maus 5 (Vor) ]  [ Mittelklick ]  [ Rechtsklick ]  [ Linksklick ]
```

1. Klicke auf den Reiter der Maustaste, die du belegen möchtest (z. B. `Maus 4`).
2. Setze den Haken bei **`⚡ Hotkey für diese Maustaste aktivieren`**.

---

### 3. Tastenkombination festlegen
Wähle, welche Tasten auf der Tastatur gedrückt gehalten werden müssen, damit die Maustaste die Aktion auslöst:
- **Standard-Modifikatoren:** Wähle z. B. `ALT`, `STRG`, `SHIFT` oder `WIN`.
- **Zusätzliche Taste:** Wähle aus dem Dropdown-Menü `⌨️ + Beliebige Taste vom gesamten Keyboard` jede gewünschte Taste (z. B. `Taste 'W'`, `Leertaste`, `F5` etc.).

> **Beispiel:** Hake `ALT` an ➔ Die Aktion wird ausgelöst, sobald du `ALT` gedrückt hältst und `Maustaste 4` drückst.

---

### 4. Aktion zuweisen
- Wähle im Dropdown **`Auszuführende Aktion`** deinen gewünschten Befehl (z. B. `🎵 Wiedergabe / Pause`, `📸 Screenshot`, `📋 Kopieren` etc.).
- Wenn du **`🚀 Start-App`** wählst, erscheint ein Pfad-Feld mit dem Button **`📁 Durchsuchen`**, über den du dein Programm auswählen kannst.

---

### 5. Speichern
- Klicke unten auf **`💾 Alle Hotkeys speichern & anwenden`**.
- Der Button bestätigt die Speicherung mit **`✅ Alle Hotkeys erfolgreich gespeichert!`** und das Fenster bleibt geöffnet, damit du weitere Tasten konfigurieren oder die Funktion direkt ausprobieren kannst.
- In der oberen Box **`📌 AKTIV BELEGTE MAUSTASTEN`** siehst du sofort alle deine aktiven Belegungen.

---

## 🛠️ Architektur & Funktionsweise

```mermaid
flowchart TD
    A[Benutzer drückt Taste/Maus] --> B[Low-Level Hook: WH_MOUSE_LL]
    B --> C{Taste & Modifikatoren aktiv?}
    C -- Nein --> D[CallNextHookEx: Normaler Mausklick]
    C -- Ja --> E[Zwei-Phasen-Blocker: DOWN + UP konsumieren]
    E --> F[Async ThreadPool Worker]
    F --> G[Physische Modifikatoren freigeben]
    F --> H[Windows Alt-Menü Modus zurücksetzen]
    F --> I[Win32 SendInput mit Hardware-Scancodes]
    F --> J[OSD Toast HUD anzeigen]
    F --> K[Async Live-Log schreiben]
```

1. **`WH_MOUSE_LL` Low-Level Hook:**
   - Arbeitet sub-millisekundenschnell (< 0,05 ms) im RAM ohne blockierende Dateioperationen, um Windows-Hook-Timeouts vollständig auszuschließen.
2. **Modifier State Decoupling:**
   - Vor der Injektion von Tastaturkombinationen (wie `Strg + Z` oder `Win + Shift + S`) werden alle physisch gedrückten Tasten (`VK_LMENU`, `VK_RMENU`, `VK_LCONTROL` etc.) sauber neutralisiert.
3. **Watchdog-Dienst:**
   - Ein integrierter Timer überwacht die Hook-Integrität und stellt die Verbindung bei Systemereignissen automatisch wieder her.

---

## 📁 Dateistruktur & Speicherorte

- **Quellcode & Projekt:** `MediaPauseAlt.cs`
- **Kompilierte Binärdatei:** `MediaPauseAlt.exe`
- **Konfigurationsdatei:** `%APPDATA%\MediaPauseAlt\settings.ini`
- **Live-Aktionsprotokoll:** `%APPDATA%\MediaPauseAlt\actions.log`
- **Autostart-Registrierung:** `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\MediaPauseAlt`

---

## 🔧 Selbst kompilieren

Das Projekt benötigt **kein schweres Visual Studio**. Es kann direkt mit dem im Windows-System integrierten Microsoft .NET C#-Compiler (`csc.exe`) gebaut werden:

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /out:MediaPauseAlt.exe MediaPauseAlt.cs
```

---

## ❓ Häufige Fragen (FAQ) & Problembehebung

#### Funktioniert die App auch in Spielen und Vollbildanwendungen?
Ja. Der Low-Level Mouse Hook arbeitet global über das gesamte Windows-Betriebssystem.

#### Wie kann ich eine Maustaste wieder auf Standard zurücksetzen?
Wähle den Reiter der entsprechenden Maustaste aus und entferne den Haken bei `⚡ Hotkey für diese Maustaste aktivieren`. Klicke anschließend auf `💾 Alle Hotkeys speichern & anwenden`.

#### Warum löst meine Seitentaste im Browser nicht mehr "Zurück" aus?
Wenn die Taste mit einem Hotkey belegt und `Original-Mausklick vollständig unterdrücken` aktiviert ist, wird die Browser-Navigation abgefangen, wenn die Tastenkombination gedrückt wird. Lässt du die Tastaturtasten los, verhält sich die Maustaste wieder ganz normal.

---

## 📄 Lizenz

Dieses Projekt steht unter der [MIT-Lizenz](LICENSE). Frei verwendbar, anpassbar und erweiterbar.
