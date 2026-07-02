using Addresses.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AddressesApp.Pages
{
    /// <summary>
    /// ћодель представлени€ дл€ главной страницы, отображающей списки необработанных и разобранных адресов.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly AddressContext db;

        /// <summary>
        /// »нициализирует новый экземпл€р класса <see cref="IndexModel"/> с внедренным контекстом базы данных.
        /// </summary>
        /// <param name="context"> онтекст базы данных адресов.</param>
        public IndexModel(AddressContext context)
        {
            db = context;
        }

        /// <summary>
        /// —писок всех необработанных адресов, загруженных из таблицы T1.
        /// </summary>
        public List<T1> RawAddresses { get; set; } = new();

        /// <summary>
        /// —писок всех успешно распарсенных адресов, загруженных из таблицы T2.
        /// </summary>
        public List<T2> ParsedAddresses { get; set; } = new();

        /// <summary>
        /// ќбрабатывает GET-запрос. «агружает данные из таблиц T1 и T2 со стандартной сортировкой дл€ вывода в таблицы.
        /// </summary>
        public void OnGet()
        {
            RawAddresses = db.T1
                .OrderBy(x => x.ID_ADDR)
                .ToList();

            ParsedAddresses = db.T2
                .OrderBy(x => x.ID)
                .ToList();
        }
    }
}