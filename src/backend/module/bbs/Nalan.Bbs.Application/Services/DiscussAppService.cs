using Microsoft.AspNetCore.Authorization;
using SqlSugar;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Users;
using Nalan.Bbs.Application.Contracts.Dtos.Discuss;
using Nalan.Bbs.Application.Contracts.IServices;
using Nalan.Bbs.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Bbs.Application.Services
{
    [Authorize]
    public class DiscussAppService : ApplicationService, IDiscussAppService
    {
        private readonly ISqlSugarRepository<BbsDiscussEntity, Guid> _repository;
        private readonly ICurrentUser _currentUser;

        public DiscussAppService(
            ISqlSugarRepository<BbsDiscussEntity, Guid> repository,
            ICurrentUser currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<DiscussGetOutputDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
            {
                throw new EntityNotFoundException(typeof(BbsDiscussEntity), id);
            }

            var updateable = await _repository.AsUpdateable();
            await updateable
                .SetColumns(x => x.SeeNum == entity.SeeNum + 1)
                .Where(x => x.Id == id)
                .ExecuteCommandAsync();
            entity.SeeNum += 1;

            var dto = ToDto(entity);
            await FillAuthorsAsync(new[] { dto });
            return dto;
        }

        public async Task<PagedResultDto<DiscussGetOutputDto>> GetListAsync(DiscussGetListInput input)
        {
            RefAsync<int> total = 0;
            var queryable = await _repository.AsQueryable();
            var entities = await queryable
                .WhereIF(!string.IsNullOrEmpty(input.Title), x => x.Title.Contains(input.Title!))
                .WhereIF(input.PlateId.HasValue, x => x.PlateId == input.PlateId)
                .WhereIF(input.CreatorId.HasValue, x => x.CreatorId == input.CreatorId)
                .WhereIF(input.IsTop.HasValue, x => x.IsTop == input.IsTop)
                .WhereIF(input.DiscussType.HasValue, x => x.DiscussType == input.DiscussType)
                .OrderBy(x => x.IsTop, OrderByType.Desc)
                .OrderBy(x => x.CreationTime, OrderByType.Desc)
                .ToPageListAsync(
                    input.SkipCount / Math.Max(input.MaxResultCount, 1) + 1,
                    input.MaxResultCount,
                    total);

            var dtos = entities.Select(ToDto).ToList();
            await FillAuthorsAsync(dtos);
            return new PagedResultDto<DiscussGetOutputDto>(total, dtos);
        }

        public async Task<DiscussGetOutputDto> CreateAsync(DiscussCreateInput input)
        {
            var entity = new BbsDiscussEntity
            {
                PlateId = input.PlateId,
                DiscussType = input.DiscussType,
                Title = input.Title,
                Introduction = input.Introduction,
                Content = input.Content,
                Cover = input.Cover,
                PermissionRoleCodes = input.PermissionRoleCodes ?? new List<string>(),
            };
            await _repository.InsertAsync(entity, autoSave: true);
            var dto = ToDto(entity);
            await FillAuthorsAsync(new[] { dto });
            return dto;
        }

        public async Task<DiscussGetOutputDto> UpdateAsync(Guid id, DiscussUpdateInput input)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
            {
                throw new EntityNotFoundException(typeof(BbsDiscussEntity), id);
            }

            EnsureOwnerOrAdmin(entity.CreatorId);

            entity.PlateId = input.PlateId;
            entity.DiscussType = input.DiscussType;
            entity.Title = input.Title;
            entity.Introduction = input.Introduction;
            entity.Content = input.Content;
            entity.Cover = input.Cover;
            entity.PermissionRoleCodes = input.PermissionRoleCodes ?? new List<string>();
            entity.IsTop = input.IsTop;
            await _repository.UpdateAsync(entity, autoSave: true);

            var dto = ToDto(entity);
            await FillAuthorsAsync(new[] { dto });
            return dto;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
            {
                return;
            }
            EnsureOwnerOrAdmin(entity.CreatorId);
            await _repository.DeleteAsync(entity);
        }

        private void EnsureOwnerOrAdmin(Guid? creatorId)
        {
            if (_currentUser.Roles?.Contains("admin") == true)
            {
                return;
            }
            if (creatorId is null || creatorId != _currentUser.Id)
            {
                throw new AbpAuthorizationException("无权操作该帖子");
            }
        }

        private static DiscussGetOutputDto ToDto(BbsDiscussEntity entity)
        {
            return new DiscussGetOutputDto
            {
                Id = entity.Id,
                PlateId = entity.PlateId,
                DiscussType = entity.DiscussType,
                Title = entity.Title,
                Introduction = entity.Introduction,
                Content = entity.Content,
                Cover = entity.Cover,
                IsBan = entity.IsBan,
                IsTop = entity.IsTop,
                SeeNum = entity.SeeNum,
                AgreeNum = entity.AgreeNum,
                PermissionRoleCodes = entity.PermissionRoleCodes ?? new List<string>(),
                CreationTime = entity.CreationTime,
                User = entity.CreatorId.HasValue
                    ? new DiscussAuthorBriefDto { Id = entity.CreatorId.Value }
                    : null,
            };
        }

        /// <summary>
        /// 一次查回当前页所有作者信息，避免 N+1。
        /// 跨 RBAC 模块只读 user 表的稳定字段，不引入 RBAC 类型依赖。
        /// </summary>
        private async Task FillAuthorsAsync(IEnumerable<DiscussGetOutputDto> dtos)
        {
            var creatorIds = dtos
                .Where(d => d.User?.Id is not null)
                .Select(d => d.User!.Id)
                .Distinct()
                .ToList();
            if (creatorIds.Count == 0)
            {
                return;
            }

            // AuthorRow 不带 [SugarTable] 注解 → CodeFirst 不会扫到它去同步 user 表 schema。
            // 通过 .AS("user") 让查询运行时绑定到现存的 user 表。
            var db = await _repository.AsSugarClient();
            var rows = await db.Queryable<AuthorRow>()
                .AS("user")
                .Where(u => creatorIds.Contains(u.Id))
                .ToListAsync();

            var byId = rows.ToDictionary(a => a.Id);
            foreach (var dto in dtos)
            {
                if (dto.User?.Id is Guid uid && byId.TryGetValue(uid, out var row))
                {
                    dto.User = new DiscussAuthorBriefDto
                    {
                        Id = row.Id,
                        UserName = row.UserName ?? string.Empty,
                        Name = row.Name,
                        Nick = row.Nick,
                        Icon = row.Icon,
                    };
                }
            }
        }

        private class AuthorRow
        {
            public Guid Id { get; set; }
            public string? UserName { get; set; }
            public string? Name { get; set; }
            public string? Nick { get; set; }
            public string? Icon { get; set; }
        }
    }
}
