# Changelog

All notable changes to the DinoV3Training project are documented here.

## [Unreleased] - 2026-01-12

### Added
- **Training Scripts**: Complete training pipeline with `train.py` template
  - PyTorch-based training loop with TensorBoard logging
  - Configurable hyperparameters via command-line or YAML
  - Automatic checkpoint saving and model management
  - Support for multiple model architectures (ResNet, DINOv2, timm models)
  
- **Utility Modules**:
  - `utils.py`: Core utilities (config loading, device detection, early stopping)
  - `data_utils.py`: Data preprocessing and annotation format conversion
  - Support for LabelImg (PASCAL VOC) and Label Studio formats
  - YOLO format conversion utilities
  - Dataset splitting (train/val/test)

- **Configuration System**:
  - `appsettings.json`: Centralized launcher configuration
  - `train_config.yaml`: Template for training parameters
  - Support for environment-based configuration

- **Enhanced WPF Launcher**:
  - Automatic workspace root detection (env variable → auto-detect → fallback)
  - Docker container detection for CVAT status monitoring
  - Process cleanup on application exit
  - Orange status indicator for uncertain service states
  - Improved error handling and logging

- **Documentation**:
  - Expanded README with feature overview and configuration guide
  - Sample configuration files with inline documentation
  - Help system integrated into launcher (F1 key)

### Changed
- **Target Framework**: Updated from `net10.0-windows` to `net8.0-windows` (stable release)
- **Path Handling**: Made paths more portable with auto-detection logic
  - Checks `DINOV3_ROOT` environment variable first
  - Auto-detects based on solution file location
  - Falls back to hardcoded path only as last resort
- **CVAT Detection**: Improved Docker container checking instead of just port scanning
- **Port Detection**: Cleaned up TCP listener logic, removed unused code

### Fixed
- Target framework version (was referencing unreleased .NET 10)
- Process tracking cleanup on window close
- Bare `except` clauses in Python code
- Unused import statements in Python modules
- Thread safety in log appending

### Technical Improvements
- Added `CleanupProcesses()` method for proper resource management
- Enhanced `UpdateStatuses()` with tri-state indicators (green/red/orange)
- Implemented `DetectWorkspaceRoot()` with multi-level fallback logic
- Added `IsDockerContainerRunning()` for container status checking
- Process stdout/stderr capture with async event handlers

### Project Structure
```
DinoV3Training/
├── train.py               (NEW) - Main training script
├── utils.py               (NEW) - Training utilities
├── data_utils.py          (NEW) - Data preprocessing
├── train_config.yaml      (NEW) - Training configuration template
├── WpfLauncher/
│   ├── appsettings.json   (NEW) - Launcher configuration
│   └── *.cs, *.xaml       (IMPROVED) - Enhanced UI and logic
├── datasets/.gitkeep      (NEW) - Preserve directory structure
└── runs/.gitkeep          (NEW) - Preserve directory structure
```

## [0.1.0] - Initial Release

### Added
- WPF launcher application for tool management
- Python environment setup scripts
- Integration with LabelImg, Label Studio, CVAT, and TensorBoard
- Basic documentation and help files
- Solution structure for Visual Studio

---

**Note**: Version numbers follow [Semantic Versioning](https://semver.org/).
