// Program 006a – převod nalezeného maxima z desítkové do dvojkové soustavy (základ: generátor)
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

// --- maximum, minimum a pozice jejich prvního výskytu (od 0) ---
int max = numbers[0], maxIndex = 0;
int min = numbers[0], minIndex = 0;
for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max) { max = numbers[i]; maxIndex = i; }
    if (numbers[i] < min) { min = numbers[i]; minIndex = i; }
}

Console.WriteLine(line);
Console.WriteLine($"Maximum: {max}");
Console.WriteLine($"Pozice prvního maxima: {maxIndex}");
Console.WriteLine($"Minimum: {min}");
Console.WriteLine($"Pozice prvního minima: {minIndex}");
Console.WriteLine(line);
Console.WriteLine();

// --- převod maxima do dvojkové soustavy dělením dvěma ---
Console.WriteLine(line);
Console.WriteLine($"Převod maxima ({max}) do binární soustavy:");

if (max < 0)
{
    Console.WriteLine("Záporné číslo se tímto postupem nepřevádí.");
}
else if (max == 0)
{
    // cyklus níže by se pro 0 neprovedl ani jednou, proto zvláštní případ
    Console.WriteLine("Binární zápis: 0");
}
else
{
    int rest = max;                 // pomocná proměnná, max zůstane zachováno
    int[] remainders = new int[32]; // int má max 31 bitů pro kladná čísla; 32 je s rezervou
    int count = 0;

    while (rest > 0)
    {
        remainders[count] = rest % 2; // zbytek po dělení dvěma = další bit zprava
        rest /= 2;
        count++;
    }

    // zbytky vznikají od nejnižšího bitu, vypisujeme tedy od posledního k prvnímu
    Console.Write("Binární zápis: ");
    for (int i = count - 1; i >= 0; i--)
    {
        Console.Write(remainders[i]);
    }
    Console.WriteLine();
}
Console.WriteLine(line);
