# Changelog

All notable changes to PickLauncher are documented here.

---

## [v0.2.0] - 2026-04-26

### Major Refactor & Feature Expansion

This release represents a major architectural upgrade from a simple file launcher to a persistent, structured launcher system.

---

### Added

- Persistent storage system using `settings.json` in AppData
- New structured data model `LaunchItem`
  - Supports File / Folder types
  - Supports grouping by source folder
- Grouped ListView UI (folder-based grouping)
- Search system integrated into persistent dataset
- System tray integration (minimize instead of close)
- Global hotkey support (Ctrl + Space toggle window)
- Context menu with:
  - Open
  - Remove
  - Reveal in Explorer
- Multi-selection support (CTRL + A, multi-delete)
- Icon caching system for performance improvement
- Settings menu entry to open configuration file

---

### Changed

- Replaced `List<string>` file system with structured `List<LaunchItem>`
- Replaced direct file rendering with `RefreshList()` rendering engine
- Search now filters persisted dataset instead of raw file list
- UI now dynamically rebuilds from internal state instead of filesystem
- Folder loading now assigns group metadata

---

### Fixed

- Tray close behavior (now correctly minimizes instead of exiting)
- Hotkey toggle stability (show/hide window fixed)
- Multi-select delete now correctly removes all selected items
- UI refresh inconsistencies after add/remove operations

---

## [v0.1.0] - Initial Prototype

### Initial Release

First working version of PickLauncher.

---

### Features

- Load folder and display files
- Basic ListView UI
- Launch files via double click
- Simple search filter
- Basic system tray support
- Global hotkey (Ctrl + Space)
- About dialog

---

### Limitations (now removed)

- No persistence (data lost on restart)
- No grouping or structure
- Only raw file list (`List<string>`)
- No settings system
- No multi-item management
- No icon caching