// Program 005a – maximum, minimum, jejich pozice a obrazec přesýpacích hodin (základ: generátor 000b)
static int ReadInt(string prompt, int min = int.MinValue)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min)
        {
            return value;
        }
        Console.WriteLine(min == int.MinValue ? "Chyba: zadejte celé číslo." : $"Chyba: zadejte celé číslo >= {min}.");
    }
}

// Pozice (indexy od 0) všech prvků, které se rovnají value
static List<int> FindPositions(int[] array, int value)
{
    var positions = new List<int>();
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == value)
        {
            positions.Add(i);
        }
    }
    return positions;
}

// Výpis počtu a pozic (pro domácí úkol); u jediného výskytu se vypíše jen pozice
static void PrintOccurrences(string name, string genitive, string genitivePlural, int[] array, int value)
{
    List<int> positions = FindPositions(array, value);
    Console.WriteLine($"{name}: {value}");
    Console.WriteLine($"Pozice prvního {genitive}: {positions[0]}");
    if (positions.Count > 1)
    {
        Console.WriteLine($"Počet {genitivePlural}: {positions.Count}");
        Console.WriteLine($"Pozice všech {genitivePlural}: {string.Join(", ", positions)}");
    }
}

int n = ReadInt("n = ", 1);
int lowerBound = ReadInt("lowerBound = ");
int upperBound = ReadInt("upperBound = ", lowerBound);

// --- generátor ---
int[] numbers = new int[n];
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = (int)Random.Shared.NextInt64(lowerBound, (long)upperBound + 1);
}

Console.WriteLine();
Console.WriteLine("Náhodná čísla:");
Console.WriteLine(string.Concat(numbers.Select(x => x + "; ")));
Console.WriteLine();

// --- maximum a minimum ---
int max = numbers[0];
int min = numbers[0];
foreach (int x in numbers)
{
    if (x > max) max = x;
    if (x < min) min = x;
}

PrintOccurrences("Maximum", "maxima", "maxim", numbers, max);
PrintOccurrences("Minimum", "minima", "minim", numbers, min);
Console.WriteLine();

// --- přesýpací hodiny ---
const int MaxDrawable = 40; // širší obrazec by se na konzoli zalamoval
if (max < 3)
{
    Console.WriteLine("Maximum je menší než 3, obrazec se nevykresluje.");
    return;
}
if (max > MaxDrawable)
{
    Console.WriteLine($"Maximum je větší než {MaxDrawable}, obrazec by se na konzoli nevešel.");
    return;
}

ConsoleColor[] colors =
{
    ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Green,
    ConsoleColor.Cyan, ConsoleColor.Blue, ConsoleColor.Magenta,
};

// Výška i šířka = max. Řádek r je od okraje vzdálený d = min(r, max-1-r);
// má max - 2d hvězdiček a odsazení 2d znaků (každá hvězdička zabírá "* " = 2 znaky).
// U sudého max vycházejí dva prostřední řádky stejně (se dvěma hvězdičkami),
// u lichého jeden prostřední řádek s jednou hvězdičkou.
for (int row = 0; row < max; row++)
{
    int d = Math.Min(row, max - 1 - row);
    Console.ForegroundColor = colors[row % colors.Length];
    Console.WriteLine(new string(' ', 2 * d) + string.Concat(Enumerable.Repeat("* ", max - 2 * d)));
}
Console.ResetColor();
