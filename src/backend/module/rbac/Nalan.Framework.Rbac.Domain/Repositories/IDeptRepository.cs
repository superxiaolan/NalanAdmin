using Nalan.Framework.Rbac.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Framework.Rbac.Domain.Repositories
{
    public interface IDeptRepository : ISqlSugarRepository<DeptAggregateRoot, Guid>
    {
        Task<List<Guid>> GetChildListAsync(Guid deptId);
        Task<List<DeptAggregateRoot>> GetListRoleIdAsync(Guid roleId);
    }
}
