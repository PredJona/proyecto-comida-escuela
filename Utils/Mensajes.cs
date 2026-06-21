using System.Windows.Forms;

namespace Proy1_Eq__Prob_02_05.Utils
{
    public static class Mensajes
    {
        public static void Informacion(string mensaje) { MessageBox.Show(mensaje, "Sistema académico", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        public static void Error(string mensaje) { MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        public static void FuncionalidadPendiente() { Informacion("Funcionalidad pendiente de implementar"); }
    }
}
