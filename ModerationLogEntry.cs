namespace ModeratorApp;

public record ModerationLogEntry(DateTime CreatedAt, string Text, Verdict Verdict);
