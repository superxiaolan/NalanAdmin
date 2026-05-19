using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Nalan.Bbs.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Bbs.SqlSugarCore.DataSeeds
{
    /// <summary>
    /// 给已存在的所有用户创建一条 BBS 扩展信息（积分=0）
    /// 与 RBAC 的 user 表解耦：通过 SQL 直查 user 表，避免引入 RBAC 类型依赖
    /// </summary>
    public class BbsUserProfileDataSeed : IDataSeedContributor, ITransientDependency
    {
        private readonly ISqlSugarRepository<BbsUserProfileEntity, Guid> _repository;
        private readonly IGuidGenerator _guidGenerator;

        public BbsUserProfileDataSeed(
            ISqlSugarRepository<BbsUserProfileEntity, Guid> repository,
            IGuidGenerator guidGenerator)
        {
            _repository = repository;
            _guidGenerator = guidGenerator;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _repository.IsAnyAsync(x => true))
            {
                return;
            }

            var db = _repository._Db;
            var userIds = await db.Ado.SqlQueryAsync<Guid>("SELECT id FROM \"user\"");
            if (userIds.Count == 0)
            {
                return;
            }

            var entities = userIds
                .Select(uid => new BbsUserProfileEntity(_guidGenerator.Create(), uid, 0m))
                .ToList();
            await _repository.InsertManyAsync(entities);
        }
    }
}
