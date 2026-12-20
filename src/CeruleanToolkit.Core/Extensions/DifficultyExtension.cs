using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Extensions;

public static class DifficultyExtension
{
    public static string ParseDifficulty(this Difficulty difficulty)
    {
        string parsedDifficulty = string.Empty;
        switch (difficulty)
        {
            case Difficulty.EZ:
                parsedDifficulty = "[#00FA9A]EZ[/]";
                break;
            case Difficulty.HD:
                parsedDifficulty = "[#00BFFF]HD[/]";
                break;
            case Difficulty.IN:
                parsedDifficulty = "[red]IN[/]";
                break;
            case Difficulty.AT:
                parsedDifficulty = "[white]AT[/]";
                break;
            case Difficulty.Legacy:
                parsedDifficulty = "[#FF69B4]Legacy[/]";
                break;
            case Difficulty.SP:
                parsedDifficulty = "[#FF69B4]SP[/]";
                break;
            default:
                parsedDifficulty = "[white]?[/]";
                break;
        }
        return parsedDifficulty;
    }
}
