using System;
using System.IO;
using System.Windows;
using System.Diagnostics;

namespace WpfLauncher
{
    public partial class HelpListWindow : Window
    {
        private readonly string _helpDir;

        public HelpListWindow(string helpDir)
        {
            if (string.IsNullOrEmpty(helpDir))
                throw new ArgumentNullException(nameof(helpDir), "Help directory path cannot be null or empty.");
            
            InitializeComponent();
            _helpDir = helpDir;
            LoadFiles();
        }

        private void LoadFiles()
        {
            try
            {
                if (!Directory.Exists(_helpDir)) return;
                var files = Directory.GetFiles(_helpDir, "*.md");
                foreach (var f in files)
                {
                    HelpFilesList.Items.Add(new FileInfo(f));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load help files: " + ex.Message, "Error");
            }
        }

        private async void Open_Click(object sender, RoutedEventArgs e)
        {
            if (HelpFilesList.SelectedItem is FileInfo fi)
            {
                try
                {
                    var viewer = new HelpViewerWindow();
                    viewer.Owner = this.Owner ?? this;
                    viewer.Show(); // Show window first so user sees it's loading
                    await viewer.LoadMarkdownAsync(fi.FullName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open file: {ex.Message}\n\nFile: {fi.FullName}\n\nStack trace:\n{ex.StackTrace}", 
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a help file from the list first.", "No File Selected");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
