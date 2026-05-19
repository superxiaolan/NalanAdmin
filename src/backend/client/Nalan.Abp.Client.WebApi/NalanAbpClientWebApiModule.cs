using Volo.Abp.Modularity;
using Nalan.Abp.HttpApi.Client;

namespace Nalan.Abp.Client.WebApi
{
    [DependsOn(typeof(NalanAbpHttpApiClientModule))]
    public class NalanAbpClientWebApiModule:AbpModule
    {
    }
}
