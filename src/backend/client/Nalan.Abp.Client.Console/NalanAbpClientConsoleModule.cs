using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Modularity;
using Nalan.Abp.HttpApi.Client;

namespace Nalan.Abp.Client.Console
{
    [DependsOn(typeof(NalanAbpHttpApiClientModule))]
    public class NalanAbpClientConsoleModule:AbpModule
    {
    }
}
