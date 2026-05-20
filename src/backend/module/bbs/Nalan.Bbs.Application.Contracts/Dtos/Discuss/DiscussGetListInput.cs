using Volo.Abp.Application.Dtos;
using Nalan.Bbs.Domain.Shared.Enums;

namespace Nalan.Bbs.Application.Contracts.Dtos.Discuss
{
    public class DiscussGetListInput : PagedAndSortedResultRequestDto
    {
        public string? Title { get; set; }
        public Guid? PlateId { get; set; }
        public Guid? CreatorId { get; set; }
        public bool? IsTop { get; set; }
        public DiscussTypeEnum? DiscussType { get; set; }
    }
}
