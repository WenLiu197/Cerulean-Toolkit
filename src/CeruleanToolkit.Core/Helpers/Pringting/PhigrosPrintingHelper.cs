using CeruleanToolkit.Core.Models;
using CeruleanToolkit.Core.Services;
using PhiLibrary197.Scores;
using Spectre.Console;

namespace CeruleanToolkit.Core.Helpers.Pringting;

public static class PhigrosPrintingHelper
{
    public static void ShowUserInfo(PhigrosPlayerInfo info, AppConfig config)
    {
        string challengeModeRank = PhigrosParseHelper.ParseChallengeModeRank(info.Challenge);
        AnsiConsole.MarkupLine($"[yellow]昵称: [/]{info.NickName}");
        if (config.Phigros.ShowUserIntro)
            AnsiConsole.MarkupLine($"[yellow]简介: [/]{info.Intro}");
        AnsiConsole.MarkupLine($"[yellow]Rks: [/]{info.Rks}");
        AnsiConsole.MarkupLine($"[yellow]课题模式: [/]{challengeModeRank}");
        AnsiConsole.MarkupLine($"[yellow]Data: [/]{info.Data}");
        AnsiConsole.MarkupLine($"[yellow]统计: [/]");
        Table playCountTable = BuildPlayCountTable();
        playCountTable.AddRow("EZ", info.PlayCounts[Difficulty.EZ].ClearedCount.ToString(), info.PlayCounts[Difficulty.EZ].FullComboCount.ToString(), info.PlayCounts[Difficulty.EZ].PhiCount.ToString());
        playCountTable.AddRow("HD", info.PlayCounts[Difficulty.HD].ClearedCount.ToString(), info.PlayCounts[Difficulty.HD].FullComboCount.ToString(), info.PlayCounts[Difficulty.HD].PhiCount.ToString());
        playCountTable.AddRow("IN", info.PlayCounts[Difficulty.IN].ClearedCount.ToString(), info.PlayCounts[Difficulty.IN].FullComboCount.ToString(), info.PlayCounts[Difficulty.IN].PhiCount.ToString());
        playCountTable.AddRow("AT", info.PlayCounts[Difficulty.AT].ClearedCount.ToString(), info.PlayCounts[Difficulty.AT].FullComboCount.ToString(), info.PlayCounts[Difficulty.AT].PhiCount.ToString());
        AnsiConsole.Write(playCountTable);
    }

    public static void ShowB30(Best30 score, PhigrosService service)
    {
        // 输出 B30 中的 P 位
        AnsiConsole.Write(new Rule("[bold yellow]Phi 3[/]"));
        Table p3Table = BuildScoreTable(TableType.Phi);
        byte i = 0;
        foreach (var p in score.Phis.Take(3))
        {
            i++;
            var name = p.NameOrDefault;
            var difficulty = PhigrosParseHelper.ParseDifficulty(p.Score.Difficulty);
            var chatConstant = p.ChartConstant.ToString();
            var rks = Math.Round(p.Rks, 1).ToString();
            var status = PhigrosParseHelper.ParseStatus(p.Score.Status);
            var chartScore = p.Score.Score.ToString();
            var acc = p.Score.Accuracy;

            p3Table.AddRow($"P{i}", name, difficulty, chatConstant, rks, status, chartScore, $"{acc}%");
        }
        AnsiConsole.Write(p3Table);

        // 输出 B30 中的 B27 和 Over Flow
        AnsiConsole.Write(new Rule("[bold DeepSkyBlue1]Best 27[/]"));
        Table b27Table = BuildScoreTable(TableType.B27);
        Table overFlowTable = BuildScoreTable(TableType.Others);
        byte j = 0;
        foreach (var s in score.Others.Take(33))
        {
            j++;
            var name = s.NameOrDefault;
            var difficulty = PhigrosParseHelper.ParseDifficulty(s.Score.Difficulty);
            var chatConstant = s.ChartConstant.ToString();
            var rks = Math.Round(s.Rks, 1).ToString();
            var status = PhigrosParseHelper.ParseStatus(s.Score.Status);
            var chartScore = s.Score.Score.ToString();
            var acc = Math.Round(s.Score.Accuracy, 2);

            if (j <= 27)
            {
                // B30
                b27Table.AddRow($"#{j}", name, difficulty, chatConstant, rks, status, chartScore, $"{acc}%");
            }
            else
            {
                // Over Flow
                overFlowTable.AddRow($"#{j}", name, difficulty, chatConstant, rks, status, chartScore, $"{acc}%");
            }
        }
        AnsiConsole.Write(b27Table);
        AnsiConsole.Write(new Rule("[bold]Over Flow[/]"));
        AnsiConsole.Write(overFlowTable);
    }

    private static Table BuildPlayCountTable()
    {
        var table = new Table().RoundedBorder();
        table.BorderColor(Color.White);
        table.AddColumn("难度", col => col.Centered());
        table.AddColumn("Cleared", col => col.Centered());
        table.AddColumn("Full Combo", col => col.Centered());
        table.AddColumn("Phi", col => col.Centered());
        return table;
    }

    /// <summary>
    /// 构建成绩相关的表格
    /// </summary>
    /// <param name="type">表格类型</param>
    private static Table BuildScoreTable(TableType type)
    {
        var table = new Table().RoundedBorder();

        switch (type)
        {
            case TableType.Phi:
                table.BorderColor(Color.Yellow);
                break;
            case TableType.B27:
                table.BorderColor(Color.DeepSkyBlue1);
                break;
            case TableType.Others:
                table.BorderColor(Color.White);
                break;
            default:
                table.BorderColor(Color.White);
                break;
        }

        table.AddColumn("序号", col => col.Centered());
        table.AddColumn("曲名");
        table.AddColumn("难度", col => col.Centered());
        table.AddColumn("定数", col => col.Centered());
        table.AddColumn("单曲 Rks", col => col.Centered());
        table.AddColumn("评级", col => col.Centered());
        table.AddColumn("分数", col => col.Centered());
        table.AddColumn("Acc", col => col.Centered());

        return table;
    }

    private enum TableType
    {
        Phi = 0,
        B27 = 1,
        Others = 2
    }
}