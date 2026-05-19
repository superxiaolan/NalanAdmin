using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.SettingManagement;
using Volo.Abp.Timing;
using Nalan.Framework.SettingManagement.Domain;

namespace Nalan.Framework.SettingManagement.Application;

[DependsOn(
    typeof(AbpDddApplicationModule),
    typeof(AbpSettingManagementApplicationContractsModule),
    typeof(NalanFrameworkSettingManagementDomainModule),
    typeof(AbpTimingModule)

)]
public class NalanFrameworkSettingManagementApplicationModule : AbpModule
{
}
