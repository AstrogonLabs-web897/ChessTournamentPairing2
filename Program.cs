using System;
namespace ChessTournamentPairing2
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            // Запускаем приложение через инфраструктуру WPF со стартовым окном StartWindow
            System.Windows.Application wpfApp = new System.Windows.Application();
            StartWindow splashScreen = new StartWindow();
            wpfApp.Run(splashScreen);
        }
    }
}