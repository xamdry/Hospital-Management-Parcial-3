using Hospital.Business.Services;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HospitalManagment
{
    public partial class FormReportes : Form
    {
        private readonly ReporteService _reporteService;
        private readonly CitaService _citaService;
        private readonly PacienteService _pacienteService;

        public FormReportes(
            ReporteService reporteService,
            CitaService citaService,
            PacienteService pacienteService)
        {
            InitializeComponent();
            _reporteService = reporteService;
            _citaService = citaService;
            _pacienteService = pacienteService;
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            // Configurar DateTimePickers
            dateTimePickerInicio.Value = DateTime.Now.AddMonths(-1);
            dateTimePickerFin.Value = DateTime.Now;
        }

        // Botón para exportar citas a CSV
        private async void btnExportarCitasCSV_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Archivos CSV (*.csv)|*.csv",
                    FileName = $"Citas_{DateTime.Now:yyyyMMdd}.csv",
                    Title = "Guardar Reporte de Citas"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Mostrar indicador de carga
                    lblEstado.Text = "Exportando...";
                    lblEstado.Visible = true;
                    progressBar1.Visible = true;

                    DateTime fechaInicio = dateTimePickerInicio.Value;
                    DateTime fechaFin = dateTimePickerFin.Value;

                    // Exportar usando el servicio (async/await)
                    bool exito = await _reporteService.ExportarCitasACsvAsync(
                        fechaInicio,
                        fechaFin,
                        saveDialog.FileName);

                    progressBar1.Visible = false;

                    if (exito)
                    {
                        lblEstado.Text = "✅ Exportación exitosa";

                        var resultado = MessageBox.Show(
                            $"Archivo exportado exitosamente en:\n{saveDialog.FileName}\n\n" +
                            $"¿Desea abrir el archivo?",
                            "Exportación Exitosa",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (resultado == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start("notepad.exe", saveDialog.FileName);
                        }
                    }
                    else
                    {
                        lblEstado.Text = "❌ Error en la exportación";
                        MessageBox.Show("Error al exportar el archivo", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón para generar reporte financiero
        private async void btnReporteFinanciero_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaInicio = dateTimePickerInicio.Value;
                DateTime fechaFin = dateTimePickerFin.Value;

                lblEstado.Text = "Generando reporte...";
                lblEstado.Visible = true;

                var reporte = await _reporteService.GenerarReporteFinancieroAsync(
                    fechaInicio,
                    fechaFin);

                // Mostrar resultados en un RichTextBox
                richTextBoxReporte.Clear();
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n");
                richTextBoxReporte.AppendText("      REPORTE FINANCIERO\n");
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n\n");
                richTextBoxReporte.AppendText($"Período: {fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}\n\n");
                richTextBoxReporte.AppendText($"💰 Total Ingresos: ${reporte.TotalIngresos:N2}\n\n");
                richTextBoxReporte.AppendText("Desglose por Método de Pago:\n");
                richTextBoxReporte.AppendText("───────────────────────────────────────\n");

                foreach (var kvp in reporte.IngresoPorMetodo)
                {
                    richTextBoxReporte.AppendText($"  • {kvp.Key,-15}: ${kvp.Value:N2}\n");
                }

                richTextBoxReporte.AppendText("\n═══════════════════════════════════════\n");

                lblEstado.Text = "✅ Reporte generado";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        // Botón para ver estadísticas de citas
        private async void btnEstadisticasCitas_Click(object sender, EventArgs e)
        {
            try
            {
                var estadisticas = await _citaService.ObtenerEstadisticasAsync();

                richTextBoxReporte.Clear();
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n");
                richTextBoxReporte.AppendText("   ESTADÍSTICAS DE CITAS\n");
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n\n");

                foreach (var kvp in estadisticas.OrderByDescending(x => x.Value))
                {
                    richTextBoxReporte.AppendText($"  📊 {kvp.Key,-15}: {kvp.Value} citas\n");
                }

                richTextBoxReporte.AppendText("\n═══════════════════════════════════════\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        // Botón para estadísticas de pacientes
        private async void btnEstadisticasPacientes_Click(object sender, EventArgs e)
        {
            try
            {
                var estadisticas = await _pacienteService.ObtenerEstadisticasAsync();

                richTextBoxReporte.Clear();
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n");
                richTextBoxReporte.AppendText("   ESTADÍSTICAS DE PACIENTES\n");
                richTextBoxReporte.AppendText("═══════════════════════════════════════\n\n");
                richTextBoxReporte.AppendText($"👥 Total Pacientes: {estadisticas.TotalPacientes}\n\n");
                richTextBoxReporte.AppendText($"♂️  Masculinos: {estadisticas.PacientesMasculinos}\n");
                richTextBoxReporte.AppendText($"♀️  Femeninos: {estadisticas.PacientesFemeninos}\n\n");
                richTextBoxReporte.AppendText($"📈 Edad Promedio: {estadisticas.EdadPromedio:F1} años\n");
                richTextBoxReporte.AppendText("\n═══════════════════════════════════════\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        // Botón para guardar reporte como archivo de texto
        private void btnGuardarReporte_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Archivos de texto (*.txt)|*.txt",
                    FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                    Title = "Guardar Reporte"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveDialog.FileName, richTextBoxReporte.Text);
                    MessageBox.Show("Reporte guardado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error");
            }
        }

        // Método para exportar citas del día a CSV automáticamente
        private async void btnExportarHoy_Click(object sender, EventArgs e)
        {
            try
            {
                string carpetaReportes = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "HospitalReportes");

                if (!Directory.Exists(carpetaReportes))
                {
                    Directory.CreateDirectory(carpetaReportes);
                }

                string archivo = Path.Combine(
                    carpetaReportes,
                    $"CitasHoy_{DateTime.Now:yyyyMMdd}.csv");

                DateTime hoy = DateTime.Today;
                bool exito = await _reporteService.ExportarCitasACsvAsync(
                    hoy,
                    hoy.AddDays(1),
                    archivo);

                if (exito)
                {
                    MessageBox.Show(
                        $"Citas del día exportadas en:\n{archivo}",
                        "Exportación Exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}
