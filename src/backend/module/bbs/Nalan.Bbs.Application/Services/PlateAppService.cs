using SqlSugar;
using Volo.Abp.Application.Dtos;
using Nalan.Bbs.Application.Contracts.Dtos.Plate;
using Nalan.Bbs.Application.Contracts.IServices;
using Nalan.Bbs.Domain.Entities;
using Nalan.Framework.Ddd.Application;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Bbs.Application.Services
{
    public class PlateAppService :
        NalanCrudAppService<BbsPlateEntity, PlateGetOutputDto, PlateGetOutputDto, Guid, PlateGetListInput, PlateCreateInput, PlateUpdateInput>,
        IPlateAppService
    {
        private readonly ISqlSugarRepository<BbsPlateEntity, Guid> _repository;

        public PlateAppService(ISqlSugarRepository<BbsPlateEntity, Guid> repository) : base(repository)
        {
            _repository = repository;
        }

        public override async Task<PagedResultDto<PlateGetOutputDto>> GetListAsync(PlateGetListInput input)
        {
            RefAsync<int> total = 0;
            var queryable = await _repository.AsQueryable();
            var entities = await queryable
                .WhereIF(!string.IsNullOrEmpty(input.Name), x => x.Name.Contains(input.Name!))
                .OrderBy(x => x.OrderNum, OrderByType.Asc)
                .OrderBy(x => x.CreationTime, OrderByType.Desc)
                .ToPageListAsync(
                    input.SkipCount / Math.Max(input.MaxResultCount, 1) + 1,
                    input.MaxResultCount,
                    total);

            var dtos = ObjectMapper.Map<List<BbsPlateEntity>, List<PlateGetOutputDto>>(entities);
            return new PagedResultDto<PlateGetOutputDto>(total, dtos);
        }
    }
}
