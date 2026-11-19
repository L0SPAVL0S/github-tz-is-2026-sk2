// Program 000b – základní generátor pseudonáhodných celých čísel (znovupoužitelný základ)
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
int upper = ReadInt("Horní mez: ", lower); // horní mez nesmí být menší než dolní

int[] numbers = new int[count];
for (int i = 0; i < numbers.Length; i++)
{
    // NextInt64 + long: horní mez je ve Next výlučná, takže +1 by u int.MaxValue přetekla
    numbers[i] = (int)Random.Shared.NextInt64(lower, (long)upper + 1);
}

Console.WriteLine(string.Join(" ", numbers));
