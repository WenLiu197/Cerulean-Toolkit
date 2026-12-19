using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Models;

public sealed record Best30(
    List<CompleteScore> Phis,
    List<CompleteScore> Others);