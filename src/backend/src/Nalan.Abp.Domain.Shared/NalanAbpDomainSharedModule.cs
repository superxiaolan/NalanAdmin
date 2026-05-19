using Volo.Abp.Domain;
using Volo.Abp.SettingManagement;
using Nalan.Bbs.Domain.Shared;
using Nalan.Framework.AuditLogging.Domain.Shared;
using Nalan.Framework.Rbac.Domain.Shared;

namespace Nalan.Abp.Domain.Shared
{
    [DependsOn(
        typeof(NalanFrameworkRbacDomainSharedModule),
        typeof(NalanFrameworkAuditLoggingDomainSharedModule),
        typeof(NalanBbsDomainSharedModule),

        typeof(AbpSettingManagementDomainSharedModule),
        typeof(AbpDddDomainSharedModule))]
    public class NalanAbpDomainSharedModule : AbpModule
    {

    }
}