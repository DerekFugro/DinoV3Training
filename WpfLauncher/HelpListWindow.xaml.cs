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
                    await viewer.LoadMarkdownAsync(fi.FullName);
                    viewer.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to open file: " + ex.Message, "Error");
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
