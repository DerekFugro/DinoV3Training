# Training Help — Running DINOv3 Training

This document provides a high-level training workflow using the `dino_env` virtualenv and the repository folder layout.

Paths
- Training python: `G:\DinoV3Training\dino_env\Scripts\python.exe`
- Datasets: `G:\DinoV3Training\datasets`
- Logs / runs: `G:\DinoV3Training\runs`

Basic steps
1. Prepare data using LabelImg / Label Studio and place prepared files under `datasets/<project>/prepared`.
2. Activate environment:
```powershell
cd G:\DinoV3Training
.\dino_env\Scripts\Activate.ps1
```
3. Run your training script (example):
```powershell
python train.py --data datasets/<project>/prepared --logdir runs/exp1 --epochs 50
```

4. Monitor with TensorBoard and save model checkpoints under `runs`.
