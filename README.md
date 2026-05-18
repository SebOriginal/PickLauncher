# PickLauncher

A lightweight Windows launcher for quickly accessing files, folders, and applications without indexing or complex setup.

![Preview](assets/screenshot-main.png)


---

## What is this?

PickLauncher is a minimal, persistent launcher that lets you build your own curated list of frequently used files, tools, and folders.

Instead of searching your system every time, you define your own launcher once and reuse it instantly.

---

## Use Case

PickLauncher is useful if you:

- repeatedly open the same tools, scripts, or files  
- want a fast and distraction-free launcher  
- prefer manual control over automatic indexing  
- need a simple alternative to tools like Launchy or Flow Launcher  

---

## Who is it for?

- Developers (quick access to tools and scripts)  
- Power users  
- Anyone who prefers a simple, persistent launcher  

---

## Features

- Persistent launcher for files, folders, shortcuts, and applications  
- Fast live search filtering  
- Folder-based grouping  
- Drag & Drop support  
- Multi-select support  
- Context menu actions:
  - Open
  - Reveal in Explorer
  - Remove
  - Resync Folder
- System tray integration  
- Tray double-click to reopen launcher  
- Global hotkey (`Ctrl + Space`)  
- JSON-based storage (no database required)  
- Portable release option available  

---

## Getting Started

### Download

Download the latest version from the GitHub Releases page.

Available builds:

- Regular release build (recommended)
- Portable single-file executable

### Run

No installation or setup is required.

```bash
Double click PickLauncher.exe
```

### Add items

- File → Open Folder to import a folder  
- File → Open File to add individual files  

### Usage

- Use the search field to filter items  
- Double click or press Enter to launch  
- Right-click for additional actions  

---

## Data Storage

All data is stored locally:

```
%AppData%/PickLauncher/settings.json
```

---

## Philosophy

PickLauncher is intentionally simple:

- no indexing  
- no background processes  
- no cloud  
- no hidden logic  

You control exactly what appears in your launcher.

---

## Status

Active development (v0.3.0)

Core functionality is stable and actively evolving with ongoing UI and architecture improvements.