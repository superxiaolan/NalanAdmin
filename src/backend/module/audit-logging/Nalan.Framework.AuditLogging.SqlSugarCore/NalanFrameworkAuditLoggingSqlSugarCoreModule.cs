using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Nalan.Framework.AuditLogging.Domain;
using Nalan.Framework.AuditLogging.Domain.Repositories;
using Nalan.Framework.AuditLogging.SqlSugarCore.Repositories;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Framework.AuditLogging.SqlSugarCore
{
    [DependsOn(
        typeof(NalanFrameworkAuditLoggingDomainModule),

        typeof(NalanFrameworkSqlSugarCoreModule))]
    public class NalanFrameworkAuditLoggingSqlSugarCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddTransient<IAuditLogRepository, SqlSugarCoreAuditLogRepository>();

        }
    }
}
