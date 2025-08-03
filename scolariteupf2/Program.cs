using System;
using System.Windows.Forms;
using scolariteupf2.VIEWS;

namespace scolariteupf2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin()); // ou FormLogin ou autre
        }
    }
}
