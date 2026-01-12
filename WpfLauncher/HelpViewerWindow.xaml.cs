using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using Markdig;

namespace WpfLauncher
{
    public partial class HelpViewerWindow : Window
    {
        public HelpViewerWindow()
        {
            InitializeComponent();
        }

        public async Task LoadMarkdownAsync(string mdPath)
        {
            if (!File.Exists(mdPath)) throw new FileNotFoundException(mdPath);

            string md = await File.ReadAllTextAsync(mdPath);
            string html = Markdown.ToHtml(md);

                        // Simple HTML wrapper with some styling
                        string page = "<!doctype html>\n" +
                                "<html>\n" +
                                "<head>\n" +
                                "  <meta charset=\"utf-8\" />\n" +
                                "  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\n" +
                                "  <style>\n" +
                                "    body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial; padding:24px; background:#121212; color:#eaeaea; }\n" +
                                "    pre { background:#1e1e1e; padding:12px; overflow:auto; }\n" +
                                "    code { background:#1e1e1e; padding:2px 4px; }\n" +
                                "    h1,h2,h3 { color:#fff }\n" +
                                "    a { color:#4ea1ff }\n" +
                                "  </style>\n" +
                                "</head>\n" +
                                "<body>\n" +
                                html +
                                "\n</body>\n</html>";

            // Ensure CoreWebView2 is initialized; if it fails (runtime missing), fallback to opening the file externally
            try
            {
                if (WebView.CoreWebView2 == null)
                {
                    await WebView.EnsureCoreWebView2Async();
                }

                WebView.NavigateToString(page);
            }
            catch (Exception)
            {
                // Fallback: write the HTML to a temp file and open in default browser
                try
                {
                    string tmp = Path.Combine(Path.GetTempPath(), "DinoV3_Help.html");
                    await File.WriteAllTextAsync(tmp, page);
                    Process.Start(new ProcessStartInfo { FileName = tmp, UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to display help file: " + ex.Message, "Error");
                }
            }
        }
    }
}
