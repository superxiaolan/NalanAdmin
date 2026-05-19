using Volo.Abp.Application.Services;
using Nalan.Bbs.Application.Contracts.Dtos;
using Nalan.Bbs.Application.Contracts.IServices;
using Nalan.Bbs.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Bbs.Application.Services
{
    public class BbsUserAppService : ApplicationService, IBbsUserAppService
    {
        private readonly ISqlSugarRepository<BbsUserProfileEntity, Guid> _repository;

        public BbsUserAppService(ISqlSugarRepository<BbsUserProfileEntity, Guid> repository)
        {
            _repository = repository;
        }

        public async Task<BbsUserProfileDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetFirstAsync(x => x.UserId == id);
            if (entity is null)
            {
                return new BbsUserProfileDto { UserId = id, Money = 0m };
            }
            return new BbsUserProfileDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Money = entity.Money,
            };
        }
    }
}
