using Mapster;
using Microsoft.AspNetCore.Identity;
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;
using Nalan.Framework.Rbac.Domain.Managers;
using Nalan.Framework.Rbac.Domain.Repositories;
using Nalan.Framework.Rbac.Domain.Shared.Caches;
using Nalan.Framework.Rbac.Domain.Shared.Dtos;
using Nalan.Framework.Rbac.Domain.Shared.Etos;

namespace Nalan.Framework.Rbac.Domain.EventHandlers
{
    public class UserInfoHandler : ILocalEventHandler<UserRoleMenuQueryEventArgs>, ITransientDependency
    {
        private UserManager _userManager;
        public UserInfoHandler(UserManager userManager)
        {
            _userManager = userManager;
        }
        public async Task HandleEventAsync(UserRoleMenuQueryEventArgs eventData)
        {
            //数据库查询方式
            var result = await _userManager.GetInfoListAsync(eventData.UserIds);
            eventData.Result = result;
        }
    }
}
