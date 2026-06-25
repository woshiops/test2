# .NET 共享代码模式

本文件收录项目中多处使用的通用代码模式，作为唯一权威来源，避免重复定义。

## 仓储基础模式

所有仓储实现应遵循以下基础结构：构造函数注入 `DbContext`，带空值检查；查询方法包含 `try/catch` 并抛出 `RepositoryException`。

```csharp
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace MyApp.Data.Repositories
{
    public abstract class RepositoryBase<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext _context;

        protected RepositoryBase(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<TEntity?> GetByIdAsync(Guid id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null)
        {
            try
            {
                IQueryable<TEntity> query = _context.Set<TEntity>();
                if (includes != null)
                {
                    query = includes(query);
                }
                return await query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
            }
            catch (Exception ex)
            {
                throw new RepositoryException($"{typeof(TEntity).Name} 检索失败: {id}", ex);
            }
        }

        public async Task CreateAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
```

### 使用示例

具体仓储继承基础模式，仅需实现特定业务逻辑：

```csharp
public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context) { }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await GetByIdAsync(id, q => q.Include(u => u.Profile).Include(u => u.Roles));
    }

    public async Task<IEnumerable<User>> GetByEmailDomainAsync(string domain)
    {
        return await _context.Users
            .Where(u => u.Email.EndsWith($"@{domain}"))
            .OrderBy(u => u.CreatedAt)
            .ToListAsync();
    }
}
```

```csharp
public class ProductRepository : RepositoryBase<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await GetByIdAsync(id, q => q.Include(p => p.Category));
    }
}
```

## 前置元数据模板

所有文档文件应使用以下统一的前置元数据格式：

```markdown
---
title: [页面标题]
description: [简短描述，150 字符以内]
keywords: [.NET, C#, 技术1, 技术2]
---
```

### 完整示例

```markdown
---
title: 使用 MediatR 实现 CQRS
description: 本指南详解如何在 ASP.NET Core 应用中运用 MediatR 实现 CQRS 模式
keywords: [CQRS, MediatR, ASP.NET Core]
---
```

### 注意事项

- `title`: 应完整描述文档内容
- `description`: 控制在 150 字符以内
- `keywords`: 包含相关技术栈关键词
- 避免简陋的元数据（如仅写 `title: CQRS`）
