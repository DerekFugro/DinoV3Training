#!/usr/bin/env python3
"""
DINOv3 Training Script Template

This is a starter template for training a DINOv3-based model.
Customize this script based on your specific requirements.

Usage:
    python train.py --data datasets/myproject/prepared --logdir runs/exp1 --epochs 50
"""

import argparse
from pathlib import Path

import torch
import torch.nn as nn
import torch.optim as optim
from torch.utils.data import DataLoader, Dataset
from torch.utils.tensorboard import SummaryWriter
from torchvision import transforms
from PIL import Image
from tqdm import tqdm
import yaml


class SimpleImageDataset(Dataset):
    """Basic image dataset loader - customize based on your data format."""
    
    def __init__(self, data_dir, transform=None):
        self.data_dir = Path(data_dir)
        self.transform = transform
        
        # Find all images (adjust extensions as needed)
        self.images = []
        for ext in ['*.jpg', '*.jpeg', '*.png']:
            self.images.extend(list(self.data_dir.rglob(ext)))
        
        if not self.images:
            raise ValueError(f"No images found in {data_dir}")
        
        print(f"Found {len(self.images)} images in {data_dir}")
    
    def __len__(self):
        return len(self.images)
    
    def __getitem__(self, idx):
        img_path = self.images[idx]
        image = Image.open(img_path).convert('RGB')
        
        if self.transform:
            image = self.transform(image)
        
        # For self-supervised learning, return image and a dummy label
        # Customize based on your task (classification, detection, etc.)
        return image, 0


def get_transforms(img_size=224):
    """Define image augmentation pipeline."""
    return transforms.Compose([
        transforms.Resize((img_size, img_size)),
        transforms.RandomHorizontalFlip(),
        transforms.RandomRotation(10),
        transforms.ColorJitter(brightness=0.2, contrast=0.2),
        transforms.ToTensor(),
        transforms.Normalize(mean=[0.485, 0.456, 0.406], 
                           std=[0.229, 0.224, 0.225])
    ])


def build_model(model_name='dinov2_vits14', num_classes=1000):
    """
    Build DINOv2 model using timm or torch.hub.
    
    For real DINOv2 models, use:
        model = torch.hub.load('facebookresearch/dinov2', 'dinov2_vits14')
    """
    try:
        # Try loading from timm first
        import timm
        model = timm.create_model(model_name, pretrained=True, num_classes=num_classes)
        print(f"Loaded model: {model_name} from timm")
    except Exception:
        # Fallback to a simple ResNet for demonstration
        print("Using ResNet18 as fallback (install DINOv2 for actual model)")
        from torchvision.models import resnet18
        model = resnet18(pretrained=True)
        model.fc = nn.Linear(model.fc.in_features, num_classes)
    
    return model


def train_epoch(model, dataloader, criterion, optimizer, device, epoch):
    """Train for one epoch."""
    model.train()
    running_loss = 0.0
    correct = 0
    total = 0
    
    pbar = tqdm(dataloader, desc=f"Epoch {epoch}")
    for images, labels in pbar:
        images, labels = images.to(device), labels.to(device)
        
        optimizer.zero_grad()
        outputs = model(images)
        loss = criterion(outputs, labels)
        loss.backward()
        optimizer.step()
        
        running_loss += loss.item()
        _, predicted = outputs.max(1)
        total += labels.size(0)
        correct += predicted.eq(labels).sum().item()
        
        pbar.set_postfix({'loss': f'{running_loss/(pbar.n+1):.4f}', 
                         'acc': f'{100.*correct/total:.2f}%'})
    
    return running_loss / len(dataloader), correct / total


def save_checkpoint(model, optimizer, epoch, loss, save_path):
    """Save model checkpoint."""
    checkpoint = {
        'epoch': epoch,
        'model_state_dict': model.state_dict(),
        'optimizer_state_dict': optimizer.state_dict(),
        'loss': loss,
    }
    torch.save(checkpoint, save_path)
    print(f"Checkpoint saved: {save_path}")


def main():
    parser = argparse.ArgumentParser(description='DINOv3 Training Script')
    parser.add_argument('--data', type=str, required=True, help='Path to training data')
    parser.add_argument('--logdir', type=str, default='runs/default', help='TensorBoard log directory')
    parser.add_argument('--epochs', type=int, default=50, help='Number of training epochs')
    parser.add_argument('--batch-size', type=int, default=32, help='Batch size')
    parser.add_argument('--lr', type=float, default=0.001, help='Learning rate')
    parser.add_argument('--img-size', type=int, default=224, help='Input image size')
    parser.add_argument('--num-classes', type=int, default=10, help='Number of classes')
    parser.add_argument('--model', type=str, default='resnet18', help='Model architecture')
    parser.add_argument('--checkpoint-freq', type=int, default=5, help='Save checkpoint every N epochs')
    args = parser.parse_args()
    
    # Setup device
    device = torch.device('cuda' if torch.cuda.is_available() else 'cpu')
    print(f"Using device: {device}")
    
    # Create output directories
    log_dir = Path(args.logdir)
    log_dir.mkdir(parents=True, exist_ok=True)
    checkpoint_dir = log_dir / 'checkpoints'
    checkpoint_dir.mkdir(exist_ok=True)
    
    # Save configuration
    config_path = log_dir / 'config.yaml'
    with open(config_path, 'w') as f:
        yaml.dump(vars(args), f)
    print(f"Configuration saved to {config_path}")
    
    # Setup TensorBoard
    writer = SummaryWriter(log_dir=str(log_dir))
    
    # Load dataset
    print(f"Loading dataset from {args.data}")
    transform = get_transforms(args.img_size)
    dataset = SimpleImageDataset(args.data, transform=transform)
    dataloader = DataLoader(dataset, batch_size=args.batch_size, shuffle=True, 
                           num_workers=4, pin_memory=True)
    
    # Build model
    print(f"Building model: {args.model}")
    model = build_model(args.model, args.num_classes)
    model = model.to(device)
    
    # Setup training
    criterion = nn.CrossEntropyLoss()
    optimizer = optim.Adam(model.parameters(), lr=args.lr)
    scheduler = optim.lr_scheduler.CosineAnnealingLR(optimizer, T_max=args.epochs)
    
    # Training loop
    print(f"\nStarting training for {args.epochs} epochs...")
    best_loss = float('inf')
    
    for epoch in range(1, args.epochs + 1):
        loss, acc = train_epoch(model, dataloader, criterion, optimizer, device, epoch)
        
        # Log to TensorBoard
        writer.add_scalar('Loss/train', loss, epoch)
        writer.add_scalar('Accuracy/train', acc, epoch)
        writer.add_scalar('Learning_Rate', optimizer.param_groups[0]['lr'], epoch)
        
        scheduler.step()
        
        print(f"Epoch {epoch}/{args.epochs} - Loss: {loss:.4f}, Acc: {acc*100:.2f}%")
        
        # Save checkpoint
        if epoch % args.checkpoint_freq == 0:
            checkpoint_path = checkpoint_dir / f'checkpoint_epoch_{epoch}.pth'
            save_checkpoint(model, optimizer, epoch, loss, checkpoint_path)
        
        # Save best model
        if loss < best_loss:
            best_loss = loss
            best_path = checkpoint_dir / 'best_model.pth'
            save_checkpoint(model, optimizer, epoch, loss, best_path)
    
    # Save final model
    final_path = checkpoint_dir / 'final_model.pth'
    save_checkpoint(model, optimizer, args.epochs, loss, final_path)
    
    writer.close()
    print(f"\nTraining completed! Logs saved to {log_dir}")
    print(f"View results with: tensorboard --logdir=\"{log_dir.parent}\"")


if __name__ == '__main__':
    main()
