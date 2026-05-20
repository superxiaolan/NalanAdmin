# 01 · 快速上手

从全新机器到 admin/123456 登录跑起来，预计 10 分钟。

## 1. 环境要求

| 依赖 | 版本 | 用途 |
|---|---|---|
| .NET SDK | 8.0+ | 后端 |
| Node.js | 18.18+ / 20.9+ | 前端 |
| pnpm | 9+ | admin-web 包管理 |
| PostgreSQL | 14+ | 默认数据库 |

macOS Homebrew 一行装齐：

```sh
brew install dotnet@8 node pnpm postgresql@18
brew services start postgresql@18
```

## 2. 克隆 & 数据库

```sh
git clone https://github.com/superxiaolan/NalanAdmin.git
cd NalanAdmin
createdb nalan_admin     # 默认拿当前系统用户当 owner，免密
```

## 3. 后端

```sh
cd src/backend
dotnet restore
dotnet build              # 0 错误（若干 nullable 警告无害）
```

**首跑前** 写本地连接覆盖（这文件在 `.gitignore` 内，不会被提交）：

```sh
cat > src/Nalan.Abp.Web/appsettings.Development.json <<'EOF'
{
  "DbConnOptions": {
    "Url": "HOST=localhost;PORT=5432;DATABASE=nalan_admin;USERID=$(whoami)",
    "DbType": "PostgreSQL"
  },
  "RbacOptions": {
    "EnableCaptcha": false
  }
}
EOF
```

> ⚠️ 上面 `$(whoami)` 在 heredoc 里不会被替换。把它换成你的系统用户名（macOS：`whoami` 命令的输出），或者用 `postgres / postgres` 那一套。

启动：

```sh
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/Nalan.Abp.Web
```

看到 `Now listening on: http://[::]:19001` 就 OK。首次启动会自动：

- CodeFirst 建 26 张表
- 种数据：3 个用户 (`admin` / `test` / `guest`，密码都 `123456`)、4 个角色、3 个 BBS 板块、171 条菜单

## 4. 前端

两个前端任选其一或都开：

```sh
# 管理后台
cd src/admin-web && pnpm install && pnpm dev      # → http://localhost:8848

# BBS
cd src/bbs-web && npm install && npm run dev      # → http://localhost:18001
```

## 5. 验证

| URL | 用途 |
|---|---|
| http://localhost:8848 | 管理后台登录页 |
| http://localhost:18001 | BBS 首页 |
| http://localhost:19001/swagger | 后端 Swagger UI |

登录用 `admin` / `123456`，能进首页就齐活。

## 6. 关掉

```sh
for p in 19001 8848 18001; do lsof -ti :$p | xargs -r kill -9; done
```

---

## 常见坑

- **`postgres` 用户没权限建库**：Homebrew 的 PG 默认拿系统用户名建 superuser；上面 `createdb` 在不指定 `-U` 时也用系统用户，所以 OK。如果你坚持用 `postgres/postgres`，需要先 `psql -c "ALTER ROLE postgres SUPERUSER CREATEDB; ALTER ROLE postgres WITH PASSWORD 'postgres';"`。
- **端口 19001 被占**：上次 dotnet run 没杀干净。`lsof -ti :19001 | xargs kill -9`。
- **`column "isdeleted" does not exist`**：CodeFirst schema 被污染了（详见 [04-database.md](./04-database.md#sugartable-陷阱)）。最快修复是 drop database 重来。
