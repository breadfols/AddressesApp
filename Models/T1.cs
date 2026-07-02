using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Addresses.Models
{
    /// <summary>
    /// Представляет сущность таблицы T1 для хранения исходных, необработанных строк адресов.
    /// </summary>
    [Table("T1")]
    public class T1
    {
        /// <summary>
        /// Уникальный идентификатор записи исходного адреса.
        /// </summary>
        [Key]
        public int ID_ADDR { get; set; }

        /// <summary>
        /// Полная строка исходного адреса, введенная пользователем.
        /// </summary>
        public string? ADDRESS { get; set; }
    }
}