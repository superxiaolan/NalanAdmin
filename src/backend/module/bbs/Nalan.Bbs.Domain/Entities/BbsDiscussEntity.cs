using SqlSugar;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Nalan.Bbs.Domain.Shared.Enums;

namespace Nalan.Bbs.Domain.Entities
{
    /// <summary>BBS 帖子</summary>
    [SugarTable("BbsDiscuss")]
    public class BbsDiscussEntity : FullAuditedAggregateRoot<Guid>
    {
        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>所属板块</summary>
        public Guid? PlateId { get; set; }

        /// <summary>类型</summary>
        public DiscussTypeEnum DiscussType { get; set; } = DiscussTypeEnum.Article;

        /// <summary>标题</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>摘要</summary>
        public string? Introduction { get; set; }

        /// <summary>正文（Markdown / HTML）</summary>
        [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
        public string? Content { get; set; }

        /// <summary>封面图 URL</summary>
        public string? Cover { get; set; }

        /// <summary>是否被封禁</summary>
        public bool IsBan { get; set; }

        /// <summary>是否置顶</summary>
        public bool IsTop { get; set; }

        /// <summary>浏览数</summary>
        public int SeeNum { get; set; }

        /// <summary>点赞数</summary>
        public int AgreeNum { get; set; }

        /// <summary>允许访问的角色编码，JSON 数组，空表示所有角色可见</summary>
        [SugarColumn(IsJson = true)]
        public List<string> PermissionRoleCodes { get; set; } = new();
    }
}
