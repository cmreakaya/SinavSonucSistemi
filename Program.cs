using System;
using System.Windows.Forms;
using SinavSonucSistemi.Forms;

namespace SinavSonucSistemi
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GirisForm());
        }
    }
}
