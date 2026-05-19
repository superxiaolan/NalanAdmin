using Nalan.Abp.Tool.Application.Contracts;
using Nalan.Abp.Tool.Domain;

namespace Nalan.Abp.Tool.Application
{
    [DependsOn(typeof(NalanAbpToolApplicationContractsModule),
        typeof(NalanAbpToolDomainModule))]
    public class NalanAbpToolApplicationModule:AbpModule
    {

    }
}
