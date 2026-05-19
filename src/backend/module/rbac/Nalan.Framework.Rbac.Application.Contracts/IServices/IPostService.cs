using Volo.Abp.Application.Services;
using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Application.Contracts.Dtos.Post;

namespace Nalan.Framework.Rbac.Application.Contracts.IServices
{
    /// <summary>
    /// Post服务抽象
    /// </summary>
    public interface IPostService : INalanCrudAppService<PostGetOutputDto, PostGetListOutputDto, Guid, PostGetListInputVo, PostCreateInputVo, PostUpdateInputVo>
    {

    }
}
