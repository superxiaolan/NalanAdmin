using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Nalan.Bbs.Domain.Shared
{
    [DependsOn(typeof(AbpDddDomainSharedModule))]
    public class NalanBbsDomainSharedModule : AbpModule
    {
    }
}
