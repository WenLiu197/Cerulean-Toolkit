using PhiLibrary197.CloudSave;

namespace CeruleanToolkit.Core.Extensions;

public static class ChallengeExtension
{
    /// <summary>
    /// 将 <see cref="Challenge"/> 转换为类似 <b>“彩 50”</b> 格式的字符串
    /// </summary>
    public static string ParseChallengeModeRank(this Challenge challenge)
    {
        if (challenge.HasEverDone)
        {
            string rank = challenge.Rank switch
            {
                ChallengeRank.Green => "[#00FA9A]绿",
                ChallengeRank.Blue => "[#00BFFF]蓝",
                ChallengeRank.Red => "[red]红",
                ChallengeRank.Gold => "[yellow]金",
                ChallengeRank.Rainbow => "[#FF69B4]彩",
                _ => "[white]NAN"
            };

            string level = challenge.Level.ToString();

            return $"{rank} {level}[/]";
        }
        return "Null";
    }
}
