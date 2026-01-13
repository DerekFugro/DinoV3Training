"""
Utility functions for DINOv3 training workflow.

This module provides helper functions for data loading, model management,
and training utilities.
"""

import os
import json
import yaml
from pathlib import Path
from typing import Dict, Any, Optional, List
import torch


def load_config(config_path: str) -> Dict[str, Any]:
    """
    Load configuration from YAML or JSON file.
    
    Args:
        config_path: Path to configuration file
        
    Returns:
        Dictionary with configuration settings
    """
    config_path = Path(config_path)
    
    if not config_path.exists():
        raise FileNotFoundError(f"Config file not found: {config_path}")
    
    with open(config_path, 'r') as f:
        if config_path.suffix in ['.yaml', '.yml']:
            config = yaml.safe_load(f)
        elif config_path.suffix == '.json':
            config = json.load(f)
        else:
            raise ValueError(f"Unsupported config format: {config_path.suffix}")
    
    return config


def save_config(config: Dict[str, Any], save_path: str) -> None:
    """Save configuration to YAML file."""
    save_path = Path(save_path)
    save_path.parent.mkdir(parents=True, exist_ok=True)
    
    with open(save_path, 'w') as f:
        yaml.dump(config, f, default_flow_style=False)


def count_parameters(model: torch.nn.Module) -> int:
    """Count the number of trainable parameters in a model."""
    return sum(p.numel() for p in model.parameters() if p.requires_grad)


def get_device(prefer_cuda: bool = True) -> torch.device:
    """
    Get the best available device for training.
    
    Args:
        prefer_cuda: Whether to prefer CUDA if available
        
    Returns:
        torch.device object
    """
    if prefer_cuda and torch.cuda.is_available():
        device = torch.device('cuda')
        print(f"Using CUDA device: {torch.cuda.get_device_name(0)}")
        print(f"CUDA version: {torch.version.cuda}")
    else:
        device = torch.device('cpu')
        print("Using CPU")
    
    return device


def setup_directories(base_dir: str, subdirs: Optional[List[str]] = None) -> Dict[str, Path]:
    """
    Create directory structure for training.
    
    Args:
        base_dir: Base directory path
        subdirs: List of subdirectory names to create
        
    Returns:
        Dictionary mapping directory names to Path objects
    """
    base_path = Path(base_dir)
    base_path.mkdir(parents=True, exist_ok=True)
    
    if subdirs is None:
        subdirs = ['checkpoints', 'logs', 'visualizations']
    
    dirs = {'base': base_path}
    for subdir in subdirs:
        dir_path = base_path / subdir
        dir_path.mkdir(exist_ok=True)
        dirs[subdir] = dir_path
    
    return dirs


def format_time(seconds: float) -> str:
    """Format seconds into human-readable time string."""
    hours = int(seconds // 3600)
    minutes = int((seconds % 3600) // 60)
    secs = int(seconds % 60)
    
    if hours > 0:
        return f"{hours}h {minutes}m {secs}s"
    elif minutes > 0:
        return f"{minutes}m {secs}s"
    else:
        return f"{secs}s"


def get_workspace_root() -> Path:
    """
    Get the DinoV3Training workspace root directory.
    Checks environment variable first, then tries auto-detection.
    """
    # Check environment variable
    env_root = os.getenv('DINOV3_ROOT')
    if env_root and Path(env_root).exists():
        return Path(env_root)
    
    # Try to detect from current file location
    current_file = Path(__file__).resolve()
    for parent in [current_file.parent] + list(current_file.parents):
        if (parent / 'DinoV3Training.sln').exists():
            return parent
    
    # Fallback to hardcoded path
    fallback = Path(r'G:\DinoV3Training')
    if fallback.exists():
        return fallback
    
    raise RuntimeError(
        "Could not detect workspace root. Please set DINOV3_ROOT environment variable."
    )


class EarlyStopping:
    """Early stopping to stop training when validation loss doesn't improve."""
    
    def __init__(self, patience: int = 10, min_delta: float = 0.0, mode: str = 'min'):
        """
        Args:
            patience: Number of epochs to wait for improvement
            min_delta: Minimum change to qualify as improvement
            mode: 'min' for loss, 'max' for accuracy
        """
        self.patience = patience
        self.min_delta = min_delta
        self.mode = mode
        self.counter = 0
        self.best_value = float('inf') if mode == 'min' else float('-inf')
        self.should_stop = False
    
    def __call__(self, value: float) -> bool:
        """
        Check if training should stop.
        
        Args:
            value: Current metric value
            
        Returns:
            True if training should stop
        """
        if self.mode == 'min':
            improved = value < (self.best_value - self.min_delta)
        else:
            improved = value > (self.best_value + self.min_delta)
        
        if improved:
            self.best_value = value
            self.counter = 0
        else:
            self.counter += 1
            if self.counter >= self.patience:
                self.should_stop = True
        
        return self.should_stop


if __name__ == '__main__':
    # Test utilities
    print("Testing workspace root detection...")
    try:
        root = get_workspace_root()
        print(f"Workspace root: {root}")
    except Exception as e:
        print(f"Error: {e}")
    
    print("\nDevice detection...")
    device = get_device()
    print(f"Selected device: {device}")
