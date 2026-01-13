# Training README

This document explains how to run training using the repository's included training script.

Directory layout (expected):

- `datasets/` - your dataset root
  - `myproject/` - project folder
    - `images/` - image files (.jpg, .png)
    - `annotations/` - optional label files (you must adapt dataset loader for labels)
- `runs/` - where training logs and checkpoints are written
- `train.py` - training script
- `requirements_dino.txt` - Python dependencies for training

Quick start

1. Activate Python virtual environment:

```powershell
& G:/DinoV3Training/dino_env/Scripts/Activate.ps1
```

2. Install Python dependencies (one-time):

```powershell
pip install -r requirements_dino.txt
```

3. Prepare dataset

Place images under `datasets/myproject/images` (subfolders allowed). For supervised tasks, update `train.py` or provide a dataset that yields labels.

4. Run a smoke test (1 epoch):

```powershell
python train.py --data datasets/myproject --logdir runs/exp1 --epochs 1 --batch-size 8 --model resnet18 --num-classes 10
```

5. Run a longer training job:

```powershell
python train.py --data datasets/myproject --logdir runs/exp1 --epochs 50 --batch-size 32 --lr 1e-3 --model dinov2_vits14 --num-classes 100
```

6. View logs with TensorBoard:

```powershell
tensorboard --logdir="runs"
```

Notes and next steps

- The starter `train.py` uses a simple dataset class that returns a dummy label. For real training, replace `SimpleImageDataset` with a dataset that returns `(image, label)`, or adapt to COCO/YOLO for detection.
- To use DINOv2 models, install the required packages (e.g., `timm` or follow the DINOv2 repo instructions).
- GPU is recommended. The script will use CUDA if available.

Contact

If you need help configuring dataset loaders or converting CVAT annotations to COCO format, I can add scripts to do that for you.