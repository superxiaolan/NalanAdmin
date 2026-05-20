using SqlSugar;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace Nalan.Bbs.Domain.Entities
{
    /// <summary>BBS 板块</summary>
    [SugarTable("BbsPlate")]
    public class BbsPlateEntity : AuditedAggregateRoot<Guid>, ISoftDelete
    {
        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        public bool IsDeleted { get; set; }

        /// <summary>板块名</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>简介</summary>
        public string? Introduction { get; set; }

        /// <summary>图标 URL</summary>
        public string? Icon { get; set; }

        /// <summary>排序</summary>
        public int OrderNum { get; set; }

        /// <summary>是否禁止发帖（false=允许发帖）</summary>
        public bool IsDisableCreateDiscuss { get; set; }

        public BbsPlateEntity()
        {
        }

        public BbsPlateEntity(Guid id, string name, string? introduction = null, int orderNum = 0)
        {
            Id = id;
            Name = name;
            Introduction = introduction;
            OrderNum = orderNum;
        }
    }
}
