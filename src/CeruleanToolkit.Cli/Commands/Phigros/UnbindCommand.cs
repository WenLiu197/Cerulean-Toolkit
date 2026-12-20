using CeruleanToolkit.Core.Attributes;
using CeruleanToolkit.Core.Interfaces;
using Spectre.Console;
using System.CommandLine;

namespace CeruleanToolkit.Cli.Commands.Phigros;

[SubCommand(typeof(PhigrosCommand), Order = 1)]
internal sealed class UnbindCommand : Command
{
    public UnbindCommand(IPhigrosService phigrosService, IConfigService configService)
        : base("unbind", "解绑账号命令")
    {
        SetAction(parseResult =>
            PhigrosTipHelper.Run(() =>
            {
                try
                {
                    return phigrosService.Unbind(configService.GetConfig());
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]解绑失败：{Markup.Escape(ex.Message)}[/]");
                    return 1;
                }
            }));
    }
}
