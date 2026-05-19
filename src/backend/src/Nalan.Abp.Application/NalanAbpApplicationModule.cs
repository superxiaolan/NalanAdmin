using Nalan.Abp.Application.Contracts;
using Nalan.Abp.Domain;
using Nalan.Bbs.Application;
using Nalan.Framework.Ddd.Application;
using Nalan.Framework.Rbac.Application;
using Nalan.Framework.SettingManagement.Application;
using Nalan.Framework.TenantManagement.Application;

namespace Nalan.Abp.Application
{
    [DependsOn(
        typeof(NalanAbpApplicationContractsModule),
        typeof(NalanAbpDomainModule),


        typeof(NalanFrameworkRbacApplicationModule),

        typeof(NalanFrameworkTenantManagementApplicationModule),
        typeof (NalanFrameworkSettingManagementApplicationModule),
        typeof(NalanBbsApplicationModule),

        typeof(NalanFrameworkDddApplicationModule)
        )]
    public class NalanAbpApplicationModule : AbpModule
    {
    }
}
