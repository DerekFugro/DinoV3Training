using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfLauncher
{
    public partial class MainWindow : Window
    {
        private readonly string _baseDir;
        private readonly string _labelingEnvScripts;
        private readonly string _dinoEnvScripts;
        private readonly DispatcherTimer _statusTimer;
        // Keep track of started processes for future stop support
        private readonly System.Collections.Generic.List<Process> _trackedProcesses = new System.Collections.Generic.List<Process>();

        public MainWindow()
        {
            InitializeComponent();
            
            // Use environment variable if set, otherwise try to detect workspace root, finally fallback to default
            _baseDir = DetectWorkspaceRoot();
            _labelingEnvScripts = Path.Combine(_baseDir, @"labeling_env\Scripts");
            _dinoEnvScripts = Path.Combine(_baseDir, @"dino_env\Scripts");

            // Setup timer for every 2 seconds
            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(2);
            _statusTimer.Tick += StatusTimer_Tick;
            _statusTimer.Start();
            
            // Cleanup timer and processes on window close
            Closed += (s, e) =>
            {
                _statusTimer.Stop();
                CleanupProcesses();
            };
        }

        private void StatusTimer_Tick(object? sender, EventArgs? e)
        {
            UpdateStatuses();
        }

        private string DetectWorkspaceRoot()
        {
            // 1. Check environment variable
            string? envRoot = Environment.GetEnvironmentVariable("DINOV3_ROOT");
            if (!string.IsNullOrEmpty(envRoot) && Directory.Exists(envRoot))
                return envRoot;

            // 2. Try to detect based on executable location (for published builds)
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string? checkDir = exeDir;
            for (int i = 0; i < 3; i++) // Check up to 3 levels up
            {
                if (checkDir == null) break;
                // Look for marker files/folders that indicate workspace root
                if (Directory.Exists(Path.Combine(checkDir, "WpfLauncher")) &&
                    File.Exists(Path.Combine(checkDir, "DinoV3Training.sln")))
                {
                    return checkDir;
                }
                checkDir = Directory.GetParent(checkDir)?.FullName;
            }

            // 3. Fallback to hardcoded default
            return @"G:\DinoV3Training";
        }

        private void CleanupProcesses()
        {
            foreach (var proc in _trackedProcesses.ToArray())
            {
                try
                {
                    if (!proc.HasExited)
                    {
                        // Give processes a chance to exit gracefully
                        proc.CloseMainWindow();
                    }
                }
                catch { /* Process may have already exited */ }
            }
            _trackedProcesses.Clear();
        }

        private void UpdateStatuses()
        {
            // Green = #FF00FF00, Red = #FFFF0000
            var greenBrush = new SolidColorBrush(Colors.LimeGreen);
            var redBrush = new SolidColorBrush(Colors.Red);

            // 1. LabelImg (Process Name: labelImg)
            bool isLabelImgRunning = IsProcessRunning("labelImg");
            StatusLabelImg.Fill = isLabelImgRunning ? greenBrush : redBrush;

            // 2. TensorBoard (Process Name: tensorboard)
            // It might run as python, but the wrapper exe usually exists. 
            // Also check port 6006 as a backup.
            bool isTensorBoardRunning = IsProcessRunning("tensorboard") || IsPortOpen(6006);
            StatusTensorBoard.Fill = isTensorBoardRunning ? greenBrush : redBrush;

            // 3. Label Studio (Process Name: label-studio or python port 8080)
            bool isLabelStudioProcess = IsProcessRunning("label-studio");
            bool isPort8080 = IsPortOpen(8080);
            
            // 4. CVAT (Docker container check)
            bool isCvatRunning = IsDockerContainerRunning("cvat");
            
            // If the process is clearly visible, mark it. 
            // If port 8080 is open, it's either Label Studio or CVAT.
            // We'll prioritize Label Studio if the process is found.
            if (isLabelStudioProcess)
            {
                StatusLabelStudio.Fill = greenBrush;
                StatusCvat.Fill = isCvatRunning ? greenBrush : redBrush;
            }
            else
            {
                StatusLabelStudio.Fill = redBrush;
                
                // If Label Studio is NOT running, check CVAT more thoroughly
                if (isCvatRunning)
                {
                    StatusCvat.Fill = greenBrush;
                }
                else if (isPort8080)
                {
                    // Port is open but we can't determine which service - mark CVAT as uncertain
                    StatusCvat.Fill = new SolidColorBrush(Colors.Orange);
                }
                else
                {
                    StatusCvat.Fill = redBrush;
                }
            }
        }

        private bool IsProcessRunning(string processName)
        {
            return Process.GetProcessesByName(processName).Length > 0;
        }

        private bool IsPortOpen(int port)
        {
            IPGlobalProperties ipGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
            var listeners = ipGlobalProperties.GetActiveTcpListeners();
            return listeners.Any(l => l.Port == port);
        }

        private bool IsDockerContainerRunning(string containerNamePrefix)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "docker",
                    Arguments = "ps --format \"{{.Names}}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };
                using (var proc = Process.Start(psi))
                {
                    if (proc == null) return false;
                    string output = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit();
                    return output.Contains(containerNamePrefix, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                return false;
            }
        }

        private void LaunchLabelImg_Click(object sender, RoutedEventArgs e)
        {
            string exePath = Path.Combine(_labelingEnvScripts, "labelImg.exe");
            string dataDir = Path.Combine(_baseDir, "datasets");
            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            LaunchProcess(exePath, $"\"{dataDir}\"", _baseDir);
        }

        private void LaunchLabelStudio_Click(object sender, RoutedEventArgs e)
        {
            string exePath = Path.Combine(_labelingEnvScripts, "label-studio.exe");
            LaunchProcess(exePath, "start", _baseDir);
        }

        private void StartCvat_Click(object sender, RoutedEventArgs e)
        {
            string cvatDir = Path.Combine(_baseDir, "cvat");
            if (Directory.Exists(cvatDir))
            {
               var psi = new ProcessStartInfo
               {
                   FileName = "cmd.exe",
                   Arguments = "/k docker compose up -d",
                   WorkingDirectory = cvatDir,
                   UseShellExecute = true
               };
               try { Process.Start(psi); }
               catch (Exception ex) { MessageBox.Show("Failed to start CVAT docker command: " + ex.Message); }
            }
            else
            {
                MessageBox.Show($"CVAT directory not found at {cvatDir}", "Error");
            }
        }

        private void OpenDashboard_Click(object sender, RoutedEventArgs e)
        {
            string exePath = Path.Combine(_dinoEnvScripts, "tensorboard.exe");
            string logDir = Path.Combine(_baseDir, "runs"); 
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);
            LaunchProcessWithLogging(exePath, $"--logdir=\"{logDir}\"", _baseDir);
        }

        private void ClearLogs_Click(object sender, RoutedEventArgs e)
        {
            LogTextBox.Clear();
        }

        private void OpenDocs_Click(object sender, RoutedEventArgs e)
        {
            // Prefer an in-repo helpfile for LabelImg if present, otherwise fallback to README.md or a web docs URL
            string helpFile = Path.Combine(_baseDir, "Helpfiles", "LabelImg_Help.md");
            string readme = Path.Combine(_baseDir, "README.md");
            try
            {
                if (File.Exists(helpFile))
                {
                    Process.Start(new ProcessStartInfo { FileName = helpFile, UseShellExecute = true });
                }
                else if (File.Exists(readme))
                {
                    Process.Start(new ProcessStartInfo { FileName = readme, UseShellExecute = true });
                }
                else
                {
                    // No local documentation found; inform user
                    MessageBox.Show("No documentation found locally. Please check the 'Helpfiles' directory.", "Documentation Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open documentation: {ex.Message}", "Error");
            }
        }

        private void OpenWorkspace_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = _baseDir, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open workspace folder: {ex.Message}", "Error");
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "(unknown)";
                MessageBox.Show($"DinoV3 Launcher\nVersion: {version}\nPath: {exePath}", "About DinoV3 Launcher");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to show About: {ex.Message}", "Error");
            }
        }

        private void OpenHelpFiles_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string helpDir = Path.Combine(_baseDir, "Helpfiles");
                var w = new HelpListWindow(helpDir);
                w.Owner = this;
                w.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Help Files window: {ex.Message}", "Error");
            }
        }

        private void HelpCommand_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            try
            {
                // Create safe RoutedEventArgs to forward to the existing handler
                var args = new RoutedEventArgs();
                OpenHelpFiles_Click(this, args);
            }
            catch { }
        }

        private void OpenBrowser8080_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "http://localhost:8080",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open browser: {ex.Message}", "Error");
            }
        }

        private void LaunchProcess(string fileName, string arguments, string workingDir)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    MessageBox.Show($"Executable not found:\n{fileName}", "Error");
                    return;
                }

                // Wrap in cmd.exe /k to ensure a visible process window
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/k \"\"{fileName}\" {arguments}\"",
                    WorkingDirectory = workingDir,
                    UseShellExecute = true,
                    CreateNoWindow = false
                };
                Process.Start(psi);
                
                // Force an immediate update
                UpdateStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to launch process:\n{ex.Message}", "Error");
            }
        }

        // Launch a process and capture stdout/stderr into the LogTextBox.
        private void LaunchProcessWithLogging(string fileName, string arguments, string workingDir)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    MessageBox.Show($"Executable not found:\n{fileName}", "Error");
                    return;
                }

                var psi = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = workingDir,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = false
                };

                var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };

                // Capture stable info to avoid closure/race issues
                string procFile = psi.FileName;

                proc.OutputDataReceived += (s, e) =>
                {
                    try { if (e.Data != null) AppendLog($"[OUT] {e.Data}"); }
                    catch { /* swallow to avoid crashing the app */ }
                };

                proc.ErrorDataReceived += (s, e) =>
                {
                    try { if (e.Data != null) AppendLog($"[ERR] {e.Data}"); }
                    catch { /* swallow to avoid crashing the app */ }
                };

                proc.Exited += (s, e) =>
                {
                    try
                    {
                        int exitCode = 0;
                        try { exitCode = proc.HasExited ? proc.ExitCode : 0; } catch { }
                        AppendLog($"[EXIT] Process exited: {procFile} (code {exitCode})");
                        // Ensure we update tracked processes and UI on the UI thread
                        try
                        {
                            Dispatcher.Invoke(() =>
                            {
                                _trackedProcesses.Remove(proc);
                                UpdateStatuses();
                            });
                        }
                        catch { }
                    }
                    catch { /* swallow outer exceptions */ }
                };

                bool started = proc.Start();
                if (started)
                {
                    _trackedProcesses.Add(proc);
                    proc.BeginOutputReadLine();
                    proc.BeginErrorReadLine();
                    AppendLog($"[START] {proc.StartInfo.FileName} {proc.StartInfo.Arguments}");
                }

                UpdateStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to launch process with logging:\n{ex.Message}", "Error");
            }
        }

        // Thread-safe append into the log TextBox
        private void AppendLog(string text)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => AppendLog(text));
                return;
            }

            LogTextBox.AppendText(text + Environment.NewLine);
            LogTextBox.ScrollToEnd();
        }
    }
}
