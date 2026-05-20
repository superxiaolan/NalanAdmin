# 06 · 前端集成

两个独立 Vue 3 工程，跑在不同端口、有各自的路由 / 状态管理，但都连同一个后端 `:19001/api/app`。

| 工程 | 路径 | 端口 | 包管理 | 模板基底 |
|---|---|---|---|---|
| 管理后台 | `src/admin-web` | 8848 | pnpm | [vue-pure-admin](https://github.com/pure-admin/vue-pure-admin) |
| BBS | `src/bbs-web` | 18001 | npm | 自研 |

## 1. 三个一起跑

```sh
# 后端 (19001)
cd src/backend && ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Nalan.Abp.Web

# 管理后台 (8848)
cd src/admin-web && pnpm dev

# BBS (18001)
cd src/bbs-web  && npm run dev
```

## 2. vite proxy

前端 dev 时调 `/dev-api/...`，由 vite proxy 转给 `:19001/api/app/...`：

`src/admin-web/vite.config.ts`:

```ts
server: {
  port: VITE_PORT,
  proxy: {
    '/dev-api': { target: VITE_APP_BASE_URL, rewrite: p => p.replace(/^\/dev-api/, '') },
    '/dev-ws':  { target: VITE_APP_BASE_URL_WS, ws: true }
  }
}
```

`.env.development` 里的 `VITE_APP_BASE_URL=http://localhost:19001/api/app`。生产构建时去掉 `/dev-api` 前缀，直接接同源 nginx 转发（见 `src/bbs-web/nalan-bbs.conf`）。

## 3. 请求拦截器

每个请求自动注入 token。

**admin-web**：`src/admin-web/src/utils/http/index.ts` — 项目较大，axios 实例封装在 `PureHttp` 类里，token 从 `useUserStoreHook().token` 取。

**bbs-web**：`src/bbs-web/src/utils/request.js`：

```js
myaxios.interceptors.request.use(config => {
  if (getToken()) {
    config.headers['Authorization'] = 'Bearer ' + getToken()
  }
  return config
})
```

## 4. 登录跳转

**admin-web**：登录成功后调 `getAsyncRoutes()` 拉路由 → `addRoute` 注入 → 跳到 `/welcome` 或上次访问页。代码在 `src/router/utils.ts` 的 `initRouter`。

**bbs-web**：登录成功 → `loginSuccess` → 调 `getUserDetailInfo` 拿用户 → `router.replace('/index')`。`src/hooks/useAuths.js:143`。

## 5. 运行时配置

**admin-web** 用 `public/platform-config.json`，前端启动时拉一次：

```json
{ "Version": "0.1.0", "Title": "NalanAdmin", "EpThemeColor": "#409EFF", ... }
```

改这文件不用重打包，刷新页面立即生效。

**bbs-web** 没有等价机制，配置都写死在源码里。要加运行时配置自己仿照 admin-web 加。

## 6. 常用 API 包装

`src/<web>/src/apis/*.js`，每个文件对应一个后端服务。新增对应关系：

| 后端类 | 暴露的 URL | 前端 API 文件建议 |
|---|---|---|
| `BbsUserAppService.GetAsync(Guid)` | `GET /api/app/bbs-user/{id}` | `src/apis/userApi.js` 加 `getBbsUserProfile` |
| `PlateAppService` (ICrudAppService 标配) | `GET/POST /api/app/plate` 等 | `src/apis/plateApi.js` |
| `DiscussAppService` 同上 | `/api/app/discuss` | `src/apis/discussApi.js` |

**URL 规则**：服务类名去掉 `AppService` 转 kebab → URL。`BbsUserAppService` → `/bbs-user`；`PlateAppService` → `/plate`。**类名定 URL，前端按需起类名**。

## 7. swagger 浏览所有可调端点

http://localhost:19001/swagger/index.html

按模块分了若干 group：

- `default` — `Nalan.Abp.Application` 自带
- `rbac` — RBAC 模块
- `tenant-management`
- `bbs` — BBS 模块

每个 group 对应 `NalanAbpWebModule.PreConfigureServices` 里的一个 `ConventionalControllers.Create(typeof(X).Assembly, opt => opt.RemoteServiceName = "<group>")`。

## 8. WebSocket / SignalR

后端有 SignalR Hub（`NoticeHub` 等）挂在 `/hub/notice`。前端：

```js
import * as signalR from "@microsoft/signalr"

const conn = new signalR.HubConnectionBuilder()
  .withUrl(`${import.meta.env.VITE_APP_BASE_URL_WS}/notice`, {
    accessTokenFactory: () => getToken()
  })
  .build()
```

bbs-web 已经有用例：`src/utils/signalR.js`。

## 9. CORS

后端 `appsettings.json`：

```json
"App": {
  "SelfUrl": "http://*:19001",
  "CorsOrigins": "http://localhost:19001;http://localhost:18000;http://localhost:5666"
}
```

开发期前端用 vite proxy 走同源，CORS 一般不会卡到你；要直接跨域调（比如前端跑 8848 直接发到 19001 不走 proxy）就把 8848 加进 `CorsOrigins`，`;` 分隔。
