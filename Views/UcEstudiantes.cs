using System;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Services;
using Proy1_Eq__Prob_02_05.Utils;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcEstudiantes : UserControl
    {
        private readonly ValidacionService validacionService = new ValidacionService();

        public UcEstudiantes()
        {
            InitializeComponent();
            TemaApp.PrepararVista(this);
            TemaApp.EstilizarTabla(dgvEstudiantes);
            tablaResumen.BringToFront();
        }

        private void btnAgregarEstudiante_Click(object sender, EventArgs e)
        {
            if (!validacionService.ValidarTextoObligatorio(txtCurso.Text) ||
                !validacionService.ValidarTextoObligatorio(txtGrupo.Text) ||
                !validacionService.ValidarTextoObligatorio(txtNombreEstudiante.Text) ||
                !validacionService.ValidarTextoObligatorio(txtApellidoEstudiante.Text))
            {
                Mensajes.Error("Complete el curso, grupo, nombre y apellido del estudiante.");
                return;
            }

            decimal[] notas = { nudNota1.Value, nudNota2.Value, nudNota3.Value, nudNota4.Value, nudNota5.Value };
            foreach (decimal nota in notas)
            {
                if (!validacionService.ValidarNota(nota))
                {
                    Mensajes.Error("Todas las notas deben estar entre 0 y 100.");
                    return;
                }
            }

            dgvEstudiantes.Rows.Add(dgvEstudiantes.Rows.Count + 1, txtNombreEstudiante.Text.Trim(),
                txtApellidoEstudiante.Text.Trim(), notas[0], notas[1], notas[2], notas[3], notas[4],
                "Pendiente", "Pendiente", "Sin calcular");
            lblTotalEstudiantesValor.Text = dgvEstudiantes.Rows.Count.ToString();
            txtNombreEstudiante.Clear();
            txtApellidoEstudiante.Clear();
            nudNota1.Value = nudNota2.Value = nudNota3.Value = nudNota4.Value = nudNota5.Value = 0;
            txtNombreEstudiante.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e) { Mensajes.FuncionalidadPendiente(); }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvEstudiantes.Rows.Clear();
            lblTotalEstudiantesValor.Text = "0";
            lblPromedioGeneralValor.Text = "0.00";
            lblPromedioAltoValor.Text = "0.00";
            lblEstudianteAltoValor.Text = "—";
            lblPromedioBajoValor.Text = "0.00";
            lblEstudianteBajoValor.Text = "—";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow == null) { Mensajes.Error("Seleccione un estudiante para eliminar."); return; }
            dgvEstudiantes.Rows.Remove(dgvEstudiantes.CurrentRow);
            for (int i = 0; i < dgvEstudiantes.Rows.Count; i++) dgvEstudiantes.Rows[i].Cells[0].Value = i + 1;
            lblTotalEstudiantesValor.Text = dgvEstudiantes.Rows.Count.ToString();
        }

        private void btnDatosPrueba_Click(object sender, EventArgs e) { Mensajes.FuncionalidadPendiente(); }
    }
}
