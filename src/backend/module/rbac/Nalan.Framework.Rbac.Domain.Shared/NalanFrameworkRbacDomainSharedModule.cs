using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Nalan.Framework.Mapster;
using Nalan.Framework.Rbac.Domain.Shared.Options;

namespace Nalan.Framework.Rbac.Domain.Shared
{
    [DependsOn(typeof(AbpDddDomainSharedModule),
        typeof(NalanFrameworkMapsterModule)
        )]
    public class NalanFrameworkRbacDomainSharedModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
            Configure<RefreshJwtOptions>(configuration.GetSection(nameof(RefreshJwtOptions)));
            Configure<RbacOptions>(configuration.GetSection(nameof(RbacOptions)));
        }
    }
}