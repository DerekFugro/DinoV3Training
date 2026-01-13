using System.Windows;
using System;
using System.Diagnostics;


namespace WpfLauncher
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var ex = e.ExceptionObject as Exception;
                Debug.WriteLine("Unhandled domain exception: " + ex?.ToString());
            }
            catch { }
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                Debug.WriteLine("Dispatcher unhandled exception: " + e.Exception.ToString());
                MessageBox.Show($"Application error:\n{e.Exception.Message}\n\nStack trace:\n{e.Exception.StackTrace}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch { }
            // Prevent default crash dialog so the launcher stays open
            e.Handled = true;
        }
    }
}
