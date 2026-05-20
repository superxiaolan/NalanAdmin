using Volo.Abp.Application.Dtos;
using Nalan.Bbs.Domain.Shared.Enums;

namespace Nalan.Bbs.Application.Contracts.Dtos.Discuss
{
    public class DiscussGetOutputDto : EntityDto<Guid>
    {
        public Guid? PlateId { get; set; }
        public DiscussTypeEnum DiscussType { get; set; } = DiscussTypeEnum.Article;
        public string Title { get; set; } = string.Empty;
        public string? Introduction { get; set; }
        public string? Content { get; set; }
        public string? Cover { get; set; }
        public bool IsBan { get; set; }
        public bool IsTop { get; set; }
        public int SeeNum { get; set; }
        public int AgreeNum { get; set; }
        public List<string> PermissionRoleCodes { get; set; } = new();
        public DateTime CreationTime { get; set; }

        /// <summary>作者简要信息（运行时 join 填充）</summary>
        public DiscussAuthorBriefDto? User { get; set; }

        /// <summary>当前用户是否已点赞，先固定 false，等点赞接口实现后再变</summary>
        public bool IsAgree { get; set; }

        /// <summary>标签，先固定空数组，等标签实现后再填</summary>
        public List<object> Lables { get; set; } = new();
    }
}
