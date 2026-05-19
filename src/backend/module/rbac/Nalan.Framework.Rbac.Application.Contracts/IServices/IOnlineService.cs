using Volo.Abp.Application.Dtos;
using Nalan.Framework.Rbac.Domain.Shared.Model;

namespace Nalan.Framework.Rbac.Application.Contracts.IServices
{
    public interface IOnlineService
    {
      Task< PagedResultDto<OnlineUserModel>> GetListAsync(OnlineUserModel online);
    }
}
