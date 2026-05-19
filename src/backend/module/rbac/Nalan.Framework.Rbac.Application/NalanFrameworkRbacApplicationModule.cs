using Lazy.Captcha.Core.Generator;
using Microsoft.Extensions.DependencyInjection;
using Nalan.Framework.Ddd.Application;
using Nalan.Framework.Rbac.Application.Contracts;
using Nalan.Framework.Rbac.Domain;

namespace Nalan.Framework.Rbac.Application
{
    [DependsOn(
        typeof(NalanFrameworkRbacApplicationContractsModule),
        typeof(NalanFrameworkRbacDomainModule),


        typeof(NalanFrameworkDddApplicationModule)
        )]
    public class NalanFrameworkRbacApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var service = context.Services;

            service.AddCaptcha(options =>
            {
                options.CaptchaType = CaptchaType.ARITHMETIC;
            });
        }

        public async override Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
        {
        }
    }
}
