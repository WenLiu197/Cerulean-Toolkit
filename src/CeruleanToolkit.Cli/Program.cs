using CeruleanToolkit.Cli.Commands;
using CeruleanToolkit.Core;
using CeruleanToolkit.Core.Interfaces;
using CeruleanToolkit.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text;

// 服务注册
var configService = new ConfigService();
configService.Init();

var builder = Host.CreateApplicationBuilder();

// 暂时移除 Host 默认日志输出，后续由项目自己的日志实现接管。
builder.Logging.ClearProviders();
builder.Services.AddSingleton<IConfigService>(configService);
builder.Services.AddAllServices();
builder.Services.AddAllCommands();

using IHost host = builder.Build();

try
{
    Console.OutputEncoding = Encoding.UTF8;
    await host.StartAsync();

    var root = host.Services.BuildRootCommand("Cerulean Toolkit —— 一个多功能工具包");
    return await root.Parse(args).InvokeAsync();
}
finally
{
    await host.StopAsync();
}
