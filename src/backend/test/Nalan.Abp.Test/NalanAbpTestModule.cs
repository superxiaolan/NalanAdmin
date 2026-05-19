using Hangfire;
using Hangfire.MemoryStorage;
using StackExchange.Redis;
using Volo.Abp.Auditing;
using Volo.Abp.Autofac;
using Volo.Abp.BackgroundJobs.Hangfire;
using Volo.Abp.BackgroundWorkers;
using Nalan.Abp.Application;
using Nalan.Abp.SqlsugarCore;

namespace Nalan.Abp.Test
{
    [DependsOn(
        typeof(NalanAbpSqlSugarCoreModule),
        typeof(NalanAbpApplicationModule),
        
        typeof(AbpAutofacModule)
        )]
    public class NalanAbpTestModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
        }
    }
}
