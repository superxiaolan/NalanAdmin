using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Nalan.Framework.Core;


namespace Nalan.Framework.AspNetCore.Authentication.OAuth
{
    /// <summary>
    /// 本模块轮子来自 AspNet.Security.OAuth.QQ;
    /// </summary>
    [DependsOn(typeof(NalanFrameworkAspNetCoreModule))]
    public class NalanFrameworkAspNetCoreAuthenticationOAuthModule:AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var service = context.Services;
            service.AddHttpClient();
        }
    }
}
