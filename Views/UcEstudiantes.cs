using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Proy1_Eq__Prob_02_05.Models;
using Proy1_Eq__Prob_02_05.Services;
using Proy1_Eq__Prob_02_05.Utils;

namespace Proy1_Eq__Prob_02_05.Views
{
    public partial class UcEstudiantes : UserControl
    {
        private readonly ValidacionService validacionService = new ValidacionService();
        private readonly EstudianteService estudianteService = new EstudianteService();
        private List<Estudiante> estudiantes => RepositorioDatos.Estudiantes;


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

            var estudiante = new Estudiante(
                txtNombreEstudiante.Text.Trim(),
                txtApellidoEstudiante.Text.Trim(),
                nudNota1.Value, nudNota2.Value, nudNota3.Value, nudNota4.Value, nudNota5.Value);

            if (!estudianteService.ValidarNotas(estudiante))
            {
                Mensajes.Error("Todas las notas deben estar entre 0 y 100.");
                return;
            }

            estudiantes.Add(estudiante);

            dgvEstudiantes.Rows.Add(estudiantes.Count, estudiante.Nombre, estudiante.Apellido,
                estudiante.Nota1, estudiante.Nota2, estudiante.Nota3, estudiante.Nota4, estudiante.Nota5,
                "Pendiente", "Pendiente", "Sin calcular");

            lblTotalEstudiantesValor.Text = estudiantes.Count.ToString();
            txtNombreEstudiante.Clear();
            txtApellidoEstudiante.Clear();
            nudNota1.Value = nudNota2.Value = nudNota3.Value = nudNota4.Value = nudNota5.Value = 0;
            txtNombreEstudiante.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (estudiantes.Count == 0)
            {
                Mensajes.Error("Agregue al menos un estudiante para calcular promedios.");
                return;
            }

            // Paso 1: promedio individual de cada estudiante (promedio de sus 5 notas)
            foreach (var estudiante in estudiantes)
            {
                estudiante.Promedio = estudianteService.CalcularPromedio(estudiante);
            }

            // Paso 2: promedio general = promedio de los promedios individuales
            decimal promedioGeneral = estudianteService.CalcularPromedioGeneral(estudiantes);

            // Paso 3: desviación de cada estudiante y su estado
            foreach (var estudiante in estudiantes)
            {
                estudiante.Desviacion = estudianteService.CalcularDesviacion(estudiante.Promedio, promedioGeneral);
                estudiante.Estado = estudiante.Promedio >= 71 ? "Aprobado" : "Reprobado";
            }

            // Paso 4: estudiante con promedio más alto y más bajo
            Estudiante estudianteAlto = estudianteService.ObtenerPromedioMasAlto(estudiantes);
            Estudiante estudianteBajo = estudianteService.ObtenerPromedioMasBajo(estudiantes);

            // Paso 5: refrescar el grid con los datos ya calculados
            for (int i = 0; i < estudiantes.Count; i++)
            {
                var estudiante = estudiantes[i];
                var fila = dgvEstudiantes.Rows[i];
                fila.Cells["colPromedio"].Value = estudiante.Promedio.ToString("0.00");
                fila.Cells["colDesviacion"].Value = estudiante.Desviacion.ToString("+0.00;-0.00;0.00");
                fila.Cells["colEstado"].Value = estudiante.Estado;
            }

            // Paso 6: actualizar las cards del resumen
            lblPromedioGeneralValor.Text = promedioGeneral.ToString("0.00");
            lblPromedioAltoValor.Text = estudianteAlto.Promedio.ToString("0.00");
            lblEstudianteAltoValor.Text = estudianteAlto.NombreCompleto;
            lblPromedioBajoValor.Text = estudianteBajo.Promedio.ToString("0.00");
            lblEstudianteBajoValor.Text = estudianteBajo.NombreCompleto;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            estudiantes.Clear();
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

            int indice = dgvEstudiantes.CurrentRow.Index;
            estudiantes.RemoveAt(indice);
            dgvEstudiantes.Rows.Remove(dgvEstudiantes.CurrentRow);

            for (int i = 0; i < dgvEstudiantes.Rows.Count; i++) dgvEstudiantes.Rows[i].Cells[0].Value = i + 1;
            lblTotalEstudiantesValor.Text = estudiantes.Count.ToString();
        }

        private void btnDatosPrueba_Click(object sender, EventArgs e) { Mensajes.FuncionalidadPendiente(); }
    }
}