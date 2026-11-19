// Program 004c – statistika náhodných čísel (minimum, maximum, součet, průměr, seřazení)
static int ReadInt(string prompt, int min = int.MinValue)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min)
        {
            return value;
        }
        Console.WriteLine("Chyba: zadejte celé číslo (počet musí být >= 1, horní mez >= dolní).");
    }
}

int count = ReadInt("Počet čísel: ", 1);
int lower = ReadInt("Dolní mez: ");
int upper = ReadInt("Horní mez: ", lower);

int[] numbers = new int[count];
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = (int)Random.Shared.NextInt64(lower, (long)upper + 1);
}

int min = numbers[0], max = numbers[0];
long sum = 0; // long, aby součet mnoha velkých čísel nepřetekl
foreach (int n in numbers)
{
    if (n < min) min = n;
    if (n > max) max = n;
    sum += n;
}

Console.WriteLine("Čísla:    " + string.Join(" ", numbers));
Console.WriteLine($"Minimum:  {min}");
Console.WriteLine($"Maximum:  {max}");
Console.WriteLine($"Součet:   {sum}");
Console.WriteLine($"Průměr:   {(double)sum / count:F2}");

Array.Sort(numbers);
Console.WriteLine("Seřazená: " + string.Join(" ", numbers));
