using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hospital.Business.Services;
using Hospital.Entities;
using System.Collections.Generic;

namespace HospitalManagment
{
    public partial class Patient : Form
    {
        private readonly PacienteService _pacienteService;
        private int _pacienteIdSeleccionado = 0;

        // Constructor con inyección de dependencias
        public Patient(PacienteService pacienteService)
        {
            InitializeComponent();
            _pacienteService = pacienteService;

            // Suscribirse al evento de paciente registrado
            _pacienteService.PacienteRegistrado += OnPacienteRegistrado;
        }

        // ========== MANEJADOR DE EVENTOS ==========
        private void OnPacienteRegistrado(object sender, Hospital.Business.Services.PacienteEventArgs e)
        {
            MessageBox.Show(
                $"✅ ¡Paciente registrado exitosamente!\n\n" +
                $"Nombre: {e.Paciente.NombreCompleto}\n" +
                $"Documento: {e.Paciente.Documento}",
                "Registro Exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ========== CARGAR FORMULARIO ==========
        private async void Patient_Load(object sender, EventArgs e)
        {
            await CargarPacientesAsync();
        }

        // Método asíncrono para cargar pacientes con columnas ocultas
        private async Task CargarPacientesAsync()
        {
            try
            {
                // Usar LINQ para filtrar pacientes activos
                var pacientes = await _pacienteService.ObtenerTodosAsync();
                var pacientesActivos = pacientes.Where(p => p.Activo).ToList();

                dataGridView1.DataSource = pacientesActivos;

                // Ocultar columnas no deseadas
                OcultarColumnas(new[] {
                    "Citas",
                    "Pagos",
                    "GrupoSanguineo",
                    "FechaRegistro",
                    "Alergias",
                    "HistorialMedico",
                    "Edad",
                    "Id",
                    "Apellido",
                    "Activo",
                    "FechaNacimiento" 
                });

                // Personalizar encabezados de columnas visibles
                PersonalizarEncabezados();

                //  Ajustar ancho de columnas
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar pacientes:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //  Método auxiliar para ocultar columnas
        private void OcultarColumnas(string[] nombreColumnas)
        {
            foreach (var nombreColumna in nombreColumnas)
            {
                if (dataGridView1.Columns.Contains(nombreColumna))
                {
                    dataGridView1.Columns[nombreColumna].Visible = false;
                }
            }
        }

        //  Método auxiliar para personalizar encabezados
        private void PersonalizarEncabezados()
        {
            var encabezados = new Dictionary<string, string>
            {
                { "NombreCompleto", "Nombre Completo" },
                { "Nombre", "Nombre" },
                { "Documento", "Paciente ID" },
                { "Genero", "Género" },
                { "Email", "Email" },
                { "Direccion", "Dirección" },
                { "Telefono", "Teléfono" }
            };

            foreach (var encabezado in encabezados)
            {
                if (dataGridView1.Columns.Contains(encabezado.Key))
                {
                    dataGridView1.Columns[encabezado.Key].HeaderText = encabezado.Value;
                }
            }
        }

        // ========== GUARDAR PACIENTE ==========
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show(
                        "Por favor complete los campos:\n- Nombre (textBox2)\n- Documento (textBox1)",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                //  Crear entidad Paciente usando las clases nuevas
                var paciente = new Hospital.Entities.Paciente
                {
                    Nombre = textBox2.Text.Trim(),
                    Apellido = textBox2.Text.Trim(), // Si tienes campo separado, úsalo
                    Documento = textBox1.Text.Trim(),
                    Genero = textBox3.Text.Trim(),
                    Email = textBox4.Text.Trim(),
                    Direccion = textBox5.Text.Trim(),
                    Telefono = textBox6.Text.Trim()
                };

                //  Guardar usando el servicio (con validaciones automáticas)
                var resultado = await _pacienteService.RegistrarPacienteAsync(paciente);

                if (resultado.EsValido)
                {
                    await CargarPacientesAsync();
                    LimpiarCampos();
                }
                else
                {
                    // Mostrar errores de validación
                    string mensajeError = string.Join("\n", resultado.Errores);
                    MessageBox.Show(
                        $"❌ Errores de validación:\n\n{mensajeError}",
                        "Error de Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error inesperado al guardar:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ========== ACTUALIZAR PACIENTE ==========
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_pacienteIdSeleccionado == 0)
                {
                    MessageBox.Show(
                        "Por favor seleccione un paciente de la lista haciendo clic en una fila",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Obtener paciente de la BD
                var paciente = await _pacienteService.ObtenerPorIdAsync(_pacienteIdSeleccionado);

                if (paciente != null)
                {
                    // Actualizar datos
                    paciente.Nombre = textBox2.Text.Trim();
                    paciente.Documento = textBox1.Text.Trim();
                    paciente.Genero = textBox3.Text.Trim();
                    paciente.Email = textBox4.Text.Trim();
                    paciente.Direccion = textBox5.Text.Trim();
                    paciente.Telefono = textBox6.Text.Trim();

                    var resultado = await _pacienteService.ActualizarAsync(paciente);

                    if (resultado.EsValido)
                    {
                        MessageBox.Show(
                            "✅ Paciente actualizado exitosamente",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        await CargarPacientesAsync();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show(
                            $"❌ Errores:\n\n{string.Join("\n", resultado.Errores)}",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar:\n{ex.Message}", "Error");
            }
        }

        // ========== ELIMINAR PACIENTE ==========
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_pacienteIdSeleccionado == 0)
                {
                    MessageBox.Show("Por favor seleccione un paciente", "Advertencia");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    "⚠️ ¿Está seguro que desea eliminar este paciente?\n\n" +
                    "Esta acción marcará el paciente como inactivo.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    bool eliminado = await _pacienteService.EliminarAsync(_pacienteIdSeleccionado);

                    if (eliminado)
                    {
                        MessageBox.Show(
                            "✅ Paciente eliminado exitosamente",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        await CargarPacientesAsync();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("❌ No se pudo eliminar el paciente", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar:\n{ex.Message}", "Error");
            }
        }

        // ========== MOSTRAR TODOS ==========
        private async void btnDisplay_Click(object sender, EventArgs e)
        {
            await CargarPacientesAsync();
            MessageBox.Show(
                $"📊 Total de pacientes activos: {dataGridView1.Rows.Count}",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ========== BUSCAR PACIENTES ==========
        //  Demuestra: LINQ para búsquedas
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    var termino = textBox1.Text.Trim();

                    // Búsqueda usando el servicio (que usa LINQ internamente)
                    var pacientesEncontrados = await _pacienteService.BuscarAsync(termino);

                    dataGridView1.DataSource = pacientesEncontrados.ToList();

                    // Volver a ocultar columnas después de la búsqueda
                    OcultarColumnas(new[] {
                        "Citas", "Pagos", "GrupoSanguineo", "FechaRegistro",
                        "Alergias", "HistorialMedico", "Edad", "Id", "Apellido", "Activo", "Fecha"
                    });

                    MessageBox.Show(
                        $"🔍 Búsqueda: '{termino}'\n" +
                        $"📊 Resultados: {pacientesEncontrados.Count()} pacientes encontrados",
                        "Búsqueda",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    await CargarPacientesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda:\n{ex.Message}", "Error");
            }
        }

        // ========== SELECCIÓN EN DATAGRIDVIEW ==========
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Como ocultamos Id, necesitamos buscarlo aunque no sea visible
                    if (row.Cells["Id"] != null)
                    {
                        _pacienteIdSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                    }

                    textBox1.Text = row.Cells["Documento"].Value?.ToString() ?? "";
                    textBox2.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                    textBox3.Text = row.Cells["Genero"].Value?.ToString() ?? "";
                    textBox4.Text = row.Cells["Email"].Value?.ToString() ?? "";
                    textBox5.Text = row.Cells["Direccion"].Value?.ToString() ?? "";
                    textBox6.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar:\n{ex.Message}", "Error");
            }
        }

        // ========== MÉTODOS AUXILIARES ==========
        private void LimpiarCampos()
        {
            _pacienteIdSeleccionado = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox1.Focus();
        }

        // ========== CLEANUP AL CERRAR ==========
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desuscribirse del evento para evitar memory leaks
            _pacienteService.PacienteRegistrado -= OnPacienteRegistrado;
            base.OnFormClosing(e);
        }
    }
}













