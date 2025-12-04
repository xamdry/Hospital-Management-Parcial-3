using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Hospital.Entities.Interfaces
{
    /// <summary>
    /// Interface genérica para el patrón Repository
    /// Demuestra: Uso de interfaces, Genéricos
    /// </summary>
    public interface IRepository<T> where T : class
    {
        // Operaciones síncronas
        T GetById(int id);
        IEnumerable<T> GetAll();
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Delete(T entity);
        int SaveChanges();

        // Operaciones asíncronas (demuestra async/await)
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task<int> SaveChangesAsync();
    }

    /// <summary>
    /// Interface para servicios de exportación
    /// Demuestra: Manejo de archivos
    /// </summary>
    public interface IExportService
    {
        Task<bool> ExportarACsvAsync<T>(IEnumerable<T> datos, string rutaArchivo);
        Task<bool> ExportarAExcelAsync<T>(IEnumerable<T> datos, string rutaArchivo);
        Task<byte[]> GenerarPdfAsync(string contenido);
    }

    /// <summary>
    /// Interface para notificaciones
    /// Demuestra: Eventos y delegados
    /// </summary>
    public interface INotificationService
    {
        event EventHandler<NotificationEventArgs> OnNotificationSent;
        Task EnviarNotificacionAsync(string destinatario, string mensaje);
        Task EnviarEmailAsync(string email, string asunto, string mensaje);
    }

    /// <summary>
    /// Clase para los argumentos del evento de notificación
    /// </summary>
    public class NotificationEventArgs : EventArgs
    {
        public string Destinatario { get; set; }
        public string Mensaje { get; set; }
        public DateTime FechaEnvio { get; set; }
        public bool Exitoso { get; set; }
    }

    /// <summary>
    /// Interface para validaciones de negocio
    /// </summary>
    public interface IValidator<T>
    {
        ValidationResult Validar(T entity);
        Task<ValidationResult> ValidarAsync(T entity);
    }

    /// <summary>
    /// Clase para resultados de validación
    /// </summary>
    public class ValidationResult
    {
        public bool EsValido { get; set; }
        public List<string> Errores { get; set; } = new List<string>();

        public void AgregarError(string mensaje)
        {
            EsValido = false;
            Errores.Add(mensaje);
        }
    }
}
