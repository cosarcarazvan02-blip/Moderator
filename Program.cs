using ModeratorApp;

class Program
{
    public static void Main(string[] args)
    {
        Moderator m = new Moderator();
        ModerationStats stats = new ModerationStats();
        m.MessageModerated += stats.OnMessageModerated;
        m.MessageModerated += Culoare;

        int run = 1;
        while (run > 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== MENIU ===");
            Console.WriteLine("1. Modereaza un mesaj");
            Console.WriteLine("2. Cuvinte-cheie");
            Console.WriteLine("3. Moderare in lot");
            Console.WriteLine("4. Statistici");
            Console.WriteLine("0. Iesire");
            Console.WriteLine("Alege:");

            int option = int.Parse(Console.ReadLine() ?? "0");
            switch (option)
            {
                case 1:
                    Console.Write("Introduceti mesajul:");
                    string? mesaj = Console.ReadLine();
                    m.Moderate(mesaj);
                    break;

                case 2:
                    int subRun = 1;
                    while (subRun > 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("--- Cuvinte-cheie ---");
                        Console.WriteLine("1. Afisare");
                        Console.WriteLine("2. Adaugare");
                        Console.WriteLine("3. Stergere");
                        Console.WriteLine("0. Inapoi");
                        Console.Write("Alege: ");
                        int sub = int.Parse(Console.ReadLine() ?? "0");

                        switch (sub)
                        {
                            case 1:
                                Console.WriteLine("Cuvinte: " + string.Join(", ", m.SortedWords()));
                                break;

                            case 2:
                                Console.Write("Cuvant nou: ");
                                string nou = Console.ReadLine() ?? "";
                                if (m.AddWords(nou))
                                    Console.WriteLine("Adaugat.");
                                else
                                    Console.WriteLine("Exista deja.");
                                break;

                            case 3:
                                Console.Write("Cuvant de sters: ");
                                string deSters = Console.ReadLine() ?? "";
                                Console.Write("Sigur stergi? (d/n): ");
                                string raspuns = Console.ReadLine() ?? "";

                                if (raspuns == "d")
                                {
                                    if (m.RemoveWords(deSters))
                                        Console.WriteLine("Sters.");
                                    else
                                        Console.WriteLine("Cuvantul nu exista.");
                                }
                                else
                                {
                                    Console.WriteLine("Anulat.");
                                }
                                break;

                            case 0:
                                subRun = 0;
                                break;
                        }
                    }
                    break;

                case 3:

                    break;

                case 4:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Permise: " + stats.Permis);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Cenzurat: " + stats.Cenzurat);

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Blocat: " + stats.Blocat);

                    Console.ResetColor();
                    break;

                case 0:
                    run = 0;
                    break;

                default:
                    break;

            }

        }
    }

    static void Culoare(ModerationResult r)
    {
        if (r.Verdict == Verdict.Permis)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else if (r.Verdict == Verdict.Cenzurat)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }

        Console.WriteLine("Verdictul este:" + r.Verdict);
        Console.WriteLine("Cuvinte gasite:");
        foreach (var grup in r.Found.GroupBy(x => x, StringComparer.OrdinalIgnoreCase))
            Console.WriteLine("  " + grup.Key + ": " + grup.Count());
        Console.WriteLine("Textul cenzurat:" + r.CensoredText);

        Console.ResetColor();
    }
}

