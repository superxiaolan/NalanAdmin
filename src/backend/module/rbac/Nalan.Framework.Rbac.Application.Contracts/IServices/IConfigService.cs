using Volo.Abp.Application.Services;
using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Application.Contracts.Dtos.Config;

namespace Nalan.Framework.Rbac.Application.Contracts.IServices
{
    /// <summary>
    /// Config服务抽象
    /// </summary>
    public interface IConfigService : INalanCrudAppService<ConfigGetOutputDto, ConfigGetListOutputDto, Guid, ConfigGetListInputVo, ConfigCreateInputVo, ConfigUpdateInputVo>
    {

    }
}
