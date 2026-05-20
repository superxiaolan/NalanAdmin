# 04 · 数据库

NalanAdmin 用 [SqlSugar](https://www.donet5.com/Home/Doc) 作 ORM，默认 PostgreSQL，启动时 CodeFirst 自动建表。

## 1. 默认连接

`src/backend/src/Nalan.Abp.Web/appsettings.json`：

```json
"DbList": [ "Sqlite", "Mysql", "Sqlserver", "Oracle", "PostgreSQL" ],
"DbConnOptions": {
  "Url": "HOST=localhost;PORT=5432;DATABASE=nalan_admin;USERID=postgres;PASSWORD=postgres",
  "DbType": "PostgreSQL",
  "EnabledReadWrite": false,
  "EnabledCodeFirst": true,
  "EnabledSqlLog": true,
  "EnabledDbSeed": true,
  "EnableUnderLine": false,
  "EnabledSaasMultiTenancy": true,
  "EnabledConcurrencyException": false
}
```

本地覆盖写 `appsettings.Development.json`（被 `.gitignore` 排除）。

## 2. 切换数据库类型

把 `DbType` 改成 `DbList` 里的任一枚举名，再换对应连接串：

| DbType | 连接串模板 |
|---|---|
| `Sqlite` | `DataSource=nalan.db` |
| `Mysql` | `server=localhost;port=3306;database=nalan_admin;user id=root;password=root` |
| `Sqlserver` | `Data Source=.;Initial Catalog=nalan_admin;User ID=sa;password=...` |
| `Oracle` | `Data Source=...;User ID=...;Password=...` |
| `PostgreSQL` | `HOST=localhost;PORT=5432;DATABASE=nalan_admin;USERID=postgres;PASSWORD=postgres` |

SqlSugar 内置驱动覆盖所有这些，**不需要装额外 NuGet 包**。

底层兜底在 `framework/Nalan.Framework.SqlSugarCore/SqlSugarDbContextFactory.cs:164`：当配置未给 DbType 时默认走 PostgreSQL，可改。

## 3. CodeFirst 行为

启动时 `framework/Nalan.Framework.SqlSugarCore/NalanFrameworkSqlSugarCoreModule.cs` 的 `OnPreApplicationInitializationAsync` 干这件事：

```csharp
var entityTypes = moduleContainer.Modules
    .SelectMany(m => m.Assembly.GetTypes())
    .Where(t => t.GetCustomAttribute<IgnoreCodeFirstAttribute>() == null
        && t.GetCustomAttribute<SugarTable>() != null
        && t.GetCustomAttribute<SplitTableAttribute>() == null)
    .ToList();

db.CopyNew().CodeFirst.InitTables(entityTypes.ToArray());
```

也就是：**所有已加载的 ABP 模块里，凡是带 `[SugarTable]` 注解的类，都会被 SqlSugar 看作"应该存在的表定义"**，然后做 schema 同步：

- 表不存在 → CREATE TABLE
- 表存在但缺列 → ALTER TABLE ADD COLUMN
- 表存在但**有列在类里没声明** → ⚠️ 删掉那一列

第 3 点就是下面要讲的陷阱来源。

## 4. ⚠️ SugarTable 陷阱

**症状**：某个 RBAC 自带的表（如 `user`、`role`）启动时突然丢了一堆列，再启动就因为 `column "isdeleted" does not exist` 而崩。

**根因**：项目里有某个类同样挂了 `[SugarTable("user")]`，但只声明了少量列，CodeFirst 把它当作 user 表的真身去同步。

**真实案例**：早期我们写跨模块查 user 表的代码这样写过：

```csharp
[SugarTable("user")]            // ← 危险
private class AuthorRow {
    public Guid Id { get; set; }
    public string? UserName { get; set; }
    public string? Nick { get; set; }
}

// 然后
db.Queryable<AuthorRow>().Where(...).ToListAsync();
```

下次启动 user 表就只剩这 3 列。

**正确做法**（见 `module/bbs/Nalan.Bbs.Application/Services/DiscussAppService.cs`）：辅助查询类不要挂 `[SugarTable]`，用 `.AS("table_name")` 运行时绑定即可：

```csharp
private class AuthorRow {       // ← 没有 [SugarTable]，CodeFirst 不会扫到
    public Guid Id { get; set; }
    public string? UserName { get; set; }
    public string? Nick { get; set; }
}

db.Queryable<AuthorRow>()
    .AS("user")                  // ← 运行时绑定到 user 表
    .Where(u => ids.Contains(u.Id))
    .ToListAsync();
```

**规则一句话**：`[SugarTable]` 只挂在该模块"拥有"的实体上。需要读其他模块的表用 `.AS(name)`。

## 5. 种子数据

继承 `IDataSeedContributor` + `ITransientDependency` 即可，ABP 启动时会自动发现并执行：

```csharp
public class FooDataSeed : IDataSeedContributor, ITransientDependency
{
    private readonly ISqlSugarRepository<FooEntity, Guid> _repo;
    public FooDataSeed(ISqlSugarRepository<FooEntity, Guid> repo) => _repo = repo;

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _repo.IsAnyAsync(x => true)) return;   // 幂等：已经有数据就跳过
        await _repo.InsertManyAsync(new[] { new FooEntity { ... } });
    }
}
```

执行顺序由 DI 解析决定，不保证。**别让种子互相依赖**；跨模块的关联数据（比如"给 admin 用户加 admin 角色"）就在自己模块的 seed 里通过 `username='admin'` 这种稳定字段去查找，不要靠 ID。

参考：

- `module/rbac/Nalan.Framework.Rbac.SqlSugarCore/DataSeeds/UserDataSeed.cs`
- `module/rbac/Nalan.Framework.Rbac.SqlSugarCore/DataSeeds/UserRoleDataSeed.cs`
- `module/bbs/Nalan.Bbs.SqlSugarCore/DataSeeds/BbsUserProfileDataSeed.cs`

## 6. 仓储使用

每个模块 `AddNalanDbContext<XxxDbContext>()` 注册后，注入 `ISqlSugarRepository<TEntity, TKey>` 就能用：

```csharp
public class FooService(ISqlSugarRepository<FooEntity, Guid> repo)
{
    public async Task DoStuff()
    {
        var entity = await repo.GetByIdAsync(id);
        var list = await (await repo.AsQueryable())
            .WhereIF(!string.IsNullOrEmpty(name), x => x.Name.Contains(name))
            .ToListAsync();
        await repo.InsertAsync(new FooEntity { ... }, autoSave: true);

        var updateable = await repo.AsUpdateable();      // 部分列更新 / 自增
        await updateable.SetColumns(x => x.Count == x.Count + 1)
                        .Where(x => x.Id == id)
                        .ExecuteCommandAsync();

        var db = await repo.AsSugarClient();             // 跨表 join 等高级用法
    }
}
```

> 📌 `AsQueryable()` / `AsUpdateable()` / `AsSugarClient()` 都返回 `Task<T>`，**必须 await**。直接链式调 `repo.AsQueryable().WhereIF(...)` 会因为类型推断失败而编译报错。

## 7. 多租户

- `EnabledSaasMultiTenancy: true` 时支持配置式多租户（appsettings `Tenants` 数组 + 各租户独立连接串）
- 实体打 `[MultiTenant]` 标记 → 仓储查询时自动追加 `tenant_id` 过滤
- 单租户场景下保持默认即可，不会有额外开销

完整文档：[ABP TenantManagement Docs](https://docs.abp.io/en/abp/latest/Modules/Tenant-Management)。

## 8. 备份 / 还原

```sh
# 备份
pg_dump -U $(whoami) nalan_admin > backup.sql

# 还原（先丢库再重建）
psql -U $(whoami) -d postgres -c "DROP DATABASE nalan_admin;"
psql -U $(whoami) -d postgres -c "CREATE DATABASE nalan_admin OWNER $(whoami);"
psql -U $(whoami) -d nalan_admin < backup.sql
```

`appsettings.json` 里 `RbacOptions.EnableDataBaseBackup` 是定时备份开关（依赖 Hangfire），默认关。
