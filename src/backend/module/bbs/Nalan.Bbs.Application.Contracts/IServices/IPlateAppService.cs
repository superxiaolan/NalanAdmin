using Volo.Abp.Application.Services;
using Nalan.Bbs.Application.Contracts.Dtos.Plate;

namespace Nalan.Bbs.Application.Contracts.IServices
{
    public interface IPlateAppService :
        ICrudAppService<PlateGetOutputDto, PlateGetOutputDto, Guid, PlateGetListInput, PlateCreateInput, PlateUpdateInput>
    {
    }
}
