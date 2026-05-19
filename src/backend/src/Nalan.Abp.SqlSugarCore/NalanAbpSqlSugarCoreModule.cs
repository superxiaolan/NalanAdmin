using Nalan.Abp.Domain;
using Nalan.Abp.SqlSugarCore;
using Nalan.Bbs.SqlSugarCore;
using Nalan.Framework.AuditLogging.SqlSugarCore;
using Nalan.Framework.Mapster;
using Nalan.Framework.Rbac.SqlSugarCore;
using Nalan.Framework.SettingManagement.SqlSugarCore;
using Nalan.Framework.SqlSugarCore;
using Nalan.Framework.TenantManagement.SqlSugarCore;

namespace Nalan.Abp.SqlsugarCore
{
    [DependsOn(
        typeof(NalanAbpDomainModule),
        typeof(NalanFrameworkRbacSqlSugarCoreModule),
        typeof(NalanFrameworkSettingManagementSqlSugarCoreModule),
        typeof(NalanFrameworkAuditLoggingSqlSugarCoreModule),
        typeof(NalanFrameworkTenantManagementSqlSugarCoreModule),
        typeof(NalanBbsSqlSugarCoreModule),
        typeof(NalanFrameworkMapsterModule),
        typeof(NalanFrameworkSqlSugarCoreModule)
    )]
    public class NalanAbpSqlSugarCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddNalanDbContext<NalanDbContext>();
            //默认不开放，可根据项目需要是否Db直接对外开放
            //context.Services.AddTransient(x => x.GetRequiredService<ISqlSugarDbContext>().SqlSugarClient);
        }
    }
}