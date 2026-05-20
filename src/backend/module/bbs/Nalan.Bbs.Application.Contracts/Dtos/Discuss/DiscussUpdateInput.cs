using Nalan.Bbs.Domain.Shared.Enums;

namespace Nalan.Bbs.Application.Contracts.Dtos.Discuss
{
    public class DiscussUpdateInput
    {
        public Guid? PlateId { get; set; }
        public DiscussTypeEnum DiscussType { get; set; } = DiscussTypeEnum.Article;
        public string Title { get; set; } = string.Empty;
        public string? Introduction { get; set; }
        public string? Content { get; set; }
        public string? Cover { get; set; }
        public List<string> PermissionRoleCodes { get; set; } = new();
        public bool IsTop { get; set; }
    }
}
