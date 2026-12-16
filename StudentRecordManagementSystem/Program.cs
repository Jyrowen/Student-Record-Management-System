using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            AppLogger.Log("INFO", "Application started.");

            using var login = new LoginForm();

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(
                    new Form1(login.SignedInUsername));
                AppLogger.Log("INFO", "Application closed.");
            }
        }
    }
}

