using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Nalan.Framework.AuditLogging.Domain.Shared
{
    [DependsOn(typeof(AbpDddDomainSharedModule))]
    public class NalanFrameworkAuditLoggingDomainSharedModule:AbpModule
    {

    }
}
