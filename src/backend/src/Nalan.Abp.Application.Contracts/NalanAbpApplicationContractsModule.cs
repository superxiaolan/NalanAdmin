using Volo.Abp.SettingManagement;
using Nalan.Abp.Domain.Shared;
using Nalan.Bbs.Application.Contracts;
using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Application.Contracts;
using Nalan.Framework.TenantManagement.Application.Contracts;

namespace Nalan.Abp.Application.Contracts
{
    [DependsOn(
        typeof(NalanAbpDomainSharedModule),

        typeof(NalanFrameworkRbacApplicationContractsModule),
        typeof(AbpSettingManagementApplicationContractsModule),
        typeof(NalanBbsApplicationContractsModule),

        typeof(NalanFrameworkTenantManagementApplicationContractsModule),
        typeof(NalanFrameworkDddApplicationContractsModule))]
    public class NalanAbpApplicationContractsModule:AbpModule
    {

    }
}