class DiceGame
{
    static readonly Random Rng = new();

    static void PrintColor(ConsoleColor col, string text, bool newline = true)
    {
        Console.ForegroundColor = col;
        if (newline) Console.WriteLine(text);
        else Console.Write(text);
        Console.ResetColor();
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        PrintBanner();

        int numPlayers = AskInt("  How many players? (2–6): ", 2, 6);
        var players = new List<Player>();
        for (int i = 1; i <= numPlayers; i++)
        {
            Console.Write($"  Name for Player {i}: ");
            string name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name)) name = $"Player {i}";
            players.Add(new Player(name));
        }

        Console.WriteLine();
        PrintColor(ConsoleColor.Cyan, "  Starting balance: $100 each.");
        Console.WriteLine();

        int gameNumber = 1;
        while (players.Count(p => p.Balance > 0) >= 2)
        {
            Console.WriteLine(new string('═', 54));
            PrintColor(ConsoleColor.Yellow, $"  ★  GAME {gameNumber}");
            Console.WriteLine(new string('═', 54));
            foreach (var p in players)
            {
                string tag = p.Balance <= 0 ? "  (out)" : "";
                Console.WriteLine($"  {p.Name,-16}  ${p.Balance}{tag}");
            }
            Console.WriteLine();

            var activePlayers = players.Where(p => p.Balance > 0).ToList();
            int pot = 0;
            foreach (var p in activePlayers)
            {
                p.CurrentBet = AskInt($"  {p.Name}, place your bet (1–{p.Balance}): $", 1, p.Balance);
                p.Balance -= p.CurrentBet;
                pot += p.CurrentBet;
            }

            Console.WriteLine();
            PrintColor(ConsoleColor.Magenta, $"  Pot: ${pot}");
            Console.WriteLine();

            int remaining = PlayRound(activePlayers, pot);

            if (remaining > 0)
                PrintColor(ConsoleColor.DarkYellow, $"  Pot of ${remaining} carries to next game.");

            gameNumber++;
            Console.WriteLine();
            Console.Write("  Play another game? (y/n): ");
            string ans = Console.ReadLine()?.Trim().ToLower();
            if (ans != "y" && ans != "yes") break;
            Console.WriteLine();
        }

        Console.WriteLine(new string('═', 54));
        PrintColor(ConsoleColor.Yellow, "  ★  FINAL STANDINGS");
        Console.WriteLine(new string('═', 54));
        foreach (var p in players.OrderByDescending(p => p.Balance))
            Console.WriteLine($"  {p.Name,-16}  ${p.Balance}");
        Console.WriteLine();
        PrintColor(ConsoleColor.Cyan, "  Thanks for playing!");
        Console.Write("\n  Press any key to exit...");
        Console.ReadKey();
    }

    static int PlayRound(List<Player> players, int pot, bool isTieBreak = false)
    {
        if (isTieBreak)
        {
            Console.WriteLine(new string('─', 54));
            PrintColor(ConsoleColor.Yellow, "  ─── TIE-BREAK ───  same bets, roll again");
            Console.WriteLine(new string('─', 54));
            Console.WriteLine();
        }

        foreach (var p in players) p.HandRank = 0;

        foreach (var p in players)
            RollUntilScore(p);

        Console.WriteLine();
        Console.WriteLine(new string('─', 54));
        PrintColor(ConsoleColor.Yellow, "  RESULTS:");
        Console.WriteLine(new string('─', 54));

        foreach (var p in players.OrderByDescending(p => p.HandRank))
        {
            if (p.HandRank == -1)
                PrintColor(ConsoleColor.Red, $"  {p.Name,-16}  BUST (1-2-3)  - loses bet");
            else
                PrintColor(ConsoleColor.White, $"  {p.Name,-16}  {RankLabel(p.HandRank),-28}");
        }

        Console.WriteLine();

        var scored = players.Where(p => p.HandRank >= 0).ToList();

        if (scored.Count == 0)
        {
            PrintColor(ConsoleColor.Red, "  Everyone rolled a (1-2-3)! Pot carries to next game.");
            return pot;
        }

        int best = scored.Max(p => p.HandRank);
        var winners = scored.Where(p => p.HandRank == best).ToList();

        if (winners.Count == 1)
        {
            var w = winners[0];
            w.Balance += pot;
            PrintColor(ConsoleColor.Green, $"  {w.Name} wins the pot of ${pot}!");
            return 0;
        }

        PrintColor(ConsoleColor.Yellow, $"  TIE: {string.Join(" vs ", winners.Select(p => p.Name))}");
        Console.WriteLine();

        foreach (var p in winners)
            p.Balance -= p.CurrentBet;

        int tiePot = pot;
        PrintColor(ConsoleColor.Magenta, $"  Tie-break pot: ${tiePot}");
        Console.WriteLine();

        return PlayRound(winners, tiePot, isTieBreak: true);
    }

    static void RollUntilScore(Player p)
    {
        Console.WriteLine();
        PrintColor(ConsoleColor.Cyan, $"  ── {p.Name}'s turn  (press any key to roll) ──");

        int attempt = 0;
        while (true)
        {
            attempt++;
            Console.Write($"  Roll {attempt}: ");
            Console.ReadKey(intercept: true);
            Console.Write(" ");

            for (int i = 0; i < 3; i++) { Thread.Sleep(220); Console.Write(". "); }

            int d1 = Rng.Next(1, 7);
            int d2 = Rng.Next(1, 7);
            int d3 = Rng.Next(1, 7);
            int rank = ScoreRoll(d1, d2, d3);
            string dice = $"[{d1}][{d2}][{d3}]";

            if (rank == 100)
            {
                PrintColor(ConsoleColor.Green, $"{dice}  ->  4-5-6! INSTANT WIN");
                p.HandRank = rank;
                return;
            }
            if (rank == -1)
            {
                PrintColor(ConsoleColor.Red, $"{dice}  ->  1-2-3! BUST");
                p.HandRank = rank;
                return;
            }
            if (rank > 0)
            {
                PrintColor(ConsoleColor.Cyan, $"{dice}  ->  {RankLabel(rank)}");
                p.HandRank = rank;
                return;
            }

            PrintColor(ConsoleColor.DarkGray, $"{dice}  ->  no score, rolling again...");
        }
    }

    static int ScoreRoll(int a, int b, int c)
    {
        int[] d = { a, b, c };
        Array.Sort(d);

        if (d[0] == 4 && d[1] == 5 && d[2] == 6) return 100;
        if (d[0] == 1 && d[1] == 2 && d[2] == 3) return -1;
        if (d[0] == d[1] && d[1] == d[2]) return 20 + d[0];
        if (d[0] == d[1]) return d[2];
        if (d[1] == d[2]) return d[0];

        return 0;
    }

    static string RankLabel(int rank)
    {
        if (rank == 100) return "4-5-6  (Instant Win)";
        if (rank == -1) return "1-2-3  (Bust)";
        if (rank > 20 && rank <= 26) return $"Trips {rank - 20}s";
        if (rank >= 1 && rank <= 6) return $"Point: {rank}";
        return "No score";
    }

    static int AskInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max)
                return v;
            PrintColor(ConsoleColor.Red, $"  ⚠  Enter a number between {min} and {max}.");
        }
    }

    static void PrintBanner()
    {
        PrintColor(ConsoleColor.DarkRed, @"
  ======================================================
                       C E E - L O
  ======================================================");
        PrintColor(ConsoleColor.DarkGreen, @"
  4-5-6          Instant win
  Trips 6 ... 1  Higher triple beats lower
  Pair + point   Score = the non-matching die
  1-2-3          Instant lose
  Anything else  Roll again");
        PrintColor(ConsoleColor.DarkRed, @"
  ======================================================");
        Console.WriteLine();
    }
}

class Player
{
    public string Name { get; }
    public int Balance { get; set; } = 100;
    public int CurrentBet { get; set; }
    public int HandRank { get; set; } = 0;

    public Player(string name) => Name = name;
}