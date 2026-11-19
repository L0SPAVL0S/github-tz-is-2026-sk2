// Program 004b – hra "Hádej číslo" (používá generátor z programu 000b)
static int ReadInt(string prompt, int min = int.MinValue)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min)
        {
            return value;
        }
        Console.WriteLine("Chyba: zadejte celé číslo.");
    }
}

string again;
do
{
    int lower = 1;
    int upper = 100;
    int secret = Random.Shared.Next(lower, upper + 1);
    int attempts = 0;
    int guess;

    Console.WriteLine($"Myslím si číslo od {lower} do {upper}. Hádej!");
    do
    {
        guess = ReadInt("Tvůj tip: ");
        attempts++;
        if (guess < secret) Console.WriteLine("Moje číslo je větší.");
        else if (guess > secret) Console.WriteLine("Moje číslo je menší.");
    }
    while (guess != secret);

    Console.WriteLine($"Správně! Trvalo to {attempts} pokusů.");
    Console.Write("Hrát znovu? (a/n): ");
    again = Console.ReadLine() ?? "";
}
while (again.ToLower() == "a");
