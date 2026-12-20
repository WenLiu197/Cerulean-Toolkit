using CeruleanToolkit.Core.Helpers.Pringting;
using CeruleanToolkit.Core.Models;
using PhiLibrary197.CloudSave;
using PhiLibrary197.CloudSave.HttpModels;
using PhiLibrary197.Scores;

namespace CeruleanToolkit.Core.Services;

public sealed partial class PhigrosService
{
    /// <summary>
    /// 获取云存档
    /// </summary>
    /// <param name="config">应用配置实例</param>
    /// <returns>云存档</returns>
    private static Save GetSave(AppConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Phigros.SessionToken))
        {
            throw new InvalidOperationException("还没有绑定账户，请先使用 'phigros bind' 绑定账号。");
        }

        try
        {
            return new Save(config.Phigros.SessionToken, config.Phigros.IsInternational);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException(
                "配置中的 sessionToken 无效，请重新使用 'phigros bind' 绑定账号。",
                ex);
        }
    }

    /// <summary>
    /// 获取基本用户信息
    /// </summary>
    public async Task<PhigrosPlayerInfo> GetPlayerInfoAsync()
    {
        var config = _configService.GetConfig();
        using var save = GetSave(config);
        var playerInfo = await save.GetPlayerInfoAsync();
        var context = await save.GetSaveContextAsync(_saveIndexLatest);
        var record = context.ReadGameRecord();
        var constantMap = _songDatabase.ToConstantMap();
        var nameMap = _songDatabase.ToNameMap();
        var (_, _, rks) = record.GetSortedListForRks(constantMap, nameMap);
        return BuildPlayerInfo(playerInfo, context, rks);
    }

    /// <summary>
    /// 获取 B30 成绩
    /// </summary>
    public async Task GetB30Async()
    {
        Best30 best30;
        var config = _configService.GetConfig();
        using var save = GetSave(config);
        var playerInfo = await save.GetPlayerInfoAsync();
        var context = await save.GetSaveContextAsync(_saveIndexLatest);
        var record = context.ReadGameRecord();
        var constantMap = _songDatabase.ToConstantMap();
        var nameMap = _songDatabase.ToNameMap();
        var (phis, sorted, rks) = record.GetSortedListForRks(constantMap, nameMap);

        PhigrosPrintingHelper.ShowUserInfo(BuildPlayerInfo(playerInfo, context, rks), config);

        best30 = new Best30(
            Phis: phis,
            Others: sorted.Where(score => !phis.Contains(score)).ToList());
        PhigrosPrintingHelper.ShowB30(best30, this);
    }

    private PhigrosPlayerInfo BuildPlayerInfo(PlayerInfo playerInfo, SaveContext context, double rks)
    {
        GameProgress progress = context.ReadGameProgress();
        var gameUserInfo = context.ReadGameUserInfo();
        var summary = context.ReadSummary();
        var playCounts = new Dictionary<Difficulty, PhigrosPlayCount>
        {
            [Difficulty.EZ] = new(summary.EZPlayRecord.ClearedCount, summary.EZPlayRecord.FullComboCount, summary.EZPlayRecord.PhiCount),
            [Difficulty.HD] = new(summary.HDPlayRecord.ClearedCount, summary.HDPlayRecord.FullComboCount, summary.HDPlayRecord.PhiCount),
            [Difficulty.IN] = new(summary.INPlayRecord.ClearedCount, summary.INPlayRecord.FullComboCount, summary.INPlayRecord.PhiCount),
            [Difficulty.AT] = new(summary.ATPlayRecord.ClearedCount, summary.ATPlayRecord.FullComboCount, summary.ATPlayRecord.PhiCount)
        };
        return new PhigrosPlayerInfo(
            NickName: playerInfo.NickName ?? "Guest",
            Rks: Math.Round(rks, 4).ToString(),
            Intro: gameUserInfo.Intro,
            Data: progress.Money.ToString(),
            Challenge: progress.ChallengeModeRank,
            PlayCounts: playCounts);
    }
}
