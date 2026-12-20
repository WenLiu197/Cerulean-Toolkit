using PhiLibrary197.CloudSave;
using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Models;

public sealed record PhigrosPlayerInfo(
    string NickName,
    string Rks,
    string Intro,
    string Data,
    Challenge Challenge,
    IReadOnlyDictionary<Difficulty, PhigrosPlayCount> PlayCounts);

public sealed record PhigrosPlayCount(
    short ClearedCount,
    short FullComboCount,
    short PhiCount);