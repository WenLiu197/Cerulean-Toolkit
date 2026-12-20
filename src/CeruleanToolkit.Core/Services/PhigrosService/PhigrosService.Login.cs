using CeruleanToolkit.Core.Helpers.Pringting;
using CeruleanToolkit.Core.Models;
using PhiLibrary197.Authentication;
using PhiLibrary197.CloudSave;
using Spectre.Console;

namespace CeruleanToolkit.Core.Services;

public sealed partial class PhigrosService
{
    /// <summary>
    /// 使用 sessionToken 进行绑定，包括对 sessionToken 有效性的判断。
    /// 未提供 token 时进入交互输入。
    /// </summary>
    public async Task<int> BindWithSessionTokenAsync(string? sessionToken = null)
    {
        AppConfig config = _configService.GetConfig();

        if (!string.IsNullOrWhiteSpace(config.Phigros.SessionToken))
        {
            AnsiConsole.MarkupLine("[red]您已绑定以下账号，请使用 'phigros unbind' 解绑后再试\n[/]");
            await ShowBoundAccountInfoAsync();
            return 1;
        }

        // 支持从命令行传入 token；没有传入时再走交互输入
        string? token = sessionToken?.Trim();

        if (string.IsNullOrEmpty(token))
        {
            token = AnsiConsole.Prompt(new TextPrompt<string>("请输入 25 字符的 [yellow]sessionToken[/]: ")
                .Secret()
                .Validate(text =>
                {
                    if (text.Trim().Length != 25)
                        return ValidationResult.Error("[red]sessionToken 长度错误，请检查后重新输入[/]");

                    return ValidationResult.Success();
                })).Trim();
        }

        if (token.Length != 25)
        {
            AnsiConsole.MarkupLine("[red]sessionToken 长度错误，应为 25 个字符[/]");
            return 1;
        }

        AnsiConsole.MarkupLine("[blue]正在验证 sessionToken 有效性...[/]");

        PhigrosPlayerInfo? pendingPlayerInfo = null;
        config.Phigros.SessionToken = token;

        try
        {
            pendingPlayerInfo = await GetPlayerInfoAsync();
        }
        catch (InvalidOperationException ex)
        {
            config.Phigros.SessionToken = string.Empty;
            AnsiConsole.MarkupLine($"[red]sessionToken 验证失败：{Markup.Escape(ex.Message)}[/]");
            return 1;
        }
        catch (HttpRequestException ex)
        {
            config.Phigros.SessionToken = string.Empty;
            // Token 无效 / 无权限 / 网络错误
            AnsiConsole.MarkupLine($"[red]sessionToken 验证失败：{Markup.Escape(ex.Message)}[/]");
            AnsiConsole.MarkupLine("[red]请检查 sessionToken 是否正确，或稍后重试（可能是网络问题）[/]");
            return 1;
        }
        catch (Exception ex)
        {
            config.Phigros.SessionToken = string.Empty;
            // 其他异常（解密失败、格式错误等）
            AnsiConsole.MarkupLine($"[red]验证过程中发生错误：{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        try
        {
            _configService.Save();
        }
        catch (Exception ex)
        {
            config.Phigros.SessionToken = string.Empty;
            AnsiConsole.MarkupLine($"[red]保存绑定信息失败：{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        AnsiConsole.MarkupLine("[green]sessionToken 绑定成功~~~\n[/]");
        AnsiConsole.MarkupLine("[yellow]请检查您的个人信息:\n[/]");
        try
        {
            PhigrosPrintingHelper.ShowUserInfo(pendingPlayerInfo!, _configService.GetConfig());
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[yellow]账号已绑定，但读取个人信息失败：{Markup.Escape(ex.Message)}[/]");
        }
        return 0;
    }

    /// <summary>
    /// 通过 TapTap 回调监听登录
    /// </summary>
    public async Task<int> BindWithTaptapAsync()
    {
        var config = _configService.GetConfig();

        if (!string.IsNullOrWhiteSpace(config.Phigros.SessionToken))
        {
            AnsiConsole.MarkupLine("[red]您已经绑定以下账号，请使用 'phigros unbind' 解绑后再试\n[/]");
            await ShowBoundAccountInfoAsync();
            return 1;
        }

        // Save 的 isInternational 与登录 API 的 useChinaEndpoint 方向相反
        bool useChinaEndpoint = !config.Phigros.IsInternational;
        string sessionToken;

        try
        {
            using TapTapCallbackServer server = TapTapHelper.StartCallbackLogin(
                port: 0,
                useChinaEndpoint: useChinaEndpoint);

            AnsiConsole.MarkupLine($"请访问以登录: [blue]{server.BeginUrl}[/]");
            AnsiConsole.MarkupLine("[yellow]当提示 “正在打开 Phigros” 时即可返回~[/]");

            TapTapTokenData token = await server.WaitForTokenAsync();
            TapTapProfileData profile = await TapTapHelper.GetProfile(
                token.Data,
                useChinaEndpoint: useChinaEndpoint);

            // 用 TapTap 数据登录 LeanCloud
            sessionToken = await LCHelper.LoginAndGetToken(
                new LCCombinedAuthData(profile.Data, token.Data),
                useChinaEndpoint: useChinaEndpoint);
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]TapTap 登录失败：{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        try
        {
            config.Phigros.SessionToken = sessionToken;
            _configService.Save();
        }
        catch (Exception ex)
        {
            config.Phigros.SessionToken = string.Empty;
            AnsiConsole.MarkupLine($"[red]保存绑定信息失败：{Markup.Escape(ex.Message)}[/]");
            return 1;
        }

        AnsiConsole.MarkupLine("\n[green]登录成功![/]\n");
        AnsiConsole.MarkupLine("[yellow]请检查您的个人信息:[/]\n");
        try
        {
            PhigrosPrintingHelper.ShowUserInfo(await GetPlayerInfoAsync(), _configService.GetConfig());
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[yellow]账号已绑定，但读取个人信息失败：{Markup.Escape(ex.Message)}[/]");
        }
        return 0;
    }

    /// <summary>
    /// 展示当前已绑定账号的信息
    /// </summary>
    private async Task ShowBoundAccountInfoAsync()
    {
        try
        {
            PhigrosPrintingHelper.ShowUserInfo(await GetPlayerInfoAsync(), _configService.GetConfig());
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]读取已绑定账号信息失败：{Markup.Escape(ex.Message)}[/]");
        }
    }

    public int Unbind(AppConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Phigros.SessionToken))
        {
            AnsiConsole.MarkupLine("[red]您还没有绑定账号哦~[/]");
            return 1;
        }
        config.Phigros.SessionToken = string.Empty;
        _configService.Save();
        AnsiConsole.MarkupLine("[green]解绑成功~[/]");
        return 0;
    }
}
