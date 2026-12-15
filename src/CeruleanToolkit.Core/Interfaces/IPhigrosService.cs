using CeruleanToolkit.Core.Models;
using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Interfaces;

public interface IPhigrosService
{
    Task<int> BindWithSessionTokenAsync(string? sessionToken = null);

    Task<int> BindWithTaptapAsync();

    int Unbind(AppConfig config);

    string ParseStatus(ScoreStatus status);

    string ParseDifficulty(Difficulty difficulty);

    Task<PhigrosPlayerInfo> GetPlayerInfoAsync();

    Task GetB30Async();
}