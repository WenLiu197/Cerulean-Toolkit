using CeruleanToolkit.Core.Attributes;
using CeruleanToolkit.Core.Interfaces;
using Spectre.Console;
using System.CommandLine;

namespace CeruleanToolkit.Cli.Commands.Phigros;

[SubCommand(typeof(PhigrosCommand), Order = 3)]
internal sealed class GetB30Command : Command
{
    public GetB30Command(IPhigrosService phigrosService)
        : base("get-b30", "获取 B30 成绩")
    {
        Aliases.Add("盖特比三零");

        SetAction(async (_, _) =>
            await PhigrosTipHelper.RunAsync(async () =>
            {
                try
                {
                    await phigrosService.GetB30Async();
                    return 0;
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]获取 B30 失败：{Markup.Escape(ex.Message)}[/]");
                    return 1;
                }
            }));
    }
}
