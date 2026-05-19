using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Domain.Shared.OperLog;

namespace Nalan.Framework.Rbac.Application.Contracts.Dtos.OperLog
{
    public class OperationLogGetListInputVo : PagedAllResultRequestDto
    {
        public OperEnum? OperType { get; set; }
        public string? OperUser { get; set; }
        public string? Title { get; set; }
    }
}
