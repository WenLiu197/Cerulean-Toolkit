using CeruleanToolkit.Core.Attributes;
using CeruleanToolkit.Core.Interfaces;
using Spectre.Console;
using System.CommandLine;

namespace CeruleanToolkit.Cli.Commands.Phigros;

[SubCommand(typeof(PhigrosCommand), Order = 0)]
internal sealed class BindCommand : Command
{
    public BindCommand(IPhigrosService phigrosService)
        : base("bind", "绑定账号命令，获取 sessionToken 并保存到程序配置中")
    {
        Argument<string?> sessionTokenArgument = new("sessionToken")
        {
            Description = "直接指定 25 字符的 sessionToken；省略时进入交互输入",
            Arity = ArgumentArity.ZeroOrOne
        };

        Option<string?> sessionTokenOption = new("--session-token", ["-s"])
        {
            Description = "直接指定 25 字符的 sessionToken（等价于位置参数）",
            Arity = ArgumentArity.ZeroOrOne
        };

        Option<bool> taptapOption = new("--taptap", ["-t"])
        {
            Description = "通过 TapTap 绑定",
            Arity = ArgumentArity.Zero
        };

        Add(sessionTokenArgument);
        Add(sessionTokenOption);
        Add(taptapOption);

        SetAction(async (parseResult, cancellationToken) =>
        {
            return await PhigrosTipHelper.RunAsync(async () =>
            {
                try
                {
                    string? argumentToken = parseResult.GetValue(sessionTokenArgument);
                    string? optionToken = parseResult.GetValue(sessionTokenOption);
                    bool useTaptap = parseResult.GetValue(taptapOption);

                    if (!string.IsNullOrWhiteSpace(argumentToken) &&
                        !string.IsNullOrWhiteSpace(optionToken))
                    {
                        AnsiConsole.MarkupLine("[red]sessionToken 只能指定一次[/]");
                        return 1;
                    }

                    string? token = string.IsNullOrWhiteSpace(argumentToken)
                        ? optionToken
                        : argumentToken;

                    if (useTaptap && !string.IsNullOrWhiteSpace(token))
                    {
                        AnsiConsole.MarkupLine("[red]--taptap 和 sessionToken 只能指定其一哦~~~[/]");
                        return 1;
                    }

                    if (useTaptap)
                        return await phigrosService.BindWithTaptapAsync();

                    return await phigrosService.BindWithSessionTokenAsync(token);
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]绑定失败：{Markup.Escape(ex.Message)}[/]");
                    return 1;
                }
            });
        });
    }
}
