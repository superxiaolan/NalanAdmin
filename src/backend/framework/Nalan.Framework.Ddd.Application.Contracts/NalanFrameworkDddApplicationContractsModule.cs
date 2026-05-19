using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace Nalan.Framework.Ddd.Application.Contracts
{
    /// <summary>
    /// Nalan框架DDD应用层契约模块
    /// </summary>
    [DependsOn(typeof(AbpDddApplicationContractsModule))]
    public class NalanFrameworkDddApplicationContractsModule : AbpModule
    {
    }
}
