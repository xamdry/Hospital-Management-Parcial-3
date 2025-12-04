using Hospital.Business.Services;
using Hospital.DataAccess;
using Hospital.DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows.Forms;

namespace HospitalManagment
{
    internal static class Program
    {
        public static IServiceScopeFactory ServiceScopeFactory { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Construir el Host con todos los servicios
            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // ========================================
                    // BASE DE DATOS
                    // ========================================
                    string connectionString = "Data Source=LAPTOP-ANDRY;Initial Catalog=HospitalDB_New;Integrated Security=True;Encrypt=False;Trust Server Certificate=True;Connection Timeout=60;MultipleActiveResultSets=True;"; ;

                    services.AddDbContext<HospitalDbContext>(options =>
                    {
                        options.UseSqlServer(connectionString,
                            sqlOptions =>
                            {
                                // ✅ REDUCIR reintentos para evitar el error de "exceeded retries"
                                sqlOptions.EnableRetryOnFailure(
                                    maxRetryCount: 3,  // Reducido de 6 a 3
                                    maxRetryDelay: TimeSpan.FromSeconds(5),
                                    errorNumbersToAdd: null);

                                // ✅ Comando de timeout más corto
                                sqlOptions.CommandTimeout(30);
                            });

                        // ✅ OPCIONAL: Habilitar logging sensible para debugging
                        options.EnableSensitiveDataLogging();
                        options.EnableDetailedErrors();
                    }, ServiceLifetime.Scoped); // ✅ IMPORTANTE: Scoped es correcto

                    // ========================================
                    // REPOSITORIOS
                    // ========================================
                    services.AddScoped<PacienteRepository>();
                    services.AddScoped<MedicoRepository>();
                    services.AddScoped<CitaRepository>();
                    services.AddScoped<PagoRepository>();
                    services.AddScoped<EnfermeraRepository>();
                    services.AddScoped<DepartamentoRepository>();

                    // ========================================
                    // SERVICIOS DE NEGOCIO
                    // ========================================
                    services.AddScoped<PacienteService>();
                    services.AddScoped<MedicoService>();
                    services.AddScoped<CitaService>();
                    services.AddScoped<ReporteService>();
                    services.AddScoped<EnfermeraService>();
                    services.AddScoped<DepartamentoService>();

                    // ========================================
                    // FORMULARIOS
                    // ========================================
                    services.AddTransient<Form1>();
                    services.AddTransient<Main>();
                    services.AddTransient<Patient>();
                    services.AddTransient<Doctor>();
                    services.AddTransient<Deparment>();
                    services.AddTransient<Enfermera>();
                    services.AddTransient<Cita>();
                    services.AddTransient<Pago>();
                    services.AddTransient<FormReportes>();
                })
                .Build();

            // Obtener el ServiceScopeFactory
            ServiceScopeFactory = host.Services.GetRequiredService<IServiceScopeFactory>();

            // Iniciar la aplicación
            try
            {
                using (var scope = ServiceScopeFactory.CreateScope())
                {
                    var loginForm = scope.ServiceProvider.GetRequiredService<Form1>();
                    Application.Run(loginForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error fatal al iniciar:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}








