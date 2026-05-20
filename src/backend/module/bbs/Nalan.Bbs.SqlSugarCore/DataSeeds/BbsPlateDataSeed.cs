using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Nalan.Bbs.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Bbs.SqlSugarCore.DataSeeds
{
    public class BbsPlateDataSeed : IDataSeedContributor, ITransientDependency
    {
        private readonly ISqlSugarRepository<BbsPlateEntity, Guid> _repository;
        private readonly IGuidGenerator _guidGenerator;

        public BbsPlateDataSeed(
            ISqlSugarRepository<BbsPlateEntity, Guid> repository,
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

            var entities = new List<BbsPlateEntity>
            {
                new(_guidGenerator.Create(), "技术交流", "讨论编程、框架、工具与最佳实践", 100),
                new(_guidGenerator.Create(), "日常杂谈", "生活、随笔、灌水", 200),
                new(_guidGenerator.Create(), "问答求助", "提问与寻求帮助", 300),
            };
            await _repository.InsertManyAsync(entities);
        }
    }
}
