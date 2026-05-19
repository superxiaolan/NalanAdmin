using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Nalan.Bbs.Domain.Shared;

namespace Nalan.Bbs.Domain
{
    [DependsOn(
        typeof(NalanBbsDomainSharedModule),
        typeof(AbpDddDomainModule)
        )]
    public class NalanBbsDomainModule : AbpModule
    {
    }
}
