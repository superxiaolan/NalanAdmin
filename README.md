# NalanAdmin

基于 ABP vNext + .NET 8 的中后台快速开发框架，附带 Vue 3 管理后台与 BBS 前端。

## 目录结构

```
NalanAdmin/
├── docs/                  # 文档
└── src/
    ├── backend/           # .NET 8 后端（ABP + SqlSugar）
    │   ├── src/           # 主应用层
    │   ├── framework/     # Nalan.Framework.*  基础设施
    │   ├── module/        # Nalan.Framework.{Rbac,SettingManagement,AuditLogging,TenantManagement}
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
