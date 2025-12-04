//using Hospital.Business.Services;
//using Hospital.DataAccess;
//using Hospital.DataAccess.Repository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;

//namespace HospitalManagment
//{
//    /// <summary>
//    /// Configuración de servicios para inyección de dependencias
//    /// </summary>
//    public static class ServiceConfiguration
//    {
//        private static ServiceProvider _serviceProvider;

//        public static void ConfigureServices()
//        {
//            var services = new ServiceCollection();

//            // ⚠️ IMPORTANTE: Cambia LAPTOP-ANDRY por tu servidor si es diferente
//            string connectionString = "Data Source=LAPTOP-ANDRY\\SQLEXPRESS;Initial Catalog=HospitalDB_New;Integrated Security=True;Encrypt=False;Connection Timeout=60;";
//            //                                                                                                                                              

//            // Configurar DbContext
//            services.AddDbContext<HospitalDbContext>(options =>
//                options.UseSqlServer(connectionString));

//            // Registrar Repositories
//            services.AddScoped<PacienteRepository>();
//            services.AddScoped<MedicoRepository>();
//            services.AddScoped<CitaRepository>();
//            services.AddScoped<PagoRepository>();
//            services.AddScoped<EnfermeraRepository>();
//            services.AddScoped<DepartamentoRepository>();

//            services.AddScoped<CitaService>();
//            services.AddScoped<PacienteService>();
//            services.AddScoped<MedicoService>();
//            services.AddScoped<ReporteService>();
//            services.AddScoped<ReporteService>();
//            services.AddScoped<EnfermeraService>();
//            services.AddScoped<DepartamentoService>();

//            // Registrar formularios existentes
//            services.AddTransient<Form1>(); // Login
//            services.AddTransient<Main>();  // Menu principal
//            services.AddTransient<Patient>();
//            services.AddTransient<Doctor>();
//            services.AddTransient<Deparment>();
//            services.AddTransient<Enfermera>();
//            services.AddTransient<Cita>();
//            services.AddTransient<Pago>();
//            services.AddTransient<FormReportes>();

//            _serviceProvider = services.BuildServiceProvider();
//        }

//        public static T GetService<T>()
//        {
//            if (_serviceProvider == null)
//            {
//                throw new InvalidOperationException("Servicios no configurados. Llama a ConfigureServices() primero.");
//            }
//            return _serviceProvider.GetRequiredService<T>();
//        }

//        public static ServiceProvider GetServiceProvider()
//        {
//            return _serviceProvider;
//        }
//    }
//}