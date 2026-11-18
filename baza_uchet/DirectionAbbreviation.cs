using System.Globalization;

namespace baza_uchet
{
    internal static class DirectionAbbreviation
    {
        public const int MaxLength = 16;

        public static bool IsValid(string abbreviation) =>
            abbreviation.Length is > 0 and <= MaxLength &&
            abbreviation.All(character => IsLetter(character) || character is >= '0' and <= '9');

        public static string Suggest(string name, int directionId) => name.Trim().ToUpperInvariant() switch
        {
            "МАТЕМАТИКА" => "МАТ",
            "РУССКИЙ ЯЗЫК" => "РЯ",
            "ФИЗИКА" => "ФИЗ",
            "ИНФОРМАТИКА" => "ИНФ",
            "ХИМИЯ" => "ХИМ",
            "ОБЩЕСТВОЗНАНИЕ" => "ОБЩ",
            "ИСТОРИЯ" => "ИСТ",
            "ЛИТЕРАТУРА" => "ЛИТ",
            _ => CreateDistinctCode(name, directionId)
        };

        private static string CreateDistinctCode(string name, int directionId)
        {
            string letters = new(name.ToUpperInvariant().Where(IsLetter).Take(3).ToArray());
            return (letters.Length == 0 ? "Н" : letters) + directionId.ToString(CultureInfo.InvariantCulture);
        }

        private static bool IsLetter(char character) =>
            character is >= 'А' and <= 'Я' or 'Ё' or >= 'A' and <= 'Z';
    }
}
