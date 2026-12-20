using CeruleanToolkit.Core.Models;

namespace CeruleanToolkit.Core.Interfaces;

public interface IPhigrosService
{
    Task<int> BindWithSessionTokenAsync(string? sessionToken = null);

    Task<int> BindWithTaptapAsync();

    int Unbind(AppConfig config);

    Task<PhigrosPlayerInfo> GetPlayerInfoAsync();

    Task GetB30Async();
}