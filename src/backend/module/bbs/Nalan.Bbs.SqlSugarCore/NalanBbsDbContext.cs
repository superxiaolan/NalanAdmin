using Volo.Abp.DependencyInjection;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Bbs.SqlSugarCore
{
    public class NalanBbsDbContext : SqlSugarDbContext
    {
        public NalanBbsDbContext(IAbpLazyServiceProvider lazyServiceProvider) : base(lazyServiceProvider)
        {
        }
    }
}
