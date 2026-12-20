namespace ArenaManager;

internal static class Program
{
    private static void Main()
    {
        Hero[] heroes =
        {
            new Hero("Mira", 100, 22),
            new Hero("Kai", 100, 19),
            new Hero("Nova", 100, 21),
            new Hero("Rex", 100, 24),
            new Hero("Luna", 100, 18)
        };

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== The Arena Manager ===");
            Console.WriteLine("1. List all heroes");
            Console.WriteLine("2. Duel");
            Console.WriteLine("3. Heal all heroes");
            Console.WriteLine("4. Champion");
            Console.WriteLine("0. Exit");
            int choice = ReadNumber("Choose an option: ", 0, 4);

            switch (choice)
            {
                case 1:
                    ListHeroes(heroes);
                    break;
                case 2:
                    Duel(heroes);
                    break;
                case 3:
                    HealAll(heroes);
                    break;
                case 4:
                    ShowChampion(heroes);
                    break;
                case 0:
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;
            }
        }
    }

    private static void ListHeroes(Hero[] heroes)
    {
        Console.WriteLine("\nHeroes:");
        for (int i = 0; i < heroes.Length; i++)
        {
            Console.Write($"{i + 1}. ");
            heroes[i].ShowInfo();
        }
    }

    private static void Duel(Hero[] heroes)
    {
        Console.WriteLine("\nChoose two different heroes:");
        ListHeroes(heroes);

        int firstIndex = ReadNumber("First hero (1-5): ", 1, heroes.Length) - 1;
        int secondIndex = ReadNumber("Second hero (1-5): ", 1, heroes.Length) - 1;
        while (secondIndex == firstIndex)
        {
            Console.WriteLine("A hero cannot duel themselves. Choose another hero.");
            secondIndex = ReadNumber("Second hero (1-5): ", 1, heroes.Length) - 1;
        }

        Hero first = heroes[firstIndex];
        Hero second = heroes[secondIndex];
        if (!first.IsAlive() || !second.IsAlive())
        {
            Console.WriteLine("Both heroes must be alive. Heal all heroes before this duel.");
            return;
        }

        Console.WriteLine($"\nDuel: {first.name} vs. {second.name}!");
        while (first.IsAlive() && second.IsAlive())
        {
            first.Attack(second);
            if (second.IsAlive())
            {
                second.Attack(first);
            }
        }

        Hero winner = first.IsAlive() ? first : second;
        winner.wins++;
        Console.WriteLine($"\n🏆 {winner.name} wins! Total wins: {winner.wins}");
    }

    private static void HealAll(Hero[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            heroes[i].Heal();
        }

        Console.WriteLine("All heroes have been healed.");
    }

    private static void ShowChampion(Hero[] heroes)
    {
        Hero champion = heroes[0];
        for (int i = 1; i < heroes.Length; i++)
        {
            if (heroes[i].wins > champion.wins)
            {
                champion = heroes[i];
            }
        }

        Console.WriteLine($"\nChampion: {champion.name} with {champion.wins} win(s)!");
    }

    private static int ReadNumber(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            Console.WriteLine($"Enter a whole number from {minimum} to {maximum}.");
        }
    }
}

