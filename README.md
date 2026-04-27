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

- Load files and folders into a persistent launcher list  
- JSON-based storage (no database required)  
- Grouping by source folder  
- Fast search filtering  
- System tray support  
- Global hotkey (Ctrl + Space)  
- Context menu (Open, Remove, Reveal in Explorer)  
- Multi-select support  

---

## Getting Started

### Download

Download the latest version from the Releases section.

### Run

No installation is required.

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

Active development (v0.2.0)

Core functionality is stable, but UI and features will continue to evolve.