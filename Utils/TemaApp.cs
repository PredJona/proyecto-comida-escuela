using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Proy1_Eq__Prob_02_05.Utils
{
    public static class TemaApp
    {
        public static readonly Color Fondo = Color.FromArgb(15, 23, 42);
        public static readonly Color Lateral = Color.FromArgb(17, 24, 39);
        public static readonly Color Tarjeta = Color.FromArgb(30, 41, 59);
        public static readonly Color Azul = Color.FromArgb(37, 99, 235);
        public static readonly Color Cyan = Color.FromArgb(6, 182, 212);
        public static readonly Color Verde = Color.FromArgb(34, 197, 94);
        public static readonly Color Amarillo = Color.FromArgb(250, 204, 21);
        public static readonly Color Rojo = Color.FromArgb(239, 68, 68);
        public static readonly Color Texto = Color.FromArgb(248, 250, 252);
        public static readonly Color TextoSecundario = Color.FromArgb(203, 213, 225);

        public static void PrepararFormulario(Form form)
        {
            form.BackColor = Fondo;
            form.Font = new Font("Segoe UI", 9F);
            form.ForeColor = Texto;
            EstilizarRecursivo(form.Controls);
        }

        public static void PrepararVista(UserControl vista)
        {
            vista.BackColor = Fondo;
            vista.Font = new Font("Segoe UI", 9F);
            vista.ForeColor = Texto;
            EstilizarRecursivo(vista.Controls);
        }

        private static void EstilizarRecursivo(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is TextBox || control is ComboBox || control is NumericUpDown)
                {
                    control.BackColor = Color.FromArgb(51, 65, 85);
                    control.ForeColor = Texto;
                }
                IconButton iconButton = control as IconButton;
                if (iconButton != null)
                {
                    iconButton.FlatStyle = FlatStyle.Flat;
                    iconButton.FlatAppearance.BorderSize = 0;
                    iconButton.ForeColor = Texto;
                    iconButton.IconColor = Texto;
                    iconButton.Cursor = Cursors.Hand;
                }
                if (control.HasChildren) EstilizarRecursivo(control.Controls);
            }
        }

        public static void EstilizarTabla(DataGridView tabla)
        {
            tabla.BackgroundColor = Tarjeta;
            tabla.BorderStyle = BorderStyle.None;
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Texto;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            tabla.DefaultCellStyle.BackColor = Tarjeta;
            tabla.DefaultCellStyle.ForeColor = Texto;
            tabla.DefaultCellStyle.SelectionBackColor = Azul;
            tabla.DefaultCellStyle.SelectionForeColor = Texto;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(39, 52, 72);
            tabla.GridColor = Color.FromArgb(71, 85, 105);
            tabla.RowHeadersVisible = false;
        }
    }
}
