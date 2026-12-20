using CeruleanToolkit.Core.Attributes;
using CeruleanToolkit.Core.Helpers;
using CeruleanToolkit.Core.Interfaces;
using CeruleanToolkit.Core.Models;
using PhiLibrary197.CloudSave;
using PhiLibrary197.CloudSave.HttpModels;
using PhiLibrary197.Scores;
using PhiLibrary197.Songs;

namespace CeruleanToolkit.Core.Services;

/// <summary>
/// 所有 phigros 相关命令的业务逻辑
/// <para>
/// <i>好难……</i>
/// </para>
/// <para>
/// <b>提示: </b>本项目使用的 PhiLibrary197 NuGet 包为 <i>WenLiu97(本仓库所有者)</i> 自己魔改的版本，此包版权归 github@yt6983138 所有，详情见 README.md
/// </para>
/// </summary>
[Service(typeof(IPhigrosService), Lifetime = ServiceLifetime.Transient)]
public sealed partial class PhigrosService : IPhigrosService
{
    private readonly IConfigService _configService;
    private readonly SongDatabase _songDatabase = SongDatabase.LoadFromBuiltIn();
    private const int _saveIndexLatest = 0;

    /// <summary>
    /// 通过构造函数注入 IConfigService
    /// </summary>
    /// <param name="configService">配置服务实例</param>
    public PhigrosService(IConfigService configService)
    {
        _configService = configService ?? throw new ArgumentNullException(nameof(configService));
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
