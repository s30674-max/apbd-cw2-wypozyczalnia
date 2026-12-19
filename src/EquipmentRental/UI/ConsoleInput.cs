using System.Globalization;

namespace EquipmentRental.UI;

/// <summary>Odczyt i walidacja danych wpisywanych z klawiatury.</summary>
public static class ConsoleInput
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write($"  {prompt}: ");
            var text = Console.ReadLine();
            if (text is null) throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(text)) return text.Trim();
            Console.WriteLine("  Wartość nie może być pusta.");
        }
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            var text = ReadText(prompt);
            if (int.TryParse(text, out var value) && value >= min && value <= max) return value;
            Console.WriteLine($"  Podaj liczbę całkowitą z zakresu {min}–{max}.");
        }
    }

    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            var text = ReadText(prompt).Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && value > 0)
                return value;
            Console.WriteLine("  Podaj liczbę dodatnią.");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            var text = ReadText($"{prompt} (t/n)").ToLowerInvariant();
            if (text is "t" or "tak" or "y") return true;
            if (text is "n" or "nie") return false;
        }
    }
}
