using PhiLibrary197.CloudSave;
using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Helpers;

internal class PhigrosParseHelper
{
    /// <summary>
    /// 解析课题模式成绩
    /// </summary>
    internal static string ParseChallengeModeRank(Challenge challenge)
    {
        if (challenge.HasEverDone)
        {
            string rank = challenge.Rank.ToString() switch
            {
                "Green" => "[#00FA9A]绿",
                "Blue" => "[#00BFFF]蓝",
                "Red" => "[red]红",
                "Gold" => "[yellow]金",
                "Rainbow" => "[#FF69B4]彩",
                _ => "NAN"
            };

            string level = challenge.Level.ToString();

            return $"{rank} {level}[/]";
        }
        return "Null";
    }

    internal static string ParseStatus(ScoreStatus status)
    {
        string parsedStatus = string.Empty;
        switch (status)
        {
            case ScoreStatus.Fc:
                parsedStatus = "[bold DeepSkyBlue1]V[/]";
                break;
            case ScoreStatus.Phi:
                parsedStatus = "[bold yellow]φ[/]";
                break;
            case ScoreStatus.Vu:
                parsedStatus = "[bold]V[/]";
                break;
            case ScoreStatus.S:
                parsedStatus = "[bold]S[/]";
                break;
            case ScoreStatus.A:
                parsedStatus = "[bold]A[/]";
                break;
            case ScoreStatus.B:
                parsedStatus = "[bold]B[/]";
                break;
            case ScoreStatus.C:
                parsedStatus = "[bold]C[/]";
                break;
            case ScoreStatus.False:
                parsedStatus = "[bold]F[/]";
                break;
            case ScoreStatus.Bugged:
                parsedStatus = "[red]BUG[/]";
                break;
            case ScoreStatus.NotFc:
                parsedStatus = "[dim]-[/]";
                break;
            default:
                parsedStatus = "?";
                break;
        }

        return parsedStatus;
    }

    internal static string ParseDifficulty(Difficulty difficulty)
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
