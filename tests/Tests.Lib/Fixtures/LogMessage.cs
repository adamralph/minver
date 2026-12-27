namespace Tests.Lib.Fixtures;

internal sealed class LogMessage
{
    internal LogMessage(LogLevel level, string text, int code) => (Level, Text, Code) = (level, text, code);

    internal LogLevel Level { get; }
    internal string Text { get; }
    internal int Code { get; }

    public override string ToString() => $"{Level}:".PadRight(7) + $"{(Code != 0 ? $"{Code}" : "")}{Text}";
}
