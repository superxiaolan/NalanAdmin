# 02 · 框架结构

## 顶层

```
NalanAdmin/
├── docs/                # 本目录
└── src/
    ├── backend/         # .NET 8 后端（ABP vNext + SqlSugar）
    ├── admin-web/       # Vue 3 管理后台（基于 vue-pure-admin）
    └── bbs-web/         # Vue 3 BBS 前端（自研）
```

## 后端分层

```
src/backend/
├── framework/           # 基础设施层 - Nalan.Framework.*
│   ├── Nalan.Framework.Core                # 通用工具、模块系统扩展
│   ├── Nalan.Framework.AspNetCore          # MVC / Swagger / 中间件
│   ├── Nalan.Framework.AspNetCore.Authentication.OAuth  # QQ / Gitee 登录
│   ├── Nalan.Framework.BackgroundWorkers.Hangfire       # 定时任务
│   ├── Nalan.Framework.Caching.FreeRedis   # 缓存
│   ├── Nalan.Framework.Ddd.Application     # NalanCrudAppService 等基类
│   ├── Nalan.Framework.Ddd.Application.Contracts
│   ├── Nalan.Framework.Mapster             # 对象映射
│   ├── Nalan.Framework.SqlSugarCore        # SqlSugar 集成 + CodeFirst
│   ├── Nalan.Framework.SqlSugarCore.Abstractions
│   └── Nalan.Framework.WeChat.MiniProgram  # 微信小程序对接
│
├── module/              # 业务模块层 - 每个都是独立的 ABP Module
│   ├── rbac/            # 用户 / 角色 / 菜单 / 部门 / 字典 / 通知...（核心，必带）
│   ├── audit-logging/   # 审计日志
│   ├── setting-management/ # 设置存储
│   ├── tenant-management/  # 多租户
│   └── bbs/             # BBS 帖子 / 板块 / 用户积分（示范模块）
│
├── src/                 # 应用主机层 - Nalan.Abp.*
│   ├── Nalan.Abp.Domain.Shared             # 收口所有 module 的 .Domain.Shared
│   ├── Nalan.Abp.Domain                    # 收口所有 module 的 .Domain
│   ├── Nalan.Abp.Application.Contracts     # 收口所有 module 的 .Application.Contracts
│   ├── Nalan.Abp.Application               # 收口所有 module 的 .Application
│   ├── Nalan.Abp.SqlSugarCore              # 收口所有 module 的 .SqlSugarCore
│   └── Nalan.Abp.Web                       # 真正的 Kestrel 启动入口
│
├── client/              # 提供给外部消费的 HttpApi.Client + 控制台示例
├── tool/                # nalan-abp 脚手架命令行工具
└── test/                # xUnit 测试
```

**分层规则**：

- `framework/` 不依赖任何 `module/` 或 `src/`，是纯基础设施
- `module/<name>/` 只依赖 `framework/*`，模块之间互不依赖
- `src/Nalan.Abp.*` 把所有想启用的 module 通过 `[DependsOn]` + `ProjectReference` 串起来
- 想剥掉某个模块 → 在 `src/Nalan.Abp.*` 的 5 个 host 工程里删它的引用即可

## DDD 五件套（每个 module 的标配）

| 工程 | 角色 | 含什么 |
|---|---|---|
| `<X>.Domain.Shared` | 进程边界共享 | 常量、枚举、Options、DTO 上下文里都安全用的小类型 |
| `<X>.Domain` | 领域核心 | 实体（`AggregateRoot<Guid>`）、领域服务（Manager）、仓储接口 |
| `<X>.Application.Contracts` | 应用层契约 | DTO（Get/List/Create/Update Input/Output）、`I<X>AppService` 接口 |
| `<X>.Application` | 应用层实现 | `<X>AppService` 实现，被 ABP `ConventionalControllers` 自动暴露为 HTTP API |
| `<X>.SqlSugarCore` | 持久化 | `<X>DbContext`、仓储实现、`DataSeed` |

依赖方向：`SqlSugarCore` → `Domain` → `Domain.Shared`，`Application` → `Application.Contracts` + `Domain`，`Application.Contracts` → `Domain.Shared`。永远是上层依赖下层。

## ABP Module DependsOn 链

ABP 模块系统在启动时按 `[DependsOn]` 拓扑排序，依次执行每个模块的 `ConfigureServices` → `OnPreApplicationInitialization` → `OnApplicationInitialization`。

`NalanAbpWebModule` 是入口，它的依赖链大致是：

```
NalanAbpWebModule
└─ NalanAbpSqlSugarCoreModule        (注册 NalanDbContext + 各 module 的 DbContext)
   └─ NalanAbpDomainModule
      ├─ NalanAbpDomainSharedModule
      │  ├─ NalanFrameworkRbacDomainSharedModule
      │  ├─ NalanFrameworkAuditLoggingDomainSharedModule
      │  └─ NalanBbsDomainSharedModule
      ├─ NalanFrameworkRbacDomainModule
      ├─ NalanFrameworkAuditLoggingDomainModule
      ├─ NalanFrameworkSettingManagementDomainModule
      ├─ NalanFrameworkTenantManagementDomainModule
      └─ NalanBbsDomainModule
└─ NalanAbpApplicationModule
   ├─ NalanFrameworkRbacApplicationModule
   ├─ NalanFrameworkSettingManagementApplicationModule
   ├─ NalanFrameworkTenantManagementApplicationModule
   └─ NalanBbsApplicationModule
└─ AbpAspNetCoreMvcModule / Hangfire / Swashbuckle / JwtBearer ...
```

启动日志会打出 **376 个模块初始化完毕** —— 其中绝大多数是 ABP 框架自带的。

## 启动顺序里发生了什么

1. **`ConfigureServices`**：所有模块往 DI 容器里注册服务
2. **`OnPreApplicationInitialization`**：
   - `NalanFrameworkSqlSugarCoreModule` 扫描所有模块程序集里带 `[SugarTable]` 注解的类 → `CodeFirst.InitTables(...)`（这里就是新表自动建出来的时机）
   - 跑 `IDataSeedContributor.SeedAsync()`，依次让每个 DataSeed 类往表里塞初始数据
3. **`OnApplicationInitialization`**：注册中间件、路由、Swagger
4. **Kestrel** 起来听 19001

## 实用入口

- `src/backend/Nalan.Abp.sln` — IDE 打开就是它
- `src/backend/src/Nalan.Abp.Web/Program.cs` — 真·入口
- `src/backend/src/Nalan.Abp.Web/NalanAbpWebModule.cs` — 中间件/Swagger/JWT/Hangfire/CORS 都在这配
- `src/backend/src/Nalan.Abp.Web/appsettings.json` — 默认配置（DB / Jwt / Redis / Rbac）
