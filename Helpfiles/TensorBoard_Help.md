# TensorBoard Help — Monitor Training

This file explains how to start and use TensorBoard to monitor training runs created by the DinoV3 training scripts.

Paths
- TensorBoard executable: `G:\DinoV3Training\dino_env\Scripts\tensorboard.exe`
- Logdir: `G:\DinoV3Training\runs`

Start from launcher
- Click `Open Training Dashboard` in the WPF Launcher; it starts TensorBoard pointed at `G:\DinoV3Training\runs`.

If you run TensorBoard manually:
```powershell
cd G:\DinoV3Training
.\dino_env\Scripts\Activate.ps1
tensorboard --logdir="G:\DinoV3Training\runs"
```

Then open http://localhost:6006

Tips: ensure your training script writes events into subfolders under `runs`.
