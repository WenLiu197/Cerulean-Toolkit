using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Models;

public sealed record Best30(
    IReadOnlyList<CompleteScore> Phis,
    IReadOnlyList<CompleteScore> Others);