using System;
using System.Windows.Forms;
using SistemaSeguros.Forms;
using SistemaSeguros.Relatorios;

namespace SistemaSeguros
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Frm_Login());
        }
    }
}
