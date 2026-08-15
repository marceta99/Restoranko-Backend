using System.Text;

namespace Restoranko.Shared;

public static class CyrillicTransliterator
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['ђ'] = "dj",
        ['е'] = "e", ['ж'] = "z", ['з'] = "z", ['и'] = "i", ['ј'] = "j", ['к'] = "k",
        ['л'] = "l", ['љ'] = "lj", ['м'] = "m", ['н'] = "n", ['њ'] = "nj", ['о'] = "o",
        ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['ћ'] = "c", ['у'] = "u",
        ['ф'] = "f", ['х'] = "h", ['ц'] = "c", ['ч'] = "c", ['џ'] = "dz", ['ш'] = "s",
    };

    public static string Transliterate(string text)
    {
        var builder = new StringBuilder(text.Length);

        foreach (var character in text)
        {
            var lower = char.ToLowerInvariant(character);
            if (Map.TryGetValue(lower, out var latin))
            {
                builder.Append(char.IsUpper(character) ? Capitalize(latin) : latin);
            }
            else
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    private static string Capitalize(string value) =>
        value.Length == 0 ? value : char.ToUpperInvariant(value[0]) + value[1..];
}
