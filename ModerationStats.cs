namespace ModeratorApp;

public class ModerationStats
{
    public int Permis { get; private set; }
    public int Cenzurat { get; private set; }
    public int Blocat { get; private set; }

    public void OnMessageModerated(ModerationResult r)
    {
        if (r.Verdict == Verdict.Permis)
            Permis++;
        else if (r.Verdict == Verdict.Cenzurat)
            Cenzurat++;
        else
            Blocat++;
    }
}