# PickLauncher

PickLauncher is a lightweight Windows launcher for quickly accessing applications, files, and folders.

It combines simplicity with persistence, allowing users to build a reusable personal launcher over time.

---

## Concept

PickLauncher is based on a hybrid workflow between manual selection and persistent storage:

Pick → Store → Launch

Unlike traditional launchers, PickLauncher does not require manual indexing or external configuration.

Instead, it builds a persistent local state as you use it.

---

## Key Features

- Load files and folders into a launcher list
- Persistent storage using local JSON (AppData)
- Grouping by source folder
- Fast search filtering
- Context menu actions (Open, Remove, Reveal in Explorer)
- Global hotkey (Ctrl + Space) to toggle window
- System tray integration
- Multi-select support (delete multiple items)
- Icon caching for better performance

---

## How it works

- Select a folder or individual files
- Items are stored in a persistent local database (JSON)
- Launch items directly from the UI
- Use search to filter results instantly
- Organize items automatically by folder groups

---

## Supported items

PickLauncher can handle any Windows-supported file type:

- Executables (.exe)
- Scripts (.bat, .cmd, .ps1)
- Shortcuts (.lnk)
- Documents (PDF, TXT, etc.)
- Folders
- Any file with a registered Windows handler

---

## UI Features

- ListView-based interface
- Grouped view by source folder
- Live search filtering
- Right-click context menu
- Keyboard shortcuts (Enter, Delete, Ctrl+A)
- Minimize to system tray instead of closing

---

## Design philosophy

PickLauncher evolves from a minimal tool into a personal workflow index:

- No external database required
- No cloud dependency
- No forced structure
- User-driven organization
- Lightweight and fast Windows-native UI

---

## Technology

- C#
- .NET WinForms
- System.Text.Json
- Windows Shell API
- Win32 Hotkeys

---

## Data Storage

All launcher data is stored locally:
