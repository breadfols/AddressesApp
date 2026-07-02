using Microsoft.EntityFrameworkCore;

namespace Addresses.Models
{
    /// <summary>
    /// Контекст базы данных для работы с таблицами адресов.
    /// </summary>
    public class AddressContext : DbContext
    {
        /// <summary>
        /// Инициализирует новый экземпляр контекста <see cref="AddressContext"/> с заданными параметрами.
        /// </summary>
        /// <param name="options">Параметры конфигурации подключения к базе данных.</param>
        public AddressContext(DbContextOptions<AddressContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Набор данных для таблицы T1, содержащей необработанные исходные адреса.
        /// </summary>
        public DbSet<T1> T1 { get; set; }

        /// <summary>
        /// Набор данных для таблицы T2, содержащей структурированные (распарсенные) адреса.
        /// </summary>
        public DbSet<T2> T2 { get; set; }
    }
}