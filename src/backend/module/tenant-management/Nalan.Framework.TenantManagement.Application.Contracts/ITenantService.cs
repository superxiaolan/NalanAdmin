using Nalan.Framework.Ddd.Application.Contracts;
using Nalan.Framework.TenantManagement.Application.Contracts.Dtos;

namespace Nalan.Framework.TenantManagement.Application.Contracts
{
    public interface ITenantService:INalanCrudAppService< TenantGetOutputDto, TenantGetListOutputDto, Guid, TenantGetListInput, TenantCreateInput, TenantUpdateInput>
    {
    }
}
