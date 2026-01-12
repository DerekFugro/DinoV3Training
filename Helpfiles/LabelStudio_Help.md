# Label Studio Help — Setup & Quick Start

This document explains how to run Label Studio (installed into `labeling_env`) and use it for labeling tasks, and how it fits into the project folder layout.

Paths referenced
- Label Studio executable: `G:\DinoV3Training\labeling_env\Scripts\label-studio.exe`
- Project datasets: `G:\DinoV3Training\datasets`
- Workspace root: `G:\DinoV3Training`

1) Launching Label Studio
- Open the WPF Launcher and click `Launch Label Studio`.
- Label Studio will open in the console window; it serves a web UI on port 8080 by default.

2) Accessing the UI
- Open your browser to `http://localhost:8080` (the Launcher has a quick `Open Browser (:8080)` button).

3) Creating a project and importing data
- In the web UI, create a new project and import your images from `G:\DinoV3Training\datasets` or upload exported datasets.

4) Exporting annotations
- After labeling, export annotations in the desired format (COCO / JSON / VOC) and save the exported files under `G:\DinoV3Training\datasets\<project>\prepared` for training.

5) Troubleshooting
- If Label Studio fails to start: verify `labeling_env` was created with Python 3.11 and that `label-studio.exe` exists.
