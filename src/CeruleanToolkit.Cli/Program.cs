using CeruleanToolkit.Cli.Commands;
using CeruleanToolkit.Core;
using CeruleanToolkit.Core.Interfaces;
using CeruleanToolkit.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

// 服务注册
var configService = new ConfigService();
configService.Init();

var services = new ServiceCollection();
services.AddSingleton<IConfigService>(configService);
services.AddAllServices();
services.AddAllCommands();

await using ServiceProvider provider = services.BuildServiceProvider();

Console.OutputEncoding = Encoding.UTF8;

var root = provider.BuildRootCommand("Cerulean Toolkit —— 一个多功能工具包");
return await root.Parse(args).InvokeAsync();
