# Developer Guide

## Development Environment Setup

### Prerequisites
- **Windows 10/11** (64-bit)
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Python 3.11** - Required for compatibility with PyTorch
- **Git** - For version control
- **Visual Studio 2022** (optional) - For C# development
- **VS Code** (optional) - For Python development

### Initial Setup

1. **Clone the repository**:
   ```powershell
   git clone <repository-url>
   cd DinoV3Training
   ```

2. **Set environment variable** (optional but recommended):
   ```powershell
   [System.Environment]::SetEnvironmentVariable('DINOV3_ROOT', 'G:\DinoV3Training', 'User')
   ```

3. **Create Python environments**:
   ```powershell
   .\setup_envs.ps1
   ```

4. **Build the launcher**:
   ```powershell
   cd WpfLauncher
   dotnet build
   ```

## Project Architecture

### C# WPF Launcher

**Technology Stack**:
- .NET 8 (Windows Desktop)
- WPF (Windows Presentation Foundation)
- WebView2 (for Markdown rendering)
- Markdig (Markdown parser)

**Key Files**:
- `App.xaml.cs` - Application entry point, global exception handling
- `MainWindow.xaml.cs` - Main window logic, process management, status monitoring
- `HelpListWindow.xaml.cs` - Help file browser
- `HelpViewerWindow.xaml.cs` - Markdown document viewer

**Design Patterns**:
- MVVM-lite (code-behind for simplicity)
- Event-driven architecture for process monitoring
- Timer-based polling for status updates (2-second interval)

### Python Training Infrastructure

**Technology Stack**:
- PyTorch 2.x with CUDA 12.4 support
- TensorBoard for visualization
- Albumentations for augmentation
- timm (PyTorch Image Models)

**Key Modules**:
- `train.py` - Main training script with CLI interface
- `utils.py` - Common utilities (config, device, early stopping)
- `data_utils.py` - Dataset preparation and format conversion

## Common Development Tasks

### Adding a New Tool to Launcher

1. **Add button to MainWindow.xaml**:
   ```xml
   <Grid Margin="0,4">
       <Grid.ColumnDefinitions>
           <ColumnDefinition Width="20"/>
           <ColumnDefinition Width="*"/>
       </Grid.ColumnDefinitions>
       <Ellipse x:Name="StatusNewTool" Width="12" Height="12" Fill="Red" />
       <Button Grid.Column="1" Click="LaunchNewTool_Click" Content="Launch New Tool" />
   </Grid>
   ```

2. **Add click handler in MainWindow.xaml.cs**:
   ```csharp
   private void LaunchNewTool_Click(object sender, RoutedEventArgs e)
   {
       string exePath = Path.Combine(_labelingEnvScripts, "newtool.exe");
       LaunchProcess(exePath, "", _baseDir);
   }
   ```

3. **Add status check in UpdateStatuses()**:
   ```csharp
   bool isNewToolRunning = IsProcessRunning("newtool");
   StatusNewTool.Fill = isNewToolRunning ? greenBrush : redBrush;
   ```

### Customizing Training Script

Extend `train.py` by adding new command-line arguments:

```python
parser.add_argument('--my-param', type=int, default=10, help='My custom parameter')
```

Or create a custom training script using the template as a base.

### Adding New Data Formats

Extend `data_utils.py` with new loader functions:

```python
def load_my_format_annotations(file_path: str) -> Dict:
    # Parse your format
    return annotation_dict
```

## Code Style Guidelines

### C# (WPF Launcher)
- Follow Microsoft C# coding conventions
- Use PascalCase for public members
- Use camelCase with underscore prefix for private fields (`_fieldName`)
- Keep methods focused and under 50 lines when possible
- Add XML documentation for public APIs
- Use `var` for obvious types, explicit types for clarity

### Python (Training Scripts)
- Follow PEP 8 style guide
- Use type hints for function signatures
- Use docstrings (Google style) for all public functions
- Keep functions pure when possible
- Prefer list comprehensions over map/filter
- Use pathlib.Path instead of os.path

## Testing

### Manual Testing Checklist

**Launcher**:
- [ ] Application starts without errors
- [ ] Status indicators update correctly
- [ ] All tool launches work
- [ ] Log capture displays output
- [ ] Help system opens documentation
- [ ] Process cleanup on exit works

**Training**:
- [ ] `train.py` runs with default arguments
- [ ] TensorBoard logs are created
- [ ] Checkpoints save correctly
- [ ] Training resumes from checkpoint

### Adding Automated Tests

For C# (future enhancement):
```csharp
// WpfLauncher.Tests/MainWindowTests.cs
[TestClass]
public class MainWindowTests
{
    [TestMethod]
    public void DetectWorkspaceRoot_WithEnvVar_ReturnsEnvPath()
    {
        // Arrange & Act & Assert
    }
}
```

For Python:
```python
# tests/test_utils.py
import pytest
from utils import load_config

def test_load_config_yaml():
    config = load_config('train_config.yaml')
    assert 'epochs' in config
```

## Building and Deployment

### Debug Build
```powershell
cd WpfLauncher
dotnet build -c Debug
```

### Release Build
```powershell
cd WpfLauncher
dotnet build -c Release
```

### Publish Self-Contained
```powershell
cd WpfLauncher
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o publish/self-contained
```

### Creating a GitHub Release
```powershell
# Tag the release
git tag -a v0.2.0 -m "Release v0.2.0"
git push origin v0.2.0

# Upload executable (requires GitHub CLI)
gh release create v0.2.0 --title "v0.2.0" --notes-file CHANGELOG.md "WpfLauncher/publish/self-contained/WpfLauncher.exe"
```

## Troubleshooting

### Common Issues

**Issue**: Launcher can't find Python environments
- **Solution**: Run `setup_envs.ps1` to create environments
- **Solution**: Set `DINOV3_ROOT` environment variable

**Issue**: CUDA not available in training
- **Solution**: Install CUDA 12.4 compatible PyTorch: `pip install torch --index-url https://download.pytorch.org/whl/cu124`
- **Solution**: Verify CUDA: `python -c "import torch; print(torch.cuda.is_available())"`

**Issue**: WebView2 not found
- **Solution**: Install WebView2 Runtime: [Download](https://developer.microsoft.com/microsoft-edge/webview2/)

**Issue**: Docker container detection not working
- **Solution**: Ensure Docker Desktop is running
- **Solution**: Check Docker CLI: `docker ps`

## Contributing

1. Create a feature branch: `git checkout -b feature/my-feature`
2. Make changes following code style guidelines
3. Test thoroughly using manual checklist
4. Commit with descriptive messages: `git commit -m "feat: add X feature"`
5. Push and create pull request

## Performance Considerations

- **Status polling interval**: Currently 2 seconds, adjust in `MainWindow` constructor if needed
- **Log buffer size**: TextBox has no limit, consider adding rotation for long-running sessions
- **Process tracking**: Tracked processes list grows unbounded, cleanup implemented on exit
- **Training batch size**: Adjust based on GPU memory (32 is safe for most models)

## Security Notes

- Command injection risk mitigated by controlled path inputs
- No user-supplied paths passed directly to cmd.exe
- Docker commands execute in known safe directories
- No network services exposed by launcher itself

## Future Enhancements

### Planned Features
- [ ] Configuration UI for appsettings.json
- [ ] Stop/Restart buttons for running processes
- [ ] Log file persistence and rotation
- [ ] Theme switcher (light/dark mode)
- [ ] Training progress visualization in launcher
- [ ] Auto-update mechanism for launcher
- [ ] Python environment verification on startup
- [ ] Integrated dataset browser

### Architecture Improvements
- [ ] Migrate to proper MVVM with ViewModels
- [ ] Add dependency injection container
- [ ] Implement proper async/await for process launches
- [ ] Add unit test coverage
- [ ] Create installer package (MSI/MSIX)

## Resources

- [.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [WPF Documentation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
- [PyTorch Tutorials](https://pytorch.org/tutorials/)
- [DINOv2 Repository](https://github.com/facebookresearch/dinov2)
- [TensorBoard Guide](https://www.tensorflow.org/tensorboard/get_started)

## Contact

For questions or support, please open an issue on GitHub.
