// Program 007a – Fibonacciho posloupnost o max členech (základ: generátor + hledání maxima)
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

const int MaxTerms = 94; // 94. člen (F93) je největší, který se vejde do ulong; další by přetekl
string line = new string('=', 29);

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

int max = numbers[0];
foreach (int x in numbers)
{
    if (x > max) max = x;
}
Console.WriteLine($"Maximum: {max}");
Console.WriteLine();

// --- Fibonacci ---
Console.WriteLine(line);
if (max <= 0)
{
    Console.WriteLine($"Pro nekladný počet členů ({max}) nelze posloupnost vygenerovat.");
    Console.WriteLine(line);
    return;
}

int count = max; // pracujeme s kopií, max zůstává beze změny
if (count > MaxTerms)
{
    Console.WriteLine($"Maximum {max} je příliš velké, vypíše se jen prvních {MaxTerms} členů (kvůli rozsahu ulong).");
    count = MaxTerms;
}

ulong[] fib = new ulong[count];
fib[0] = 0;
if (count > 1)
{
    fib[1] = 1;
}
for (int i = 2; i < count; i++)
{
    fib[i] = fib[i - 1] + fib[i - 2];
}

Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {count}):");
Console.WriteLine(string.Join(", ", fib));
Console.WriteLine(line);

// --- nepovinně: součet zobrazených členů ---
UInt128 sum = 0; // součet 94 členů už se do ulong nevejde
foreach (ulong f in fib)
{
    sum += f;
}
Console.WriteLine($"Součet zobrazených členů: {sum}");
