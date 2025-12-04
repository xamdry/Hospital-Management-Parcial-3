using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalManagment
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        // Departamento (sin refactorizar)
        private void button1_Click(object sender, EventArgs e)
        {
            Deparment dm = new Deparment();
            dm.Show();
        }

        // Patient (REFACTORIZADO - usa DI con scope)
        private void button2_Click(object sender, EventArgs e)
        {
            using (var scope = Program.ServiceScopeFactory.CreateScope())
            {
                try
                {
                    var frmPacientes = scope.ServiceProvider.GetRequiredService<Patient>();
                    frmPacientes.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir pacientes: {ex.Message}\n\n{ex.InnerException?.Message}", "Error");
                }
            }
        }

        // Doctor (sin refactorizar)
        private void button3_Click(object sender, EventArgs e)
        {
            using (var scope = Program.ServiceScopeFactory.CreateScope())
            {
                try
                {
                    var frmDoctor = scope.ServiceProvider.GetRequiredService<Doctor>();
                    frmDoctor.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir doctores: {ex.Message}\n\n{ex.InnerException?.Message}", "Error");
                }
            }
        }
        // Enfermera (sin refactorizar)
        private void button4_Click(object sender, EventArgs e)
        {
            Enfermera ef = new Enfermera();
            ef.Show();
        }

        // Cita (sin refactorizar)
        private void button5_Click(object sender, EventArgs e)
        {
            using (var scope = Program.ServiceScopeFactory.CreateScope())
            {
                try
                {
                    var frmCita = scope.ServiceProvider.GetRequiredService<Cita>();
                    frmCita.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir citas: {ex.Message}\n\n{ex.InnerException?.Message}", "Error");
                }
            }
        }

        // Pago (sin refactorizar)
        private void button6_Click(object sender, EventArgs e)
        {
            Pago pg = new Pago();
            pg.Show();
        }

        // Reportes (REFACTORIZADO - usa DI con scope)
        private void button7_Click(object sender, EventArgs e)
        {
            using (var scope = Program.ServiceScopeFactory.CreateScope())
            {
                try
                {
                    var frmReportes = scope.ServiceProvider.GetRequiredService<FormReportes>();
                    frmReportes.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir reportes: {ex.Message}\n\n{ex.InnerException?.Message}", "Error");
                }
            }
        }
    }
}