using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Forms;

namespace Proy1_Eq__Prob_02_05
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmPrincipal());
        }
    }
}
