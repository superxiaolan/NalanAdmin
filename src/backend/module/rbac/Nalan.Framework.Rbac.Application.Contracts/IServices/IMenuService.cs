using Volo.Abp.Application.Services;
using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.Rbac.Application.Contracts.Dtos.Menu;
using Nalan.Framework.Rbac.Domain.Shared.Dtos;

namespace Nalan.Framework.Rbac.Application.Contracts.IServices
{
    /// <summary>
    /// Menu服务抽象
    /// </summary>
    public interface IMenuService : INalanCrudAppService<MenuGetOutputDto, MenuGetListOutputDto, Guid, MenuGetListInputVo, MenuCreateInputVo, MenuUpdateInputVo>
    {
        /// <summary>
        /// 获取所有菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<MenuGetListOutputDto>> GetAllListAsync(MenuGetListInputVo input);
        /// <summary>
        /// 获取菜单树
        /// </summary>
        /// <returns>菜单树结构列表</returns>
        Task<List<MenuTreeDto>> GetTreeAsync();
    }
}
