using ModeratorApp;
using System.Diagnostics;
using Microsoft.Data.Sqlite;

class Program
{
    public static async Task Main(string[] args)
    {
        Moderator m = new Moderator();
        var repo = KeywordRepository.Instance;
        var logRepo = ModerationLogRepository.Instance;

        try
        {
            await repo.InitializeAsync();
            await logRepo.InitializeAsync();

            List<string> cuvinte = await repo.GetAllAsync();

            if (cuvinte.Count == 0)
            {
                await repo.AddAsync("test");
                await repo.AddAsync("proiect");
                await repo.AddAsync("ADN");
                cuvinte = await repo.GetAllAsync();
            }

            m.LoadWords(cuvinte);
        }
        catch (SqliteException ex)
        {
            Console.WriteLine("Nu s-a putut deschide baza de date: " + ex.Message);
            return;
        }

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

            string? text = Console.ReadLine();
            int option;

            while (!int.TryParse(text, out option) || option < 0 || option > 4)
            {
                Console.WriteLine("Optiune invalida! Alege un numar intre 0 si 4.");
                Console.Write("Alege: ");
                text = Console.ReadLine();
            }
            try
            {
                switch (option)
                {
                    case 1:
                        Console.Write("Introduceti mesajul: ");
                        string mesaj = (Console.ReadLine() ?? "").Trim();

                        while (mesaj.Length == 0 || mesaj.Length > 500)
                        {
                            if (mesaj.Length == 0)
                                Console.WriteLine("Mesajul nu poate fi gol!");
                            else
                                Console.WriteLine("Mesajul poate avea maxim 500 de caractere!");

                            Console.Write("Introduceti mesajul: ");
                            mesaj = (Console.ReadLine() ?? "").Trim();
                        }

                        ModerationResult rezultat = m.Moderate(mesaj);
                        await logRepo.LogAsync(rezultat);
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

                            string? subText = Console.ReadLine();
                            int sub;

                            while (!int.TryParse(subText, out sub) || sub < 0 || sub > 3)
                            {
                                Console.WriteLine("Optiune invalida! Alege un numar intre 0 si 3.");
                                Console.Write("Alege: ");
                                subText = Console.ReadLine();
                            }

                            switch (sub)
                            {
                                case 1:
                                    Console.WriteLine("Cuvinte: " + string.Join(", ", m.SortedWords()));
                                    break;

                                case 2:
                                    Console.Write("Cuvant nou: ");
                                    string nou = (Console.ReadLine() ?? "").Trim();

                                    while (nou.Length == 0 || nou.Length > 64)
                                    {
                                        if (nou.Length == 0)
                                            Console.WriteLine("Cuvantul nu poate fi gol!");
                                        else
                                            Console.WriteLine("Cuvantul poate avea maxim 64 de caractere!");

                                        Console.Write("Cuvant nou: ");
                                        nou = (Console.ReadLine() ?? "").Trim();
                                    }

                                    if (await repo.AddAsync(nou))
                                    {
                                        m.AddWords(nou);
                                        Console.WriteLine("Adaugat.");
                                    }
                                    else
                                        Console.WriteLine("Cuvantul exista deja in lista!");
                                    break;

                                case 3:
                                    Console.Write("Cuvant de sters: ");
                                    string deSters = (Console.ReadLine() ?? "").Trim();
                                    Console.Write("Sigur stergi? (d/n): ");
                                    string raspuns = (Console.ReadLine() ?? "").Trim().ToLower();

                                    if (raspuns == "d")
                                    {
                                        if (await repo.DeleteAsync(deSters))
                                        {
                                            m.RemoveWords(deSters);
                                            Console.WriteLine("Sters.");
                                        }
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
                        Console.Write("Calea fisierului: ");
                        string path = (Console.ReadLine() ?? "").Trim();

                        while (!File.Exists(path))
                        {
                            Console.WriteLine("Fisierul nu exista! Incearca din nou.");
                            Console.Write("Calea fisierului: ");
                            path = (Console.ReadLine() ?? "").Trim();
                        }

                        var sw = Stopwatch.StartNew();
                        int total = 0, permise = 0, cenzurate = 0, blocate = 0;

                        await foreach (string line in File.ReadLinesAsync(path))
                        {
                            if (string.IsNullOrWhiteSpace(line))
                                continue;

                            ModerationResult r = m.Moderate(line.Trim());
                            await logRepo.LogAsync(r);
                            total++;

                            if (r.Verdict == Verdict.Permis)
                                permise++;
                            else if (r.Verdict == Verdict.Cenzurat)
                                cenzurate++;
                            else
                                blocate++;
                        }

                        sw.Stop();

                        Console.WriteLine();
                        Console.WriteLine("=== RAPORT ===");
                        Console.WriteLine("Total mesaje: " + total);
                        Console.WriteLine("Permise: " + permise);
                        Console.WriteLine("Cenzurate: " + cenzurate);
                        Console.WriteLine("Blocate: " + blocate);
                        Console.WriteLine("Durata: " + sw.ElapsedMilliseconds + " ms");

                        break;

                    case 4:
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Permise: " + stats.Permis);

                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Cenzurat: " + stats.Cenzurat);

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Blocat: " + stats.Blocat);

                        Console.ResetColor();

                        Console.WriteLine("Ultimele moderari:");
                        foreach (var e in await logRepo.GetRecentAsync(5))
                            Console.WriteLine($"  {e.CreatedAt:dd.MM HH:mm} [{e.Verdict}] {e.Text}");

                        break;

                    case 0:
                        run = 0;
                        break;

                    default:
                        break;

                }
            }
            catch (SqliteException ex)
            {
                Console.WriteLine("Eroare la baza de date: " + ex.Message);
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

