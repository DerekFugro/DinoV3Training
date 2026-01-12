Write-Host "Setting up DinoV3 and Labeling Environments..." -ForegroundColor Cyan

# 1. Setup dino_env
Write-Host "`n[1/3] Creating 'dino_env' (Training Environment)..." -ForegroundColor Yellow
if (-not (Test-Path "dino_env\Scripts\python.exe")) {
    Write-Host "Creating virtual environment in dino_env using Python 3.11..."
    py -3.11 -m venv dino_env
    Write-Host "Created virtual environment: dino_env" -ForegroundColor Green
} else {
    Write-Host "dino_env already exists and appears valid." -ForegroundColor Gray
}

Write-Host "Installing dependencies for dino_env..."
& ".\dino_env\Scripts\python.exe" -m pip install --upgrade pip
# Install PyTorch specifically from the CUDA index:
& ".\dino_env\Scripts\python.exe" -m pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cu124
# Install other dependencies from standard PyPI:
& ".\dino_env\Scripts\python.exe" -m pip install -r requirements_dino.txt

# 2. Setup labeling_env
Write-Host "`n[2/3] Creating 'labeling_env' (Labeling Environment)..." -ForegroundColor Yellow
if (-not (Test-Path "labeling_env\Scripts\python.exe")) {
     Write-Host "Creating virtual environment in labeling_env..."
    py -3.11 -m venv labeling_env
    Write-Host "Created virtual environment: labeling_env" -ForegroundColor Green
} else {
    Write-Host "labeling_env already exists and appears valid." -ForegroundColor Gray
}

Write-Host "Installing dependencies for labeling_env..."
& ".\labeling_env\Scripts\python.exe" -m pip install --upgrade pip
& ".\labeling_env\Scripts\python.exe" -m pip install -r requirements_labeling.txt

# 3. CVAT Info
Write-Host "`n[3/3] CVAT" -ForegroundColor Yellow
Write-Host "For CVAT, please navigate to the 'cvat' folder and follow the README.md instructions to run via Docker."

Write-Host "`nDone! Environments are ready." -ForegroundColor Green
Write-Host "Dino Python:   $(Resolve-Path .\dino_env\Scripts\python.exe)"
Write-Host "Labeling Python: $(Resolve-Path .\labeling_env\Scripts\python.exe)"
