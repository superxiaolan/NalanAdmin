using Volo.Abp.Modularity;
using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Domain.Shared;

namespace Nalan.Framework.Rbac.Application.Contracts
{
    [DependsOn(
        typeof(NalanFrameworkRbacDomainSharedModule),


        typeof(NalanFrameworkDddApplicationContractsModule))]
    public class NalanFrameworkRbacApplicationContractsModule : AbpModule
    {

    }
}