using System.Text.RegularExpressions;
using Addresses.Models;

namespace AddressesApp.Services
{
    /// <summary>
    /// Предоставляет методы для синтаксического анализа и разбиения неструктурированных строк адресов на компоненты.
    /// </summary>
    public static class AddressParser
    {
        /// <summary>
        /// Разбирает текстовую строку адреса и возвращает заполненный объект <see cref="T2"/> с распределенными полями.
        /// </summary>
        /// <param name="id">Идентификатор исходного адреса (ID_ADDR) из таблицы T1.</param>
        /// <param name="address">Необработанная текстовая строка адреса.</param>
        /// <returns>Объект <see cref="T2"/>, содержащий упорядоченные компоненты адреса.</returns>
        public static T2 Parse(int id, string address)
        {
            var result = new T2
            {
                ID_ADDR = id
            };

            if (string.IsNullOrWhiteSpace(address))
                return result;

            string input = address.Trim();

            // 1. Очищаем мусорные цифры и индекс в самом начале строки
            input = Regex.Replace(input, @"^\d+\s+", "");
            input = Regex.Replace(input, @"^\d{6}\s*,\s*", "");

            input = Regex.Replace(input, @"\s+(?:дом|д\.|д)\s+[А-Яа-яЁёA-Za-z]+$", "", RegexOptions.IgnoreCase).Trim();

            // 2. Разбиваем по запятым
            List<string> parts = input.Split(',')
                                      .Select(x => x.Trim())
                                      .Where(x => !string.IsNullOrWhiteSpace(x))
                                      .ToList();

            List<string> unassignedTexts = new();
            List<string> unassignedNumbers = new();

            foreach (var part in parts)
            {
                // Фильтр: регионы (с защитой от ложных срабатываний в названиях улиц)
                if (Regex.IsMatch(part, @"(?:\bХМАО\b|\bЮгра\b|\bобласть\b|^обл\.?$|\bкрай\b|\bокруг\b|^респ\.?$|^республика$)", RegexOptions.IgnoreCase))
                {
                    continue;
                }

                // Проверка на город
                bool isFirstPart = parts.IndexOf(part) == 0;
                bool looksLikeCity = Regex.IsMatch(part, @"^(?:город|гор\.?|г\.?)\s+", RegexOptions.IgnoreCase)
                                     || part.Equals("Сургут", StringComparison.OrdinalIgnoreCase)
                                     || (isFirstPart && !Regex.IsMatch(part, @"\d"));

                if (looksLikeCity)
                {
                    result.CITY = Regex.Replace(part, @"^(?:город|гор\.?|г\.?)\s*", "", RegexOptions.IgnoreCase).Trim();
                    continue;
                }

                // Если блок начинается с "д.", "д " или "дом ", но после него идет только ТЕКСТ (без цифр) — игнорируем его полностью
                if (Regex.IsMatch(part, @"^(?:дом\s+|д\.\s*|д\s+)[А-Яа-яЁёA-Za-z]+$", RegexOptions.IgnoreCase))
                {
                    continue;
                }

                // Проверка на дом
                var houseMatch = Regex.Match(part, @"^(?:дом\s+|д\.\s*|д\s+)(\d+[0-9А-Яа-яЁёA-Za-z/\-]*)$", RegexOptions.IgnoreCase);
                if (houseMatch.Success)
                {
                    if (string.IsNullOrEmpty(result.HOUSE))
                        result.HOUSE = houseMatch.Groups[1].Value;
                    continue;
                }

                // Проверка на квартиру
                var aptMatch = Regex.Match(part, @"^(?:кв\.?\s*|квартира\s+)(\d+)$", RegexOptions.IgnoreCase);
                if (aptMatch.Success)
                {
                    result.APARTMENT = aptMatch.Groups[1].Value;
                    continue;
                }

                string cleanPart = RemoveStreetPrefix(part);

                if (Regex.IsMatch(cleanPart, @"^\d+([/\-]\d+)?[А-Яа-яЁёA-Za-z]?$"))
                {
                    unassignedNumbers.Add(cleanPart);
                }
                else
                {
                    unassignedTexts.Add(cleanPart);
                }
            }

            // 3. Распределяем неопознанные числа (ДОМ, КВАРТИРА), если они шли отдельным блоком через запятую
            if (string.IsNullOrEmpty(result.HOUSE) && unassignedNumbers.Count > 0)
            {
                result.HOUSE = unassignedNumbers[0];
                unassignedNumbers.RemoveAt(0);
            }
            if (string.IsNullOrEmpty(result.APARTMENT) && unassignedNumbers.Count > 0)
            {
                result.APARTMENT = unassignedNumbers[0];
            }

            // 4. Распределяем оставшиеся тексты (Район / Улица)
            if (unassignedTexts.Count == 1)
            {
                result.STREET = unassignedTexts[0];
            }
            else if (unassignedTexts.Count >= 2)
            {
                result.LOCALITY = unassignedTexts[0];
                result.STREET = unassignedTexts[1];
            }

            // 5. ДОПОЛНИТЕЛЬНАЯ ПРОВЕРКА: номер дома без запятой после улицы
            if (string.IsNullOrEmpty(result.HOUSE) && !string.IsNullOrEmpty(result.STREET))
            {
                var inlineHouseMatch = Regex.Match(result.STREET, @"\s+(\d+(?:[/\-]\d+)?[А-Яа-яЁёA-Za-z]?)$");
                if (inlineHouseMatch.Success)
                {
                    result.HOUSE = inlineHouseMatch.Groups[1].Value;
                    result.STREET = result.STREET.Substring(0, inlineHouseMatch.Index).Trim();
                }
            }

            return result;
        }

        /// <summary>
        /// Удаляет типы и префиксы улиц (например: ул., проспект, шоссе) из начала переданной строки.
        /// </summary>
        /// <param name="text">Текстовый фрагмент адреса для обработки.</param>
        /// <returns>Строка названия без префиксов типов улиц, очищенная от крайних пробелов.</returns>
        private static string RemoveStreetPrefix(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            // Удаляем строго "ул.", "ул " или полное слово "улица" в любом регистре
            return Regex.Replace(text,
                @"^(ул\.?|улица)(?:\.|\s+|$)\s*",
                "",
                RegexOptions.IgnoreCase)
                .Trim();
        }
    }
}