using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
namespace ModeratorApp;
public class Moderator
{

    private List <string> Testare = new List<string> {"test", "proiect", "ADN"};
public ModerationResult Moderate ( string text )
    {
        int total = 0;
        string cenzurat = text;

        foreach(string cuvant in Testare)
        {
            string pattern = @"\b" + Regex.Escape(cuvant) + @"\b";
            int cate = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;  
            total += cate;
            cenzurat = Regex.Replace(cenzurat, pattern, m => new string('*', m.Length), RegexOptions.IgnoreCase);
        }

        Verdict verdict;
        if(total == 0)
        {
            verdict = Verdict.Permis;
        }else if(total <= 2)
        {
            verdict = Verdict.Cenzurat;
        }
        else
        {
            verdict = Verdict.Blocat;
        }

        return new ModerationResult(text,
        verdict,
        new List <string>(),
        cenzurat);
    }
}