using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Nalan.Framework.SettingManagement.Domain;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Framework.SettingManagement.SqlSugarCore
{
    [DependsOn(
        typeof(NalanFrameworkSettingManagementDomainModule),
        typeof(NalanFrameworkSqlSugarCoreModule)
        )]
    public class NalanFrameworkSettingManagementSqlSugarCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var services = context.Services;
            services.AddTransient<ISettingRepository, SqlSugarCoreSettingRepository>();
        }
    }
}
