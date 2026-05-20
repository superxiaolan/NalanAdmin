# NalanAdmin

基于 ABP vNext + .NET 8 的中后台快速开发框架，附带 Vue 3 管理后台与 BBS 前端。

## 文档

完整文档在 [`docs/`](./docs/README.md)。建议阅读顺序：

1. [01 · 快速上手](./docs/01-quickstart.md) — 从零到登录跑起来
2. [02 · 框架结构](./docs/02-architecture.md) — 分层、模块加载链
3. [03 · 加一个新业务模块](./docs/03-add-a-module.md) — 模板复用的核心动作
4. [04 · 数据库](./docs/04-database.md) — SqlSugar 行为与陷阱
5. [05 · 鉴权与 RBAC](./docs/05-auth-and-rbac.md) — JWT、admin 特判
6. [06 · 前端集成](./docs/06-frontend-integration.md) — proxy、token、路由

## 目录结构

```
NalanAdmin/
├── docs/                  # 6 篇核心文档
└── src/
    ├── backend/           # .NET 8 后端（ABP + SqlSugar）
    │   ├── src/           # Nalan.Abp.*  应用主机层（收口）
    │   ├── framework/     # Nalan.Framework.*  基础设施
    │   ├── module/        # 业务模块: rbac / audit-logging / setting-management / tenant-management / bbs
    │   ├── client/        # HTTP API Client / Console / WebApi
    │   ├── tool/          # 脚手架命令行工具 nalan-abp
    │   └── test/          # xUnit 测试工程
    ├── admin-web/         # Vue 3 管理后台
    └── bbs-web/           # Vue 3 BBS 前端
```

## 默认数据库

PostgreSQL。连接配置位于 `src/backend/src/Nalan.Abp.Web/appsettings.json`：

```json
"DbConnOptions": {
  "Url": "HOST=localhost;PORT=5432;DATABASE=nalan_admin;USERID=postgres;PASSWORD=postgres",
  "DbType": "PostgreSQL"
}
```

如需切换为 MySQL / SqlServer / Oracle / Sqlite，把 `DbType` 改成对应枚举名，并替换 `Url` 连接串。

## 快速开始

### 后端

```sh
cd src/backend
dotnet restore
dotnet run --project src/Nalan.Abp.Web
```

默认监听 `http://localhost:19001`。

### 管理后台

```sh
cd src/admin-web
pnpm install
pnpm dev
```

### BBS 前端

```sh
cd src/bbs-web
npm install
npm run dev
```
