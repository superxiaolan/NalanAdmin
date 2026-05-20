using Volo.Abp.Application.Dtos;

namespace Nalan.Bbs.Application.Contracts.Dtos.Plate
{
    public class PlateGetListInput : PagedAndSortedResultRequestDto
    {
        public string? Name { get; set; }
    }
}
