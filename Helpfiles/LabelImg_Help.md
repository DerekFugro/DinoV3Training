# LabelImg Help — Setup & Training Workflow

This document explains (step-by-step) how to use `labelImg` and the project folder structure in this repository to prepare labelled data and set up training for DinoV3.

Paths used in examples
- Project root: `G:\DinoV3Training`
- Datasets folder: `G:\DinoV3Training\datasets`
- Training runs / logs: `G:\DinoV3Training\runs`
- CVAT folder (if used): `G:\DinoV3Training\cvat`
- LabelImg executable: `G:\DinoV3Training\labeling_env\Scripts\labelImg.exe`

Prerequisites
- `labelImg` installed in `labeling_env` (created by `setup_envs.ps1`).
- `dino_env` with training dependencies (PyTorch, tensorboard) created by `setup_envs.ps1`.

1) Launch LabelImg from the launcher
- Open the `WpfLauncher` and click `Launch LabelImg`.
- The launcher opens a visible console/window that runs the `labelImg` executable from `labeling_env` and points it at the `datasets` folder.

2) Organize your dataset folders
- Create a dataset folder for your project:
  - Example: `G:\DinoV3Training\datasets\signs_v1`
- Inside `signs_v1`, create two folders:
  - `images` — store all training images here (JPG/PNG).
  - `annotations` — LabelImg will create annotation files here (Pascal VOC XML by default) if you configure it to save in that subfolder.

3) Label images in LabelImg
- In LabelImg choose `Open Dir` and select `G:\DinoV3Training\datasets\signs_v1\images`.
- Set the `Save Dir` in LabelImg to `G:\DinoV3Training\datasets\signs_v1\annotations`.
- Create classes (labels) that match the detection targets (e.g., `speed_limit`, `stop_sign`, `warning`).
- Save annotations frequently. LabelImg writes Pascal VOC XML files by default.

4) Convert annotations to the training format
- Many training scripts require COCO or YOLO formats. Use a converter script to convert VOC XML to the required format.
- Example converters (you may already have scripts in the workspace or install common tools):
  - `pascal-voc-to-coco` (Python utilities) or custom conversion script.
- Place the final dataset files (images + single JSON/labels file) in `G:\DinoV3Training\datasets\signs_v1\prepared`.

5) Create a training splits file (optional but recommended)
- Create `train.txt` and `val.txt` listing image basenames (or relative paths) under the `prepared` folder.
- Example:
  - `G:\DinoV3Training\datasets\signs_v1\prepared\train.txt`
  - `G:\DinoV3Training\datasets\signs_v1\prepared\val.txt`

6) Start TensorBoard to inspect logs
- From the WPF launcher click `Open Training Dashboard` to start TensorBoard pointing at `G:\DinoV3Training\runs`.
- During training, ensure your training script writes logs to `G:\DinoV3Training\runs\experiment_name`.

7) Run training (example)
- Activate the `dino_env` virtualenv (PowerShell example):
```powershell
cd G:\DinoV3Training
.\dino_env\Scripts\Activate.ps1
python train.py --data datasets/signs_v1/prepared --logdir runs/experiment_01 --epochs 50
```
- Replace `train.py` and arguments with the actual training script in your DINOv3 training stack.

8) Monitor training
- Use TensorBoard (see step 6) to monitor loss/metrics.
- Periodically check output model checkpoints saved by your training script (configure `train.py` to save to an output folder under `G:\DinoV3Training\runs`).

9) Versioning datasets and annotations
- Keep your `datasets/*/prepared` folders consistent and back them up outside the repo if they are large.
- Use Git LFS or external storage for large datasets; do not commit raw datasets to the repo unless small.

10) Using CVAT (optional)
- If you use CVAT for collaborative annotation, place exported data into `G:\DinoV3Training\datasets` and follow the same conversion and preparation steps.

11) Troubleshooting
- LabelImg not starting: verify `G:\DinoV3Training\labeling_env\Scripts\labelImg.exe` exists and that `labeling_env` was created with Python 3.11.
- Converter script errors: check that annotation XMLs are valid and consistent.
- TensorBoard not reflecting logs: confirm `--logdir` is pointed at `G:\DinoV3Training\runs` and subfolders are being written.

If you want, I can:
- Add a local `Helpfiles` menu entry to open this file directly from the launcher.
- Add conversion helper scripts to the repo and a sample `train.py` wrapper that demonstrates the training invocation.

*** End of LabelImg Help ***