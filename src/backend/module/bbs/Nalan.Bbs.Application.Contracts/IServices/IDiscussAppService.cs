using Volo.Abp.Application.Services;
using Nalan.Bbs.Application.Contracts.Dtos.Discuss;

namespace Nalan.Bbs.Application.Contracts.IServices
{
    public interface IDiscussAppService :
        ICrudAppService<DiscussGetOutputDto, DiscussGetOutputDto, Guid, DiscussGetListInput, DiscussCreateInput, DiscussUpdateInput>
    {
    }
}
