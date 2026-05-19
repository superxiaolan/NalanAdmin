using System.Data;

namespace Nalan.Framework.TenantManagement.Application.Contracts.Dtos
{
    public class TenantUpdateInput
    {
        public string? Name { get;  set; }
        public int? EntityVersion { get;  set; }

        public string? TenantConnectionString { get;  set; }

        public SqlSugar.DbType? DbType { get;  set; }
    }
}
