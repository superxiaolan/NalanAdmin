using Volo.Abp.Modularity;
using Volo.Abp.TenantManagement;
using Nalan.Framework.Ddd.Application.Contracts;

namespace Nalan.Framework.TenantManagement.Application.Contracts
{
    [DependsOn(typeof(AbpTenantManagementDomainSharedModule),
        typeof(NalanFrameworkDddApplicationContractsModule))]
    public class NalanFrameworkTenantManagementApplicationContractsModule:AbpModule
    {

    }
}
