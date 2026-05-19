using Volo.Abp.Modularity;
using Nalan.Framework.Mapster;
using Nalan.Framework.Rbac.Domain;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Framework.Rbac.SqlSugarCore
{
    [DependsOn(
        typeof(NalanFrameworkRbacDomainModule),

        typeof(NalanFrameworkMapsterModule),
        typeof(NalanFrameworkSqlSugarCoreModule)
        )]
    public class NalanFrameworkRbacSqlSugarCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddNalanDbContext<NalanRbacDbContext>();
        }
    }
}