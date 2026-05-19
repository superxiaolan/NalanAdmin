using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Application.Contracts.Dtos.OperLog;

namespace Nalan.Framework.Rbac.Application.Contracts.IServices
{
    /// <summary>
    /// OperationLog服务抽象
    /// </summary>
    public interface IOperationLogService : INalanCrudAppService<OperationLogGetListOutputDto, Guid, OperationLogGetListInputVo>
    {

    }
}
