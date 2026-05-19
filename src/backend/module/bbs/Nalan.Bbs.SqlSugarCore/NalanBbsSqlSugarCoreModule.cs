using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Nalan.Bbs.Domain;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Bbs.SqlSugarCore
{
    [DependsOn(
        typeof(NalanBbsDomainModule),
        typeof(NalanFrameworkSqlSugarCoreModule)
        )]
    public class NalanBbsSqlSugarCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddNalanDbContext<NalanBbsDbContext>();
        }
    }
}
