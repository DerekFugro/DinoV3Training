# Project Plan: DINOv3 Sign Detection & Management System

## 1. Environment Overview
- **Base Directory:** `G:\DinoV3Training`
- **Primary OS:** Windows 11
- **Hardware:** NVIDIA RTX A4000 (16GB VRAM)
- **Architecture:** C# .NET Launcher (Front-end) + Multiple Python Virtual Environments (Back-end)

## 2. Directory & Environment Map
- `G:\DinoV3Training\LauncherApp\` : .NET 8/9 WPF/WinForms source code.
- `G:\DinoV3Training\dino_env\` : Python 3.11 + CUDA 12.4 + PyTorch + DINOv3 + DETR Head.
- `G:\DinoV3Training\labeling_env\` : Python 3.11 + LabelImg + Label Studio.
- `G:\DinoV3Training\cvat\` : Docker-compose configuration for CVAT.
- `G:\DinoV3Training\datasets\` : Organized into `/images` and `/annotations` (YOLO/COCO formats).

## 3. Tool-Specific Setup Instructions
### A. DINOv3 Training (dino_env)
- **Framework:** PyTorch (with `cu124` index-url).
- **Core Strategy:** Frozen ViT-B/L backbone with a trainable DETR head for sign detection.
- **Preprocessing:** Use `albumentations` for sign-specific transforms (motion blur, perspective change).

### B. Labeling Tools
- **LabelImg:** Run via `labeling_env\Scripts\python.exe -m labelImg`.
- **Label Studio:** Run via `labeling_env\Scripts\label-studio.exe`.
- **CVAT:** Managed via `docker-compose up -d` within the `/cvat` directory.

## 4. C# Launcher Requirements
- Use `System.Diagnostics.Process` to execute Python scripts by pointing directly to the environment's `python.exe` (no activation required).
- Provide a dashboard to:
    1. Launch Labeling Tools.
    2. Start/Monitor Training (DINOv3).
    3. Visualize Training Metrics (integrating TensorBoard).

## 5. Development Rules for Agent
- Always use absolute paths starting with `G:\DinoV3Training`.
- When generating Python scripts, include GPU verification (torch.cuda.is_available).
- When generating C# code, ensure all process executions handle `ShellExecute = false` and redirect standard output/error for debugging within the GUI.
- Prioritize memory efficiency (RTX A4000 16GB) by using frozen backbones and appropriate batch sizes for high-resolution sign data.

Notes about windows 11

Visual studio installed
Docker is installed
GPU A4000 installed

Ask question about anyinfomation you think is missing. 
