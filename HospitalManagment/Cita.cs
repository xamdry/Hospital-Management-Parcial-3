using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hospital.Business.Services;
using Hospital.Entities;

namespace HospitalManagment
{
    public partial class Cita : Form
    {
        private readonly CitaService _citaService;
        private readonly PacienteService _pacienteService;
        private readonly MedicoService _medicoService;
        private int _citaIdSeleccionada = 0;

        // Constructor con inyección de dependencias
        public Cita(CitaService citaService, PacienteService pacienteService, MedicoService medicoService)
        {
            InitializeComponent();
            _citaService = citaService;
            _pacienteService = pacienteService;
            _medicoService = medicoService;

            // Suscribirse a eventos de CitaService
            _citaService.CitaCreada += OnCitaCreada;
            _citaService.CitaCancelada += OnCitaCancelada;
            _citaService.CitaProximaAVencer += OnCitaProximaAVencer;
        }

        // ========== MANEJADORES DE EVENTOS ==========

        private void OnCitaCreada(object sender, CitaEventArgs e)
        {
            MessageBox.Show(
                $"✅ {e.Mensaje}\n\n" +
                $"Paciente: {e.Cita.Paciente?.NombreCompleto}\n" +
                $"Médico: {e.Cita.Medico?.NombreCompleto}\n" +
                $"Fecha: {e.Cita.FechaCita:dd/MM/yyyy HH:mm}",
                "Cita Creada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OnCitaCancelada(object sender, CitaEventArgs e)
        {
            MessageBox.Show(
                $"❌ {e.Mensaje}",
                "Cita Cancelada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void OnCitaProximaAVencer(object sender, CitaEventArgs e)
        {
            // Mostrar notificación de recordatorio
            var result = MessageBox.Show(
                $"⏰ RECORDATORIO\n\n" +
                $"{e.Mensaje}\n" +
                $"Paciente: {e.Cita.Paciente?.NombreCompleto}\n" +
                $"Médico: {e.Cita.Medico?.NombreCompleto}\n\n" +
                $"¿Desea confirmar la cita?",
                "Recordatorio de Cita",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                ConfirmarCitaAsync(e.Cita.Id);
            }
        }

        // ========== MÉTODOS DEL FORMULARIO ==========

        private async void Cita_Load(object sender, EventArgs e)
        {
            await CargarCitasAsync();
            await CargarComboBoxesAsync();

            // Verificar citas próximas al cargar
            await _citaService.VerificarCitasProximasAsync();
        }

        private async Task CargarCitasAsync()
        {
            try
            {
                var citas = await _citaService.ObtenerCitasDelDiaAsync();
                dataGridView1.DataSource = citas.ToList();

                // Personalizar columnas
                PersonalizarDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar citas: {ex.Message}", "Error");
            }
        }

        private async Task CargarComboBoxesAsync()
        {
            // Aquí puedes agregar ComboBox para seleccionar paciente y médico
            // En lugar de usar TextBox
        }

        private void PersonalizarDataGridView()
        {
            if (dataGridView1.Columns.Contains("Paciente"))
                dataGridView1.Columns["Paciente"].Visible = false;
            if (dataGridView1.Columns.Contains("Medico"))
                dataGridView1.Columns["Medico"].Visible = false;

            // Colorear filas según estado
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Estado"].Value != null)
                {
                    string estado = row.Cells["Estado"].Value.ToString();
                    switch (estado)
                    {
                        case "Pendiente":
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                            break;
                        case "Confirmada":
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                            break;
                        case "Atendida":
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                            break;
                        case "Cancelada":
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                            break;
                    }
                }
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos
                if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Por favor complete todos los campos", "Validación");
                    return;
                }

                // Buscar paciente por nombre
                var pacientes = await _pacienteService.BuscarAsync(textBox2.Text);
                var paciente = pacientes.FirstOrDefault();

                if (paciente == null)
                {
                    MessageBox.Show("Paciente no encontrado", "Error");
                    return;
                }

                // Buscar médico por nombre
                var medicos = await _medicoService.BuscarAsync(textBox3.Text);
                var medico = medicos.FirstOrDefault();

                if (medico == null)
                {
                    MessageBox.Show("Médico no encontrado", "Error");
                    return;
                }

                // Crear cita
                var nuevaCita = new Hospital.Entities.Cita
                {
                    PacienteId = paciente.Id,
                    MedicoId = medico.Id,
                    FechaCita = dateTimePicker1.Value,
                    Estado = EstadoCita.Pendiente,
                    Motivo = "Consulta general"
                };

                // Guardar usando el servicio (validaciones automáticas)
                var resultado = await _citaService.CrearCitaAsync(nuevaCita);

                if (resultado.EsValido)
                {
                    await CargarCitasAsync();
                    LimpiarCampos();
                }
                else
                {
                    string errores = string.Join("\n", resultado.Errores);
                    MessageBox.Show(errores, "Error de Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_citaIdSeleccionada == 0)
                {
                    MessageBox.Show("Seleccione una cita", "Advertencia");
                    return;
                }

                var cita = await _citaService.ObtenerPorIdAsync(_citaIdSeleccionada);

                if (cita != null)
                {
                    cita.FechaCita = dateTimePicker1.Value;
                    // Actualizar otros campos...

                    bool actualizado = await _citaService.ActualizarCitaAsync(cita);

                    if (actualizado)
                    {
                        MessageBox.Show("Cita actualizada", "Éxito");
                        await CargarCitasAsync();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_citaIdSeleccionada == 0)
                {
                    MessageBox.Show("Seleccione una cita", "Advertencia");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    "¿Está seguro que desea cancelar esta cita?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    bool cancelado = await _citaService.CancelarCitaAsync(
                        _citaIdSeleccionada,
                        "Cancelado por el usuario");

                    if (cancelado)
                    {
                        await CargarCitasAsync();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private async void btnDisplay_Click(object sender, EventArgs e)
        {
            await CargarCitasAsync();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            // Mostrar estadísticas
            var estadisticas = await _citaService.ObtenerEstadisticasAsync();

            string mensaje = "📊 ESTADÍSTICAS DE CITAS\n\n";
            foreach (var kvp in estadisticas)
            {
                mensaje += $"{kvp.Key}: {kvp.Value}\n";
            }

            MessageBox.Show(mensaje, "Estadísticas",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón para verificar citas próximas manualmente
        private async void btnVerificarProximas_Click(object sender, EventArgs e)
        {
            await _citaService.VerificarCitasProximasAsync();
        }

        private async void ConfirmarCitaAsync(int citaId)
        {
            try
            {
                var cita = await _citaService.ObtenerPorIdAsync(citaId);
                if (cita != null)
                {
                    cita.Estado = EstadoCita.Confirmada;
                    await _citaService.ActualizarCitaAsync(cita);
                    await CargarCitasAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al confirmar: {ex.Message}", "Error");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                _citaIdSeleccionada = Convert.ToInt32(row.Cells["Id"].Value);

                // Cargar datos en los controles
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["FechaCita"].Value);
                // ... otros campos
            }
        }

        private void LimpiarCampos()
        {
            _citaIdSeleccionada = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Now.AddDays(1);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd-MM-yyyy HH:mm";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = " ";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desuscribirse de eventos
            _citaService.CitaCreada -= OnCitaCreada;
            _citaService.CitaCancelada -= OnCitaCancelada;
            _citaService.CitaProximaAVencer -= OnCitaProximaAVencer;

            base.OnFormClosing(e);
        }
    }
}