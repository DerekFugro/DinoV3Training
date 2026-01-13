# DinoV3Training

Lightweight workspace for DinoV3 training and labeling tools with a small WPF launcher to start/monitor labeling (Label Studio, LabelImg) and training tools (TensorBoard, training scripts).

This repository contains:
- `WpfLauncher/` — C# WPF launcher (UI) to start tooling and show simple status and logs.
- `dino_env/`, `labeling_env/` — local Python virtualenvs (typically created by `setup_envs.ps1`; these folders are ignored by git).
- `setup_envs.ps1` — PowerShell helper that creates the Python venvs and installs required packages.
- `requirements_dino.txt`, `requirements_labeling.txt` — Python dependency lists.
- `train.py` — Sample training script template for DINOv3 models.
- `utils.py` — Utility functions for training workflows.

## Quick Start (Windows)

### Option 1: Run from Source
Requires .NET 8 SDK:

```powershell
cd "G:\DinoV3Training\WpfLauncher"
dotnet run --project "G:\DinoV3Training\WpfLauncher\WpfLauncher.csproj"
```

### Option 2: Run Published EXE
If you have a published build:

```powershell
G:\DinoV3Training\WpfLauncher\publish\self-contained\WpfLauncher.exe
```

## Create Python Environments
Use the included PowerShell helper which will create `dino_env` and `labeling_env` (it forces Python 3.11 for compatibility):

```powershell
cd "G:\DinoV3Training"
.\setup_envs.ps1
```

After that, you should have two venvs under the workspace root with the packages installed.

## Running Training
includes .NET 8 runtime):

```powershell
cd "G:\DinoV3Training\WpfLauncher"
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o "publish\self-contained"
```

The produced artifact will be under `WpfLauncher\publish\self-contained\WpfLauncher.exe`.

Do not commit built binaries to git. Use GitHub Releases to attach and distribute EXEs.

## Features

### WPF Launcher
- **Real-time Status Monitoring**: Visual indicators (green/red/orange) for all tools
- **Integrated Log Viewer**: Capture stdout/stderr from training processes
- **Built-in Help System**: Markdown viewer for documentation (F1 key)
- **Smart Path Detection**: Auto-detects workspace root
- **Process Management**: Tracks launched processes with cleanup on exit
- **Docker Integration**: Detects CVAT Docker containers

### Python Scripts
- **Sample Training Script**: Complete template with TensorBoard logging
- **Utility Functions**: Config loading, early stopping, workspace detection
- **Configurable Training**: YAML-based configuration support
# Or use a config file
python train.py --config train_config.yaml
```

View training progress with TensorBoard:
```powershell
tensorboard --logdir="runs"
```

## Configuration

The launcher supports automatic workspace detection in this order:
1. `DINOV3_ROOT` environment variable
2. Auto-detection based on executable location (looks for DinoV3Training.sln)
3. Fallback to `G:\DinoV3Training`

For portable setups, either set the environment variable or run from a relative location.

## Publish a Self-contained EXE (Windows x64)
To produce a portable single-file EXE you can distribute (this is large because it includes .NET):

```powershell
cd "G:\DinoV3Training\WpfLauncher"
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o "publish\self-contained"
```

The produced artifact will be under `WpfLauncher\publish\self-contained\WpfLauncher.exe`.

Do not commit built binaries to git. Use GitHub Releases to attach and distribute EXEs.

## Git / GitHub

Create a remote repository (private or public) and push the source. Example (after creating the repo on GitHub):

```powershell
cd "G:\DinoV3Training"
git remote add origin https://github.com/<youruser>/DinoV3Training.git
git branch -M main
git push -u origin main
```

To upload the published EXE as a Release (requires GitHub CLI `gh`):

```powershell
cd "G:\DinoV3Training"
gh release create v0.1.0 --title "v0.1.0" --notes "Initial Windows x64 build" "WpfLauncher\publish\self-contained\WpfLauncher.exe"
```

## Notes & Tips
- The launcher starts GUI tools (LabelImg, Label Studio) and console tools (TensorBoard). GUI apps are launched in a visible console window so you can see logs if they emit any. Many GUI tools do not emit console logs.
- If you want embedded logs in the launcher, the UI already captures stdout/stderr for console-oriented tools.
- Keep your `labeling_env` and `dino_env` venv folders local and out of git; they are included in `.gitignore`.

## Author / Contact
Project workspace: `G:\DinoV3Training`

If you want me to add a richer README (screenshots, usage examples, or a developer guide), tell me what to include and I will update this file.
