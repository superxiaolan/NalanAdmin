# 03 · 加一个新业务模块

以新增 `Article`（文章）模块为例，照 `module/bbs/` 的形状走一遍。预计 20 分钟。

> 📌 **示范模块的真身**：`src/backend/module/bbs/`。本文每一步都能在那 5 个工程里找到对应文件做参考。

## 0. 命名规则

- 业务模块用 `Nalan.<Domain>.*`（如 `Nalan.Bbs.*`、`Nalan.Article.*`），**不带 `Framework` 前缀** —— `Framework` 留给基础设施
- 模块目录小写：`module/bbs/`、`module/article/`
- 实体类带前缀：`BbsDiscussEntity`、`ArticleEntity`，避免不同模块同名冲突

## 1. 建 5 个工程

```sh
cd src/backend
M=module/article
mkdir -p $M/Nalan.Article.Domain.Shared/Enums \
         $M/Nalan.Article.Domain/Entities \
         $M/Nalan.Article.Application.Contracts/{Dtos,IServices} \
         $M/Nalan.Article.Application/Services \
         $M/Nalan.Article.SqlSugarCore/DataSeeds
```

按照下面的模板各建一个 `.csproj`，直接照抄 `module/bbs/Nalan.Bbs.*.csproj` 把 `Bbs` 全替换成 `Article` 即可。最关键的依赖路径：

| 工程 | PackageReference | ProjectReference |
|---|---|---|
| `Nalan.Article.Domain.Shared` | `Volo.Abp.Ddd.Domain.Shared` | `framework/Nalan.Framework.SqlSugarCore.Abstractions` |
| `Nalan.Article.Domain` | `Volo.Abp.Ddd.Domain` | `framework/Nalan.Framework.SqlSugarCore.Abstractions`<br>`Nalan.Article.Domain.Shared` |
| `Nalan.Article.Application.Contracts` | — | `framework/Nalan.Framework.Ddd.Application.Contracts`<br>`Nalan.Article.Domain.Shared` |
| `Nalan.Article.Application` | — | `framework/Nalan.Framework.Ddd.Application`<br>`Nalan.Article.Application.Contracts`<br>`Nalan.Article.Domain` |
| `Nalan.Article.SqlSugarCore` | — | `framework/Nalan.Framework.SqlSugarCore`<br>`Nalan.Article.Domain` |

## 2. 五个 Module 类

每个工程根下放一个 `Nalan<X>Module.cs`：

```csharp
// Nalan.Article.Domain.Shared/NalanArticleDomainSharedModule.cs
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Nalan.Article.Domain.Shared;
[DependsOn(typeof(AbpDddDomainSharedModule))]
public class NalanArticleDomainSharedModule : AbpModule { }
```

```csharp
// Nalan.Article.Domain/NalanArticleDomainModule.cs
using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Nalan.Article.Domain.Shared;

namespace Nalan.Article.Domain;
[DependsOn(typeof(NalanArticleDomainSharedModule), typeof(AbpDddDomainModule))]
public class NalanArticleDomainModule : AbpModule { }
```

```csharp
// Nalan.Article.Application.Contracts/NalanArticleApplicationContractsModule.cs
using Volo.Abp.Modularity;
using Nalan.Article.Domain.Shared;
using Nalan.Framework.Ddd.Application.Contracts;

namespace Nalan.Article.Application.Contracts;
[DependsOn(typeof(NalanArticleDomainSharedModule), typeof(NalanFrameworkDddApplicationContractsModule))]
public class NalanArticleApplicationContractsModule : AbpModule { }
```

```csharp
// Nalan.Article.Application/NalanArticleApplicationModule.cs
using Volo.Abp.Modularity;
using Nalan.Article.Application.Contracts;
using Nalan.Article.Domain;
using Nalan.Framework.Ddd.Application;

namespace Nalan.Article.Application;
[DependsOn(
    typeof(NalanArticleApplicationContractsModule),
    typeof(NalanArticleDomainModule),
    typeof(NalanFrameworkDddApplicationModule))]
public class NalanArticleApplicationModule : AbpModule { }
```

```csharp
// Nalan.Article.SqlSugarCore/NalanArticleSqlSugarCoreModule.cs
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;
using Nalan.Article.Domain;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Article.SqlSugarCore;
[DependsOn(typeof(NalanArticleDomainModule), typeof(NalanFrameworkSqlSugarCoreModule))]
public class NalanArticleSqlSugarCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddNalanDbContext<NalanArticleDbContext>();
    }
}
```

还要一个最简的 DbContext（让 `AddNalanDbContext` 找得到）：

```csharp
// Nalan.Article.SqlSugarCore/NalanArticleDbContext.cs
using Volo.Abp.DependencyInjection;
using Nalan.Framework.SqlSugarCore;

namespace Nalan.Article.SqlSugarCore;
public class NalanArticleDbContext : SqlSugarDbContext
{
    public NalanArticleDbContext(IAbpLazyServiceProvider lazyServiceProvider) : base(lazyServiceProvider) { }
}
```

## 3. 业务代码

**实体**（`Nalan.Article.Domain/Entities/ArticleEntity.cs`）：

```csharp
using SqlSugar;
using Volo.Abp.Domain.Entities.Auditing;

namespace Nalan.Article.Domain.Entities;
[SugarTable("Article")]
public class ArticleEntity : FullAuditedAggregateRoot<Guid>
{
    [SugarColumn(IsPrimaryKey = true)]
    public override Guid Id { get; protected set; }

    public string Title { get; set; } = string.Empty;

    [SugarColumn(ColumnDataType = StaticConfig.CodeFirst_BigString)]
    public string? Content { get; set; }
}
```

> ⚠️ `[SugarTable("...")]` 只能挂在真正想 CodeFirst 建表的实体上。**别在私有 / 局部辅助类上加它**，否则会把同名表的 schema 抹平（详见 [04-database.md](./04-database.md#sugartable-陷阱)）。

**DTO**（`Nalan.Article.Application.Contracts/Dtos/`，各放一个）：

```csharp
// ArticleGetOutputDto.cs
public class ArticleGetOutputDto : EntityDto<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public DateTime CreationTime { get; set; }
}

// ArticleGetListInput.cs
public class ArticleGetListInput : PagedAndSortedResultRequestDto { public string? Title { get; set; } }

// ArticleCreateInput.cs
public class ArticleCreateInput { public string Title { get; set; } = ""; public string? Content { get; set; } }

// ArticleUpdateInput.cs
public class ArticleUpdateInput { public string Title { get; set; } = ""; public string? Content { get; set; } }
```

**服务接口**（`Nalan.Article.Application.Contracts/IServices/IArticleAppService.cs`）：

```csharp
public interface IArticleAppService :
    ICrudAppService<ArticleGetOutputDto, ArticleGetOutputDto, Guid,
        ArticleGetListInput, ArticleCreateInput, ArticleUpdateInput> { }
```

**服务实现**（`Nalan.Article.Application/Services/ArticleAppService.cs`）：

```csharp
public class ArticleAppService :
    NalanCrudAppService<ArticleEntity, ArticleGetOutputDto, ArticleGetOutputDto, Guid,
        ArticleGetListInput, ArticleCreateInput, ArticleUpdateInput>,
    IArticleAppService
{
    public ArticleAppService(ISqlSugarRepository<ArticleEntity, Guid> repo) : base(repo) { }
}
```

完整可工作的样板请直接看 `module/bbs/Nalan.Bbs.Application/Services/PlateAppService.cs`。

## 4. 接入 host 工程

下面 5 处都要加引用 + DependsOn（共 10 个修改点）。`src/backend/src/Nalan.Abp.*` 这 5 个 host 工程是收口，新模块必须串进去。

| host | csproj 加 ProjectReference | Module.cs 加 DependsOn + using |
|---|---|---|
| `Nalan.Abp.Domain.Shared` | `..\..\module\article\Nalan.Article.Domain.Shared\Nalan.Article.Domain.Shared.csproj` | `typeof(NalanArticleDomainSharedModule)` |
| `Nalan.Abp.Domain` | `Nalan.Article.Domain.csproj` | `typeof(NalanArticleDomainModule)` |
| `Nalan.Abp.Application.Contracts` | `Nalan.Article.Application.Contracts.csproj` | `typeof(NalanArticleApplicationContractsModule)` |
| `Nalan.Abp.Application` | `Nalan.Article.Application.csproj` | `typeof(NalanArticleApplicationModule)` |
| `Nalan.Abp.SqlSugarCore` | `Nalan.Article.SqlSugarCore.csproj` | `typeof(NalanArticleSqlSugarCoreModule)` |

参考已经接好的 `Nalan.Bbs.*` 怎么挂的：直接 `grep -rn "NalanBbs" src/Nalan.Abp.*/` 就看到所有挂载点。

## 5. 暴露成 HTTP API

`src/backend/src/Nalan.Abp.Web/NalanAbpWebModule.cs` 的 `PreConfigureServices` 中加一行：

```csharp
options.ConventionalControllers.Create(typeof(NalanArticleApplicationModule).Assembly,
    options => options.RemoteServiceName = "article");
```

完成后 `ArticleAppService` 会被自动暴露为：

| Method | Path |
|---|---|
| GET | `/api/app/article` （列表，自动支持 paging） |
| GET | `/api/app/article/{id}` |
| POST | `/api/app/article` |
| PUT | `/api/app/article/{id}` |
| DELETE | `/api/app/article/{id}` |

URL 默认是「类名去掉 `AppService` 转 kebab-case」。`ArticleAppService` → `/article`；要是叫 `BbsArticleAppService` 就成了 `/bbs-article`。**前端调啥就给类名起啥**。

## 6. 加进 sln

```sh
cd src/backend
dotnet sln Nalan.Abp.sln add \
  module/article/Nalan.Article.Domain.Shared/Nalan.Article.Domain.Shared.csproj \
  module/article/Nalan.Article.Domain/Nalan.Article.Domain.csproj \
  module/article/Nalan.Article.Application.Contracts/Nalan.Article.Application.Contracts.csproj \
  module/article/Nalan.Article.Application/Nalan.Article.Application.csproj \
  module/article/Nalan.Article.SqlSugarCore/Nalan.Article.SqlSugarCore.csproj \
  --solution-folder module/article
```

## 7. 编译 & 重启

```sh
dotnet build Nalan.Abp.sln       # 必须全量 sln build，光建模块工程 host 拿不到新 DLL
lsof -ti :19001 | xargs -r kill -9
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Nalan.Abp.Web
```

首次启动后 `article` 表自动建好。`curl http://localhost:19001/api/app/article -H "Authorization: Bearer <token>"` 应返回 `{ totalCount: 0, items: [] }`。

## 8. 可选：种子数据

```csharp
// Nalan.Article.SqlSugarCore/DataSeeds/ArticleDataSeed.cs
public class ArticleDataSeed : IDataSeedContributor, ITransientDependency
{
    private readonly ISqlSugarRepository<ArticleEntity, Guid> _repo;
    public ArticleDataSeed(ISqlSugarRepository<ArticleEntity, Guid> repo) => _repo = repo;

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _repo.IsAnyAsync(x => true)) return;
        await _repo.InsertAsync(new ArticleEntity { Title = "Hello World" }, autoSave: true);
    }
}
```

ABP 会自动发现并执行（继承 `IDataSeedContributor` + `ITransientDependency` 即可，无需额外注册）。

## 9. 想去掉这个模块怎么办

只要在第 4 步那 5 个 host 工程里删掉对应 `ProjectReference` + `[DependsOn]` 行（10 个删除点），再删 `module/article/` 目录与 `Nalan.Abp.sln` 里的工程注册。剩下的代码完全不知道这模块存在过。

---

**自检清单**：

- [ ] 5 个 `.csproj` 各自能单独 build
- [ ] 5 个 `*Module.cs` 都有 `[DependsOn]`
- [ ] host 工程 5 个 csproj + 5 个 Module 都加了引用
- [ ] `NalanAbpWebModule.cs` 加了 `ConventionalControllers.Create`
- [ ] `sln` 里能看到 5 个新工程
- [ ] 全量 `dotnet build` 0 错误
- [ ] swagger `/swagger/article/swagger.json` 能拿到 paths
