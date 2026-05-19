using Volo.Abp.Caching;
using Volo.Abp.Domain;
using Nalan.Abp.Domain.Shared;
using Nalan.Bbs.Domain;
using Nalan.Framework.AuditLogging.Domain;
using Nalan.Framework.Mapster;
using Nalan.Framework.Rbac.Domain;
using Nalan.Framework.SettingManagement.Domain;
using Nalan.Framework.TenantManagement.Domain;

namespace Nalan.Abp.Domain
{
    [DependsOn(
        typeof(NalanAbpDomainSharedModule),

        typeof(NalanFrameworkTenantManagementDomainModule),
        typeof(NalanFrameworkRbacDomainModule),
        typeof(NalanFrameworkAuditLoggingDomainModule),
        typeof(NalanFrameworkSettingManagementDomainModule),
        typeof(NalanBbsDomainModule),

        typeof(NalanFrameworkMapsterModule),
        typeof(AbpDddDomainModule),
        typeof(AbpCachingModule)
        )]
    public class NalanAbpDomainModule : AbpModule
    {

    }
}