using Volo.Abp.Modularity;
using Nalan.Bbs.Domain.Shared;
using Nalan.Framework.Ddd.Application.Contracts;

namespace Nalan.Bbs.Application.Contracts
{
    [DependsOn(
        typeof(NalanBbsDomainSharedModule),
        typeof(NalanFrameworkDddApplicationContractsModule)
        )]
    public class NalanBbsApplicationContractsModule : AbpModule
    {
    }
}
