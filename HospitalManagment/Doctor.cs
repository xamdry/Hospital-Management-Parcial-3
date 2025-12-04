using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Hospital.Business.Services;
using Hospital.Entities;

namespace HospitalManagment
{
    public partial class Doctor : Form
    {
        private readonly MedicoService _medicoService;
        private int _medicoIdSeleccionado = 0;

        // ✅ Constructor con inyección de dependencias
        public Doctor(MedicoService medicoService)
        {
            InitializeComponent();
            _medicoService = medicoService;

            // 🎉 Suscribirse a eventos
            _medicoService.MedicoRegistrado += OnMedicoRegistrado;
        }

        // ========== MANEJADOR DE EVENTOS ==========
        private void OnMedicoRegistrado(object sender, Hospital.Business.Services.MedicoEventArgs e)
        {
            MessageBox.Show(
                $"✅ ¡Médico registrado exitosamente!\n\n" +
                $"Nombre: {e.Medico.NombreCompleto}\n" +
                $"Matrícula: {e.Medico.Matricula}\n" +
                $"Especialidad: {e.Medico.Especialidad}",
                "Registro Exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ========== CARGAR FORMULARIO ==========
        private async void Doctor_Load(object sender, EventArgs e)
        {
            await CargarMedicosAsync();
        }

        // ✅ Método asíncrono para cargar médicos
        private async Task CargarMedicosAsync()
        {
            try
            {
                var medicos = await _medicoService.ObtenerTodosAsync();
                var medicosActivos = medicos.Where(m => m.Activo).ToList();

                dataGridView1.DataSource = medicosActivos;

                // ✅ Ocultar columnas de navegación y campos no deseados
                OcultarColumnas(new[] {
                    "Citas",
                    "Departamento",
                    "Email",
                    "Direccion",
                    "DepartamentoId",
                    "Activo",
                    "FechaRegistro",
                    "FechaIngreso",
                    "Genero",
                    "Edad",
                    "Documento",
                    "Apellido",
                    "ID",
                });

                // ✅ Personalizar encabezados de columnas visibles
                PersonalizarEncabezados();

                // ✅ Ajustar ancho de columnas
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar médicos:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ✅ Método auxiliar para ocultar columnas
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

        // ✅ Método auxiliar para personalizar encabezados
        private void PersonalizarEncabezados()
        {
            var encabezados = new Dictionary<string, string>
            {
                { "NombreCompleto", "Nombre Completo" },
                { "Nombre", "Nombre" },
                { "Matricula", "DR.id" },
                { "Especialidad", "Departamento" },
                { "Telefono", "Teléfono" },
                { "TarifaConsulta", "Tarifa Consulta" },
                { "AnosServicio", "Fecha de Nacimiento" }
            };

            foreach (var encabezado in encabezados)
            {
                if (dataGridView1.Columns.Contains(encabezado.Key))
                {
                    dataGridView1.Columns[encabezado.Key].HeaderText = encabezado.Value;
                }
            }
        }

        // ========== GUARDAR MÉDICO ==========
        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show(
                        "Por favor complete los campos obligatorios:\n- Nombre (textBox2)\n- Matrícula (textBox1)",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // 📦 Crear entidad Medico
                var medico = new Hospital.Entities.Medico
                {
                    Nombre = textBox2.Text.Trim(),
                    Apellido = textBox2.Text.Trim(), // Si tienes campo separado para apellido, úsalo
                    // ✅ GENERAR DOCUMENTO ÚNICO: Matrícula + GUID corto
                    Documento = $"{textBox1.Text.Trim()}-{Guid.NewGuid().ToString().Substring(0, 8)}",
                    Matricula = textBox1.Text.Trim(),
                    Especialidad = textBox3.Text.Trim(),
                    Telefono = textBox4.Text.Trim(),
                    Email = "", // Agrega un textbox si lo necesitas
                    DepartamentoId = 1, // Aquí deberías usar un ComboBox para seleccionar departamento
                    TarifaConsulta = 0 // Agrega un textbox si lo necesitas
                };

                // 💾 Guardar usando el servicio
                var resultado = await _medicoService.RegistrarMedicoAsync(medico);

                if (resultado.EsValido)
                {
                    await CargarMedicosAsync();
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

        // ========== ACTUALIZAR MÉDICO ==========
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_medicoIdSeleccionado == 0)
                {
                    MessageBox.Show(
                        "Por favor seleccione un médico de la lista",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Obtener médico de la BD
                var medico = await _medicoService.ObtenerPorIdAsync(_medicoIdSeleccionado);

                if (medico != null)
                {
                    // Actualizar datos
                    medico.Nombre = textBox2.Text.Trim();
                    medico.Documento = textBox1.Text.Trim();
                    medico.Matricula = textBox1.Text.Trim();
                    medico.Especialidad = textBox3.Text.Trim();
                    medico.Telefono = textBox4.Text.Trim();

                    var resultado = await _medicoService.ActualizarAsync(medico);

                    if (resultado.EsValido)
                    {
                        MessageBox.Show(
                            "✅ Médico actualizado exitosamente",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        await CargarMedicosAsync();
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

        // ========== ELIMINAR MÉDICO ==========
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_medicoIdSeleccionado == 0)
                {
                    MessageBox.Show("Por favor seleccione un médico", "Advertencia");
                    return;
                }

                var confirmacion = MessageBox.Show(
                    "⚠️ ¿Está seguro que desea eliminar este médico?\n\n" +
                    "Esta acción marcará el médico como inactivo.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    bool eliminado = await _medicoService.EliminarAsync(_medicoIdSeleccionado);

                    if (eliminado)
                    {
                        MessageBox.Show(
                            "✅ Médico eliminado exitosamente",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        await CargarMedicosAsync();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("❌ No se pudo eliminar el médico", "Error");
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
            await CargarMedicosAsync();
            MessageBox.Show(
                $"📊 Total de médicos activos: {dataGridView1.Rows.Count}",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ========== BUSCAR MÉDICOS ==========
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    var termino = textBox1.Text.Trim();

                    // Búsqueda usando el servicio
                    var medicosEncontrados = await _medicoService.BuscarAsync(termino);

                    dataGridView1.DataSource = medicosEncontrados.ToList();

                    MessageBox.Show(
                        $"🔍 Búsqueda: '{termino}'\n" +
                        $"📊 Resultados: {medicosEncontrados.Count()} médicos encontrados",
                        "Búsqueda",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    await CargarMedicosAsync();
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

                    _medicoIdSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                    textBox1.Text = row.Cells["Matricula"].Value?.ToString() ?? "";
                    textBox2.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                    textBox3.Text = row.Cells["Especialidad"].Value?.ToString() ?? "";
                    textBox4.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
                    textBox5.Text = row.Cells["Fecha de Nacimiento"].Value?.ToString() ?? "";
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
            _medicoIdSeleccionado = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Focus();
        }

        // ========== CLEANUP AL CERRAR ==========
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Desuscribirse del evento para evitar memory leaks
            _medicoService.MedicoRegistrado -= OnMedicoRegistrado;
            base.OnFormClosing(e);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


























