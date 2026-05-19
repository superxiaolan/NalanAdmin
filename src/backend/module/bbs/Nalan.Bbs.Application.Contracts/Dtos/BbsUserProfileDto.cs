using Volo.Abp.Application.Dtos;

namespace Nalan.Bbs.Application.Contracts.Dtos
{
    public class BbsUserProfileDto : EntityDto<Guid>
    {
        public Guid UserId { get; set; }
        public decimal Money { get; set; }
    }
}
