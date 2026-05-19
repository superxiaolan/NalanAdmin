using Microsoft.Extensions.Logging;
using SqlSugar;
using Volo.Abp.DependencyInjection;
using Nalan.Framework.Rbac.SqlSugarCore;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Abp.SqlSugarCore
{
    public class NalanDbContext : SqlSugarDbContext
    {
        public NalanDbContext(IAbpLazyServiceProvider lazyServiceProvider) : base(lazyServiceProvider)
        {
        }
    }
}
