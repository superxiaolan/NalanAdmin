using SqlSugar;
using Volo.Abp.Domain.Entities;

namespace Nalan.Bbs.Domain.Entities
{
    /// <summary>
    /// BBS 用户扩展信息（积分等）
    /// 通过 UserId 与 RBAC 的 User 表 1:1 关联
    /// </summary>
    [SugarTable("BbsUserProfile")]
    public class BbsUserProfileEntity : AggregateRoot<Guid>
    {
        [SugarColumn(IsPrimaryKey = true)]
        public override Guid Id { get; protected set; }

        /// <summary>关联的用户 Id（rbac.user.id）</summary>
        public Guid UserId { get; set; }

        /// <summary>积分 / 余额</summary>
        public decimal Money { get; set; }

        public BbsUserProfileEntity()
        {
        }

        public BbsUserProfileEntity(Guid id, Guid userId, decimal money = 0m)
        {
            Id = id;
            UserId = userId;
            Money = money;
        }
    }
}
