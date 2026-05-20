# 05 · 鉴权与 RBAC

## 1. JWT 流程

```
浏览器                       后端
  │  POST /api/app/account/login        ┐
  │  { userName, password, code, uuid } │
  │ ────────────────────────────────────▶
  │                                     │ ValidationImageCaptcha (可关)
  │                                     │ 查 user → 验密码
  │                                     │ GetTokenByUserIdAsync:
  │                                     │   ├─ 用户禁用？
  │                                     │   ├─ 无角色 → No_Role 异常
  │                                     │   ├─ 无权限码 → No_Permission 异常
  │                                     │   └─ 签 JWT
  │  { token, refreshToken }            │
  │ ◀────────────────────────────────────
  │
  │  GET /api/app/whatever              │
  │  Authorization: Bearer <token>      │
  │ ────────────────────────────────────▶
  │                                     │ JwtBearer 中间件验签
  │                                     │ ICurrentUser.Id / .Roles / .UserName 可用
  │                                     │ [Authorize] / [Permission(...)] 生效
  │                                     │
```

签发与配置在 `src/backend/src/Nalan.Abp.Web/appsettings.json`：

```json
"JwtOptions": {
  "Issuer": "https://nalan.local",
  "Audience": "https://nalan.local",
  "SecurityKey": "...",
  "ExpiresMinuteTime": 86400
},
"RefreshJwtOptions": { ... }
```

> ⚠️ 上生产前必改 `SecurityKey`（够长够乱），并把 `Issuer/Audience` 换成真实域名。

## 2. 用户模型（rbac）

核心表：

| 表 | 作用 |
|---|---|
| `user` | 账号信息 + 加密密码 |
| `role` | 角色 |
| `userrole` | 用户 ↔ 角色 多对多 |
| `menu` | 菜单/权限节点（菜单 = 路由 + 权限码） |
| `rolemenu` | 角色 ↔ 菜单 多对多 |
| `dept` | 部门树 |
| `roledept` | 数据权限范围（角色能看哪些部门的数据） |

实体在 `module/rbac/Nalan.Framework.Rbac.Domain/Entities/`。

## 3. admin 用户的特判

`module/rbac/Nalan.Framework.Rbac.Domain.Shared/Consts/UserConst.cs:27`：

```csharp
public const string Admin = "admin";                       // ← 用户名硬编码
public const string AdminRolesCode = "admin";
public const string AdminPermissionCode = "*:*:*";
```

凡是 `user.username == "admin"` 的用户，框架会绕过常规角色/菜单查询，直接给：

- `Roles = ["admin"]`
- `Permissions = ["*:*:*"]`
- 前端路由：`AccountService.GetVue3Router` 返回全部菜单
- `NalanRbacDbContext` 数据权限过滤直接跳过

**只认用户名"admin"**。要改超管账号名就改 `UserConst.Admin` 这一处，再把 `UserDataSeed` 里种子用户名跟上。

## 4. 注册新用户

`POST /api/app/account/register` 收 `{ userName, password, phone, code, uuid }`，逻辑在 `AccountService.RegisterAsync`：

1. 用户名唯一校验
2. 手机号唯一校验
3. 建用户、加密码
4. 把用户绑到 `UserConst.DefaultRoleCode = "default"` 角色

但默认角色 `default` 的 `rolemenu` 是空的 → 新注册用户登录立刻撞 `No_Permission`。两种解法：

- **种子里给 default 角色挂几个基础菜单**（建议写一个 `DefaultRoleMenuDataSeed`）
- **生产关闭注册**：`RbacOptions.EnableRegister = false`，管理员后台建用户并指派角色

## 5. 验证码

| 配置 | 效果 |
|---|---|
| `RbacOptions.EnableCaptcha: true` (默认) | 登录 / 注册前必须先 `GET /api/app/account/captcha-image` 拿到 `uuid + base64`，提交时回填 `code + uuid` |
| `RbacOptions.EnableCaptcha: false` | 跳过校验，`code/uuid` 字段可留空 |

推荐 Dev 关、生产开。`appsettings.Development.json` 里覆盖即可：

```json
{ "RbacOptions": { "EnableCaptcha": false } }
```

## 6. 权限拦截

控制器/方法上挂：

```csharp
[Permission("system:user:add")]   // 自定义注解，对应 menu.permission_code
public async Task<UserDto> Create(...) { ... }
```

实现在 `module/rbac/Nalan.Framework.Rbac.Domain/Authorization/PermissionGlobalAttribute.cs`：

- 解析 `ICurrentUser` 的 `permissions` claim
- admin 用户直接放行
- 普通用户 → 看权限码是否在用户菜单的 `permission_code` 列表里

要新增权限只要在 `menu` 表里建一条带 `permission_code` 的菜单，绑到角色上即可。

## 7. CurrentUser 注入

任何 ApplicationService / Manager 里都能注入：

```csharp
public class FooService(ICurrentUser currentUser)
{
    Guid? userId = currentUser.Id;
    string userName = currentUser.UserName;
    string[] roles = currentUser.Roles;
    string? email = currentUser.Email;
}
```

无登录上下文（如后台 Hangfire 任务、种子）时 `currentUser.Id` 为 `null`，自动审计字段（`CreatorId` 等）就不会被填。

## 8. 第三方登录

`Nalan.Framework.AspNetCore.Authentication.OAuth` 支持 QQ / Gitee。配置：

```json
"OAuth": {
  "QQ":    { "ClientId": "", "ClientSecret": "", "RedirectUri": "" },
  "Gitee": { "ClientId": "", "ClientSecret": "", "RedirectUri": "" }
}
```

留空时对应入口禁用，前端会不渲染。需要启用就去对应平台申请凭据、回调地址填 `https://your-domain/auth/qq` 等。

## 9. 多端 token 隔离

`JwtBearer` 用 `TokenTypeConst.Access` / `TokenTypeConst.Refresh` 区分。刷新接口：

```
POST /api/app/account/refresh-token
Header: Authorization: Bearer <refreshToken>
→ { token, refreshToken }
```

`AccessToken` 默认 24h，`RefreshToken` 48h。改 `appsettings.json` 的 `ExpiresMinuteTime`。
