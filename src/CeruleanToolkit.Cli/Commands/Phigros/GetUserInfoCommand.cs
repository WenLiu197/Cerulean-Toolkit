using CeruleanToolkit.Core.Attributes;
using CeruleanToolkit.Core.Helpers.Pringting;
using CeruleanToolkit.Core.Interfaces;
using Spectre.Console;
using System.CommandLine;

namespace CeruleanToolkit.Cli.Commands.Phigros;

[SubCommand(typeof(PhigrosCommand), Order = 2)]
internal sealed class GetUserInfoCommand : Command
{
    public GetUserInfoCommand(IPhigrosService phigrosService, IConfigService configService)
        : base("get-user-info", "获取用户基本信息")
    {
        Aliases.Add("usr-info");

        SetAction(async (parseResult, cancellationToken) =>
            await PhigrosTipHelper.RunAsync(async () =>
            {
                try
                {
                    PhigrosPrintingHelper.ShowUserInfo(await phigrosService.GetPlayerInfoAsync(), configService.GetConfig());
                    return 0;
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]获取用户信息失败：{Markup.Escape(ex.Message)}[/]");
                    return 1;
                }
            }));
    }
}
