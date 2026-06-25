# .NET 文档编写最佳实践

## 页面结构

### ✅ 建议：首个 H1 标题应为"概述"或"简介"

```markdown
# 概述
本指南介绍...
```

### ❌ 禁忌：使用页面名称作为 H1 标题

```markdown
# 我的特殊类  ❌ 错误
```

### ✅ 建议：使用常规标题格式描述方法/属性

```markdown
## GetUsersAsync
```

### ❌ 禁忌：标题中使用反引号

```markdown
## `GetUsersAsync`  ❌ 错误
```

## 写作风格

### ✅ 建议：技术性强、聚焦实现

```markdown
## 实现仓库模式

仓库模式将数据访问逻辑与业务逻辑分离...

```csharp
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    // ...
}
```
```

### ❌ 禁忌：泛泛而谈的营销式内容

```markdown
## 仓库模式

仓库模式是处理应用程序数据访问的绝佳方案... ❌ 错误
```

## 代码示例

### ✅ 建议：完整可运行的示例

```csharp
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Product> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Products
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);
            }
            catch (Exception ex)
            {
                throw new RepositoryException("产品检索失败", ex);
            }
        }
    }
}
```

### ❌ 禁忌：不完整的代码片段

```csharp
// ❌ 错误
public class ProductRepository
{
    public Product GetById(Guid id)
    {
        return _context.Products.Find(id);
    }
}
```

## 前置元数据

### ✅ 建议：完整的前置信息

```markdown
---
title: 使用 MediatR 实现 CQRS
description: 本指南详解如何在 ASP.NET Core 应用中运用 MediatR 实现 CQRS 模式
keywords: [CQRS, MediatR, ASP.NET Core]
---
```

### ❌ 禁忌：简陋的元数据

```markdown
---
title: CQRS  ❌ 错误
---
```

## 安全与性能

### 建议做法

- 提供带示例的具体安全指导
- 标注"应做"与"禁忌"
- 包含完整的错误处理
- 所有 API 端点默认添加 `[Authorize]` 属性，仅对公开端点使用 `[AllowAnonymous]`
- 切勿在代码示例中包含真实密钥或凭据

### 密钥管理

✅ 推荐做法：
- 开发环境使用 `dotnet user-secrets`
- 生产环境使用环境变量或 Azure Key Vault
- 在 `.gitignore` 中排除 `appsettings.Development.json`

❌ 常见错误：
- 在 `appsettings.json` 中硬编码密钥（如 JWT SecretKey、数据库密码）
- 将连接字符串中的密码提交到源码仓库

### CORS 配置

✅ 推荐做法：
- 明确指定允许的域名
- 限制允许的 HTTP 方法和请求头

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("https://myapp.example.com")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .WithHeaders("Authorization", "Content-Type");
    });
});
```

❌ 常见错误：
- 使用 `AllowAnyOrigin()` 允许所有来源
- `AllowedHosts` 设置为 `"*"` 且无反向代理保护

### 示例

```markdown
## 安全 JWT 令牌实现

### 令牌存储
✅ 推荐：使用 httpOnly cookie
❌ 禁用：localStorage（易受 XSS 攻击）

### 令牌验证
始终在服务器端验证令牌...
```

## 滚动式文档

### 原则

- 随代码变更同步更新文档
- 在同一 PR 中更新文档和代码
- 记录版本变更和新功能
- 定期验证示例代码有效性

### 示例

```csharp
// PR #123 中的代码变更
[HttpPost("users")]
public async Task<IActionResult> CreateUser(
    [FromBody] CreateUserRequest request, 
    bool sendWelcomeEmail = false)
{
    // ...
}
```

对应的文档更新：

```markdown
### 参数说明
- `sendWelcomeEmail` (布尔值, 可选): 是否发送欢迎邮件（默认: false）*[v2.1新增]*
```
