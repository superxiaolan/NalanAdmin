using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nalan.Abp.Tool.Domain.Shared;
using Nalan.Abp.Tool.Domain.Shared.Options;

namespace Nalan.Abp.Tool.Domain
{
    [DependsOn(typeof(NalanAbpToolDomainSharedModule))]
    public class NalanAbpToolDomainModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            Configure<ToolOptions>(configuration.GetSection("ToolOptions"));
            var toolOptions = new ToolOptions();
            configuration.GetSection("ToolOptions").Bind(toolOptions);
            if (!Directory.Exists(toolOptions.TempDirPath))
            {
                Directory.CreateDirectory(toolOptions.TempDirPath);
            }
            
        }
    }
}
