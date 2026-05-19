using Volo.Abp.Modularity;
using Nalan.Framework.Ddd.Application;
using Nalan.Framework.TenantManagement.Domain;

namespace Nalan.Framework.TenantManagement.Application
{
    [DependsOn(typeof(NalanFrameworkTenantManagementDomainModule))]
    public class NalanFrameworkTenantManagementApplicationModule: AbpModule
    {

    }
}
