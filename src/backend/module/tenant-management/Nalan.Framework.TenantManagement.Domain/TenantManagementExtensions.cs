using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Framework.TenantManagement.Domain
{
    public static class TenantManagementExtensions
    {
        public static IDisposable ChangeDefalut(this ICurrentTenant currentTenant)
        {
            return currentTenant.Change(null, ConnectionStrings.DefaultConnectionStringName);
        }
    }
}
