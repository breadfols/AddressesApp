using Addresses.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AddressesApp.Services;

namespace AddressesApp.Pages
{
    /// <summary>
    /// Модель представления для страницы добавления и автоматического разбора нового адреса.
    /// </summary>
    public class AddModel : PageModel
    {
        private readonly AddressContext db;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AddModel"/> с внедренным контекстом базы данных.
        /// </summary>
        /// <param name="context">Контекст базы данных адресов.</param>
        public AddModel(AddressContext context)
        {
            db = context;
        }

        /// <summary>
        /// Получает или задает строку адреса, связанную с формой ввода на странице.
        /// </summary>
        [BindProperty]
        public string Address { get; set; }

        /// <summary>
        /// Обрабатывает GET-запрос при инициализации страницы добавления адреса.
        /// </summary>
        public void OnGet()
        {
        }

        /// <summary>
        /// Обрабатывает POST-запрос формы. Сохраняет исходный адрес в T1, 
        /// производит парсинг и сохраняет структурированный результат в T2.
        /// </summary>
        /// <returns>Перенаправление на главную страницу в случае успеха, или текущую страницу при валидации.</returns>
        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Address))
                return Page();

            T1 source = new T1
            {
                ADDRESS = Address
            };

            db.T1.Add(source);
            db.SaveChanges();

            // Вызов парсера для разложения строки адреса на компоненты
            T2 parsed = AddressParser.Parse(source.ID_ADDR, source.ADDRESS);

            db.T2.Add(parsed);
            db.SaveChanges();

            return RedirectToPage("/Index");
        }
    }
}