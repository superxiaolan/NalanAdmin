using Volo.Abp.Application.Services;
using Nalan.Bbs.Application.Contracts.Dtos;

namespace Nalan.Bbs.Application.Contracts.IServices
{
    /// <summary>BBS 用户扩展信息服务</summary>
    public interface IBbsUserAppService : IApplicationService
    {
        /// <summary>根据用户 Id 获取 BBS 扩展信息，不存在时按 0 值返回</summary>
        Task<BbsUserProfileDto> GetAsync(Guid id);
    }
}
