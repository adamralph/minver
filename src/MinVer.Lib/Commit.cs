namespace MinVer.Lib;

internal sealed class Commit(string sha)
{
    internal string Sha { get; } = sha;

    internal string ShortSha => Sha[..Math.Min(7, Sha.Length)];

    internal List<Commit> Parents { get; } = [];

    public override string ToString() => ShortSha;
}
