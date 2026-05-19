using Volo.Abp.Modularity;
using Nalan.Bbs.Application.Contracts;
using Nalan.Bbs.Domain;
using Nalan.Framework.Ddd.Application;

namespace Nalan.Bbs.Application
{
    [DependsOn(
        typeof(NalanBbsApplicationContractsModule),
        typeof(NalanBbsDomainModule),
        typeof(NalanFrameworkDddApplicationModule)
        )]
    public class NalanBbsApplicationModule : AbpModule
    {
    }
}
