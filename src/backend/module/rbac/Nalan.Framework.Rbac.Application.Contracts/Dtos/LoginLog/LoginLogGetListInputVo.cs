using Nalan.Framework.Ddd;
using Nalan.Framework.Ddd.Application.Contracts;

namespace Nalan.Framework.Rbac.Application.Contracts.Dtos.LoginLog
{
    public class LoginLogGetListInputVo : PagedAllResultRequestDto
    {
        public string? LoginUser { get; set; }

        public string? LoginIp { get; set; }
    }
}
