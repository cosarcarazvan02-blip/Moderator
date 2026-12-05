using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
namespace ModeratorApp;

public class Moderator
{

    private List<string> Testare = new List<string> { "test", "proiect", "ADN" };
    public event Action<ModerationResult>? MessageModerated;
    public ModerationResult Moderate(string text)
    {
        int total = 0;
        string cenzurat = text;
        List<string> gasite = new List<string>();

        foreach (string cuvant in Testare)
        {
            string pattern = @"\b" + Regex.Escape(cuvant) + @"\b";
            int cate = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;
            total += cate;
            for (int i = 0; i < cate; i++)
                gasite.Add(cuvant);
            cenzurat = Regex.Replace(cenzurat, pattern, m => new string('*', m.Length), RegexOptions.IgnoreCase);
        }

        Verdict verdict;
        if (total == 0)
        {
            verdict = Verdict.Permis;
        }
        else if (total <= 2)
        {
            verdict = Verdict.Cenzurat;
        }
        else
        {
            verdict = Verdict.Blocat;
        }

        ModerationResult rezultat = new ModerationResult(text, verdict, gasite, cenzurat);
        MessageModerated?.Invoke(rezultat);
        return rezultat;
    }

    public List<string> SortedWords()
    {
        return Testare.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public bool AddWords(string cuvant)
    {
        if (Testare.Contains(cuvant, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }
        else
        {
            Testare.Add(cuvant);
            return true;
        }
    }

    public bool RemoveWords(string cuvant)
    {
        if (Testare.RemoveAll(x => string.Equals(x, cuvant, StringComparison.OrdinalIgnoreCase)) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}