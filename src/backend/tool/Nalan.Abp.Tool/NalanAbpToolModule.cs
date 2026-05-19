using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Nalan.Abp.Tool.HttpApi.Client;

namespace Nalan.Abp.Tool
{
    [DependsOn(typeof(NalanAbpToolHttpApiClientModule)
        )]
    public class NalanAbpToolModule : AbpModule
    {

        public override void PostConfigureServices(ServiceConfigurationContext context)
        {
           // var configuration = context.Services.GetConfiguration();
            Configure<AbpRemoteServiceOptions>(options =>
            {
                options.RemoteServices.Default =
                     new RemoteServiceConfiguration("https://nalan.local:19009");
                   // new RemoteServiceConfiguration("http://localhost:19002");
            });
        }
    }
}
