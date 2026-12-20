using PhiLibrary197.CloudSave;
using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Models;

public sealed record PhigrosPlayerInfo(
    string NickName,
    double Rks,
    string Intro,
    Money Data,
    Challenge Challenge,
    IReadOnlyDictionary<Difficulty, PhigrosPlayCount> PlayCounts)
{
    public void d() { }
}

public sealed record PhigrosPlayCount(
    short ClearedCount,
    short FullComboCount,
    short PhiCount);