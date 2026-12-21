using System;
using System.Windows.Forms;

namespace AHeadLib.Net
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LocalizationManager.Initialize();
            Application.Run(new MainForm());
        }
    }
}
