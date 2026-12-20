using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Extensions;

public static class SongStatus
{
    public static string ParseStatus(this ScoreStatus status)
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
}
