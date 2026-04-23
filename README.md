# PickLauncher

PickLauncher is a minimal Windows launcher that allows selecting and starting applications, files, and scripts from a folder using a simple dropdown interface.

## Concept

PickLauncher follows a selection-first approach instead of a search-based workflow.

Pick → Confirm → Launch

There is no search, no indexing, and no additional complexity.

## How it works

- The user selects a folder containing executables, shortcuts, or files  
- The application reads all files from the selected folder  
- A dropdown displays the available items  
- The user selects an item and clicks Open  
- The selected file is executed using the default Windows handler  

## Supported file types

PickLauncher can open any file type supported by Windows, including:

- Executable files (.exe)  
- Remote Desktop files (.rdp)  
- Batch scripts (.bat, .cmd)  
- Documents (PDF, TXT, etc.)  
- Any file associated with a default Windows application  

## Design philosophy

This tool is intentionally minimal.

It is designed to:

- reduce friction in launching applications  
- avoid search-based interaction  
- rely on explicit user selection  
- remain lightweight and predictable  

## Technology

- C#  
- .NET WinForms  
- Windows Process API  

## Status

Early development prototype.