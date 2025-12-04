using Microsoft.Extensions.DependencyInjection; // Asegúrate de que este 'using' esté presente
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; // Necesario para .NET 6/8

// ... (El resto de tus using)

namespace HospitalManagment
{
    public partial class Form1 : Form
    {
        // Esta variable se obtiene del constructor (DI)
        private readonly IServiceProvider _serviceProvider;

        // Constructor modificado para aceptar IServiceProvider
        public Form1(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Nota: Aquí estás mezclando la lógica de UI con el Acceso Directo a Datos (SQL), 
            // lo cual es una mala práctica en la arquitectura de capas, pero lo mantenemos para 
            // corregir el error de compilación inmediato.

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-ANDRY;Initial Catalog=hospitaldb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

            try
            {
                con.Open();

                // Usar parámetros es más seguro, pero mantendremos tu estilo directo para la corrección
                string query = "select Username,Password from loginTab where Username='" + textUsername.Text + "' and Password='" + textPassword.Text + "'";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // 🛑 SOLUCIÓN AL ERROR CS7036 🛑
                    // Ya no puedes usar new Main(). Tienes que pedirlo al contenedor de DI.
                    var mn = _serviceProvider.GetRequiredService<Main>();

                    mn.Show();
                    this.Hide(); // Oculta la ventana de login
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión/SQL: {ex.Message}", "Error Crítico");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void textPassword_TextChanged(object sender, EventArgs e)
        {

        }

        // ... (el resto de tus métodos)
    }
}