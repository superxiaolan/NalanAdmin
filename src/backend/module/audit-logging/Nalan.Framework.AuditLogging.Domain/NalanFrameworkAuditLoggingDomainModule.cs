using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Auditing;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Nalan.Framework.AuditLogging.Domain.Shared;

namespace Nalan.Framework.AuditLogging.Domain
{
    [DependsOn(typeof(NalanFrameworkAuditLoggingDomainSharedModule),
        
        
        typeof(AbpDddDomainModule),
        typeof(AbpAuditingModule)
        )]
    public class NalanFrameworkAuditLoggingDomainModule:AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {

        }
    }
}
