using Volo.Abp.Modularity;
using Nalan.Framework.TenantManagement.Domain;

namespace Nalan.Framework.TenantManagement.SqlSugarCore
{
    [DependsOn(typeof(NalanFrameworkTenantManagementDomainModule))]
    public class NalanFrameworkTenantManagementSqlSugarCoreModule : AbpModule
    {
    }
}
