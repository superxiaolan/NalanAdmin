using Nalan.Framework.Rbac.Domain.Shared.Enums;

namespace Nalan.Framework.Rbac.Application.Contracts.Dtos.Role
{
    public class UpdateDataScopeInput
    {
        public Guid RoleId { get; set; }

        public List<Guid>? DeptIds { get; set; }

        public DataScopeEnum DataScope { get; set; }
    }
}
