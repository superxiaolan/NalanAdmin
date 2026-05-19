using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Caching;
using Nalan.Framework.Core;
using Nalan.Framework.WeChat.MiniProgram.Token;

namespace Nalan.Framework.WeChat.MiniProgram;

[DependsOn(typeof(NalanFrameworkCoreModule),
    typeof(AbpCachingModule))]
public class NalanFrameworkWeChatMiniProgramModule: AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var services = context.Services;
        var configuration = context.Services.GetConfiguration();
        Configure<WeChatMiniProgramOptions>(configuration.GetSection("WeChatMiniProgram"));
        services.AddSingleton<IMiniProgramToken, CacheMiniProgramToken>();
    }
}