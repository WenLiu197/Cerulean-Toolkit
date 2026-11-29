using PhiLibrary197.Tips;
using Spectre.Console;

namespace CeruleanToolkit.Cli.Commands.Phigros;

/// <summary>
/// 为 Phigros 命令统一附加一条内置 Tip。
/// </summary>
internal static class PhigrosTipHelper
{
    /// <summary>
    /// 执行同步命令，并在命令结束后打印一条 Tip。
    /// </summary>
    public static int Run(Func<int> action)
    {
        try
        {
            return action();
        }
        finally
        {
            PrintTip();
        }
    }

    /// <summary>
    /// 执行异步命令，并在命令结束后打印一条 Tip。
    /// </summary>
    public static async Task<int> RunAsync(Func<Task<int>> action)
    {
        try
        {
            return await action();
        }
        finally
        {
            PrintTip();
        }
    }

    private static void PrintTip()
    {
        try
        {
            AnsiConsole.MarkupLine($"\n[yellow]Tip:[/] {Markup.Escape(TipProvider.GetTip())}");
        }
        catch (Exception ex)
        {
            // Tip 只是附加信息，加载失败不应影响命令本身的执行结果
            AnsiConsole.MarkupLine($"\n[red]Tip 加载失败：{Markup.Escape(ex.Message)}[/]");
        }
    }
}
