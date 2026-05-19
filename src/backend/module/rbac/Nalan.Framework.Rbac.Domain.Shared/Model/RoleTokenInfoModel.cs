using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nalan.Framework.Rbac.Domain.Shared.Enums;

namespace Nalan.Framework.Rbac.Domain.Shared.Model
{
    public class RoleTokenInfoModel
    {
        public Guid Id { get; set; }
        public DataScopeEnum DataScope { get; set; }
    }
}
