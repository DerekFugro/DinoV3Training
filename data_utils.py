"""
Data preprocessing utilities for DINOv3 training.

Functions for loading annotations, preparing datasets,
and converting between different annotation formats.
"""

from pathlib import Path
from typing import List, Dict
import json
import xml.etree.ElementTree as ET


def load_labelimg_annotations(xml_path: str) -> Dict:
    """
    Load annotations from LabelImg XML format (PASCAL VOC).
    
    Args:
        xml_path: Path to XML annotation file
        
    Returns:
        Dictionary with image info and bounding boxes
    """
    tree = ET.parse(xml_path)
    root = tree.getroot()
    
    annotation = {
        'filename': root.find('filename').text,
        'size': {
            'width': int(root.find('size/width').text),
            'height': int(root.find('size/height').text),
            'depth': int(root.find('size/depth').text)
        },
        'objects': []
    }
    
    for obj in root.findall('object'):
        bbox = obj.find('bndbox')
        annotation['objects'].append({
            'name': obj.find('name').text,
            'difficult': int(obj.find('difficult').text) if obj.find('difficult') is not None else 0,
            'bbox': {
                'xmin': int(bbox.find('xmin').text),
                'ymin': int(bbox.find('ymin').text),
                'xmax': int(bbox.find('xmax').text),
                'ymax': int(bbox.find('ymax').text)
            }
        })
    
    return annotation


def load_label_studio_annotations(json_path: str) -> List[Dict]:
    """
    Load annotations from Label Studio JSON export.
    
    Args:
        json_path: Path to Label Studio JSON export file
        
    Returns:
        List of annotation dictionaries
    """
    with open(json_path, 'r') as f:
        data = json.load(f)
    
    return data


def convert_to_yolo_format(annotation: Dict, class_mapping: Dict[str, int]) -> List[str]:
    """
    Convert bounding box annotations to YOLO format.
    
    Args:
        annotation: Annotation dictionary from load_labelimg_annotations
        class_mapping: Dictionary mapping class names to integer IDs
        
    Returns:
        List of YOLO format strings (one per object)
    """
    width = annotation['size']['width']
    height = annotation['size']['height']
    
    yolo_lines = []
    for obj in annotation['objects']:
        class_id = class_mapping.get(obj['name'], 0)
        bbox = obj['bbox']
        
        # Convert to YOLO format: <class_id> <x_center> <y_center> <width> <height>
        # All coordinates normalized to [0, 1]
        x_center = ((bbox['xmin'] + bbox['xmax']) / 2) / width
        y_center = ((bbox['ymin'] + bbox['ymax']) / 2) / height
        box_width = (bbox['xmax'] - bbox['xmin']) / width
        box_height = (bbox['ymax'] - bbox['ymin']) / height
        
        yolo_lines.append(f"{class_id} {x_center:.6f} {y_center:.6f} {box_width:.6f} {box_height:.6f}")
    
    return yolo_lines


def prepare_dataset_split(
    images_dir: str,
    annotations_dir: str,
    output_dir: str,
    train_ratio: float = 0.8,
    val_ratio: float = 0.1,
    test_ratio: float = 0.1
) -> None:
    """
    Split dataset into train/val/test sets and organize files.
    
    Args:
        images_dir: Directory containing images
        annotations_dir: Directory containing annotations
        output_dir: Output directory for organized dataset
        train_ratio: Fraction of data for training
        val_ratio: Fraction of data for validation
        test_ratio: Fraction of data for testing
    """
    import random
    from shutil import copy2
    
    assert abs(train_ratio + val_ratio + test_ratio - 1.0) < 1e-6, "Ratios must sum to 1.0"
    
    images_path = Path(images_dir)
    output_path = Path(output_dir)
    
    # Create output structure
    for split in ['train', 'val', 'test']:
        (output_path / split / 'images').mkdir(parents=True, exist_ok=True)
        (output_path / split / 'annotations').mkdir(parents=True, exist_ok=True)
    
    # Get all image files
    image_files = []
    for ext in ['*.jpg', '*.jpeg', '*.png', '*.bmp']:
        image_files.extend(list(images_path.glob(ext)))
    
    # Shuffle and split
    random.shuffle(image_files)
    n_total = len(image_files)
    n_train = int(n_total * train_ratio)
    n_val = int(n_total * val_ratio)
    
    splits = {
        'train': image_files[:n_train],
        'val': image_files[n_train:n_train + n_val],
        'test': image_files[n_train + n_val:]
    }
    
    # Copy files to splits
    for split_name, files in splits.items():
        print(f"Processing {split_name} split: {len(files)} images")
        for img_file in files:
            # Copy image
            dest_img = output_path / split_name / 'images' / img_file.name
            copy2(img_file, dest_img)
            
            # Copy annotation if exists
            ann_file = Path(annotations_dir) / f"{img_file.stem}.xml"
            if ann_file.exists():
                dest_ann = output_path / split_name / 'annotations' / ann_file.name
                copy2(ann_file, dest_ann)
    
    print(f"\nDataset prepared in {output_dir}")
    print(f"Train: {len(splits['train'])} | Val: {len(splits['val'])} | Test: {len(splits['test'])}")


if __name__ == '__main__':
    # Example usage
    print("Data preprocessing utilities for DINOv3Training")
    print("\nExample: Load LabelImg annotation")
    print("  annotation = load_labelimg_annotations('path/to/annotation.xml')")
    print("\nExample: Prepare dataset split")
    print("  prepare_dataset_split('datasets/images', 'datasets/annotations', 'datasets/prepared')")
