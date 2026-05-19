using Microsoft.Extensions.Options;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Nalan.Framework.Rbac.Domain.Entities;
using Nalan.Framework.Rbac.Domain.Entities.ValueObjects;
using Nalan.Framework.Rbac.Domain.Shared.Enums;
using Nalan.Framework.Rbac.Domain.Shared.Options;
using Nalan.Framework.SqlSugarCore.Abstractions;

namespace Nalan.Framework.Rbac.SqlSugarCore.DataSeeds
{
    public class UserDataSeed : IDataSeedContributor, ITransientDependency
    {
        private ISqlSugarRepository<UserAggregateRoot> _repository;
        private RbacOptions _options;
        public UserDataSeed(ISqlSugarRepository<UserAggregateRoot> repository, IOptions<RbacOptions> options)
        {
            _repository = repository;
            _options = options.Value;
        }
        public async Task SeedAsync(DataSeedContext context)
        {
            if (!await _repository.IsAnyAsync(x => true))
            {
                var entities = new List<UserAggregateRoot>();
                UserAggregateRoot user1 = new UserAggregateRoot()
                {
                    Name = "超级管理员",
                    UserName = "admin",
                    Nick = "admin",
                    EncryPassword = new EncryPasswordValueObject(_options.AdminPassword),
                    Email = "admin@nalan.local",
                    Phone = 13800000000,
                    Sex = SexEnum.Male,
                    Address = "",
                    Age = 0,
                    Introduction = "",
                    OrderNum = 999,
                    Remark = "",
                    State = true
                };
                user1.BuildPassword();
                entities.Add(user1);

                UserAggregateRoot user2 = new UserAggregateRoot()
                {

                    Name = "测试账号",
                    UserName = "test",
                    Nick = "test",
                    EncryPassword=new EncryPasswordValueObject("123456"),
                    Email = "test@nalan.local",
                    Phone = 15900000000,
                    Sex = SexEnum.Woman,
                    Address = "",
                    Age = 0,
                    Introduction = "",
                    OrderNum = 1,
                    Remark = "",
                    State = true

                };
                user2.BuildPassword();
                entities.Add(user2);

                UserAggregateRoot user3 = new UserAggregateRoot()
                {

                    Name = "游客",
                    UserName = "guest",
                    Nick = "guest",
                    EncryPassword = new EncryPasswordValueObject("123456"),
                    Email = "guest@nalan.local",
                    Phone = 15900000000,
                    Sex = SexEnum.Woman,
                    Address = "",
                    Age = 0,
                    Introduction = "",
                    OrderNum = 1,
                    Remark = "",
                    State = true

                };
                user3.BuildPassword();
                entities.Add(user3);


                await _repository.InsertManyAsync(entities);
            }
        }
    }
}
