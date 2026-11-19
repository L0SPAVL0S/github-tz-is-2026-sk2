// Program 004a – generátor pseudonáhodných čísel + statistika (kladná/záporná/nulová, sudá/lichá)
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

int count = ReadInt("Počet čísel: ", 1);
int lower = ReadInt("Dolní mez: ");
int upper = ReadInt("Horní mez: ", lower);

int[] numbers = new int[count];
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = (int)Random.Shared.NextInt64(lower, (long)upper + 1);
}

int positive = 0, negative = 0, zero = 0, even = 0, odd = 0;
foreach (int n in numbers)
{
    if (n > 0) positive++;
    else if (n < 0) negative++;
    else zero++;

    // n % 2 je u záporných lichých čísel -1, proto porovnání s 0, ne s 1
    if (n % 2 == 0) even++;
    else odd++;
}

Console.WriteLine("Čísla: " + string.Join(" ", numbers));
Console.WriteLine($"Kladných: {positive}");
Console.WriteLine($"Záporných: {negative}");
Console.WriteLine($"Nulových: {zero}");
Console.WriteLine($"Sudých: {even}");
Console.WriteLine($"Lichých: {odd}");
