using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BikeStore
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += (sender, args) =>
                {
                    Classes.ErrorLogRepository.LogException(args.Exception, "Program.ThreadException");
                    MessageBox.Show("An unexpected error occurred. Please restart the application.",
                        "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                };
                AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
                {
                    var exception = args.ExceptionObject as Exception;
                    if (exception != null)
                        Classes.ErrorLogRepository.LogException(exception, "Program.UnhandledException");
                };
                Application.Run(new frmLogin());
            }
            catch (Exception ex)
            {
                Classes.ErrorLogRepository.LogException(ex, "Program.Main");
                MessageBox.Show("Unable to start or continue the application.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
