using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Nalan.Framework.Rbac.Domain.Entities;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Framework.Rbac.SqlSugarCore.DataSeeds
{
    public class UserRoleDataSeed : IDataSeedContributor, ITransientDependency
    {
        private readonly ISqlSugarRepository<UserRoleEntity> _userRoleRepository;
        private readonly ISqlSugarRepository<UserAggregateRoot> _userRepository;
        private readonly ISqlSugarRepository<RoleAggregateRoot> _roleRepository;

        public UserRoleDataSeed(
            ISqlSugarRepository<UserRoleEntity> userRoleRepository,
            ISqlSugarRepository<UserAggregateRoot> userRepository,
            ISqlSugarRepository<RoleAggregateRoot> roleRepository)
        {
            _userRoleRepository = userRoleRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            if (await _userRoleRepository.IsAnyAsync(x => true))
            {
                return;
            }

            var pairs = new (string UserName, string RoleCode)[]
            {
                ("admin", "admin"),
                ("test", "test"),
                ("guest", "common"),
            };

            var entities = new List<UserRoleEntity>();
            foreach (var (userName, roleCode) in pairs)
            {
                var user = await _userRepository.GetFirstAsync(x => x.UserName == userName);
                var role = await _roleRepository.GetFirstAsync(x => x.RoleCode == roleCode);
                if (user is null || role is null)
                {
                    continue;
                }

                entities.Add(new UserRoleEntity
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                });
            }

            if (entities.Count > 0)
            {
                await _userRoleRepository.InsertManyAsync(entities);
            }
        }
    }
}
