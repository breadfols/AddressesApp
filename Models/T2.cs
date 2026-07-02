using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Addresses.Models
{
    /// <summary>
    /// Представляет сущность таблицы T2 для хранения результатов синтаксического анализа (парсинга) адреса.
    /// </summary>
    [Table("T2")]
    public class T2
    {
        /// <summary>
        /// Первичный ключ записи в таблице результатов.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Внешний ключ, связывающий запись с исходным адресом из таблицы T1.
        /// </summary>
        public int ID_ADDR { get; set; }

        /// <summary>
        /// Название города.
        /// </summary>
        public string? CITY { get; set; }

        /// <summary>
        /// Название района, поселка или населенного пункта.
        /// </summary>
        public string? LOCALITY { get; set; }

        /// <summary>
        /// Название улицы.
        /// </summary>
        public string? STREET { get; set; }

        /// <summary>
        /// Номер дома (включая корпуса, строения или дроби).
        /// </summary>
        public string? HOUSE { get; set; }

        /// <summary>
        /// Номер квартиры или офиса.
        /// </summary>
        public string? APARTMENT { get; set; }
    }
}