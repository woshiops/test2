# .NET 文档代码示例集

## 仓储模式示例

### 接口定义

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);
        Task<IEnumerable<User>> GetByEmailDomainAsync(string domain);
        Task<User> GetByUsernameAsync(string username);
        Task CreateAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
    }
}
```

### 实现示例

```csharp
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyApp.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Profile)
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Id == id);
            }
            catch (Exception ex)
            {
                throw new RepositoryException($"用户检索失败: {id}", ex);
            }
        }

        public async Task<IEnumerable<User>> GetByEmailDomainAsync(string domain)
        {
            try
            {
                return await _context.Users
                    .Where(u => u.Email.EndsWith($"@{domain}"))
                    .OrderBy(u => u.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new RepositoryException($"按邮箱域名检索用户失败: {domain}", ex);
            }
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Profile)
                    .Include(u => u.Roles)
                    .FirstOrDefaultAsync(u => u.Username == username);
            }
            catch (Exception ex)
            {
                throw new RepositoryException($"按用户名检索用户失败: {username}", ex);
            }
        }

        public async Task CreateAsync(User user)
        {
            try
            {
                user.Id = Guid.NewGuid();
                user.CreatedAt = DateTime.UtcNow;
                
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositoryException($"用户创建失败: {user.Username}", ex);
            }
        }

        public async Task UpdateAsync(User user)
        {
            try
            {
                user.UpdatedAt = DateTime.UtcNow;
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new RepositoryException($"用户更新失败: {user.Id}", ex);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            try
            {
                var user = await GetByIdAsync(id);
                if (user == null)
                {
                    throw new RepositoryException($"要删除的用户不存在: {id}");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            catch (RepositoryException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                throw new RepositoryException($"用户删除失败: {id}", ex);
            }
        }
    }
}
```

## API 控制器示例

### 基本 CRUD 控制器

```csharp
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            IUserRepository userRepository,
            ILogger<UsersController> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        /// <summary>
        /// 获取所有用户（分页）
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                var paged = users
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDto(u));

                return Ok(new PagedResult<UserDto>
                {
                    Items = paged,
                    Total = users.Count(),
                    Page = page,
                    PageSize = pageSize
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表失败");
                return StatusCode(500, "内部服务器错误");
            }
        }

        /// <summary>
        /// 根据 ID 获取用户
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("用户 ID 不能为空");
            }

            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                
                if (user == null)
                {
                    return NotFound($"用户不存在: {id}");
                }

                return Ok(new UserDto(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户失败: {UserId}", id);
                return StatusCode(500, "内部服务器错误");
            }
        }

        /// <summary>
        /// 创建新用户
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName
                };

                await _userRepository.CreateAsync(user);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = user.Id },
                    new UserDto(user));
            }
            catch (DuplicateEmailException)
            {
                return Conflict("邮箱地址已被使用");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建用户失败: {Username}", request.Username);
                return StatusCode(500, "内部服务器错误");
            }
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("ID 不匹配");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingUser = await _userRepository.GetByIdAsync(id);
                if (existingUser == null)
                {
                    return NotFound($"用户不存在: {id}");
                }

                existingUser.FirstName = request.FirstName;
                existingUser.LastName = request.LastName;
                existingUser.Email = request.Email;

                await _userRepository.UpdateAsync(existingUser);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户失败: {UserId}", id);
                return StatusCode(500, "内部服务器错误");
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                
                if (user == null)
                {
                    return NotFound($"用户不存在: {id}");
                }

                await _userRepository.DeleteAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除用户失败: {UserId}", id);
                return StatusCode(500, "内部服务器错误");
            }
        }
    }
}
```

## DTO 示例

```csharp
using System;
using System.ComponentModel.DataAnnotations;

namespace MyApp.Api.DTOs
{
    public class CreateUserRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }
    }

    public class UpdateUserRequest
    {
        [Required]
        public Guid Id { get; set; }

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }

    public class UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public DateTime CreatedAt { get; set; }

        public UserDto() { }

        public UserDto(User user)
        {
            Id = user.Id;
            Username = user.Username;
            Email = user.Email;
            FullName = $"{user.FirstName} {user.LastName}".Trim();
            CreatedAt = user.CreatedAt;
        }
    }
}
```

## 依赖注入示例

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MyApp.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // 数据库上下文
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);
                    }));

            // 仓储
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            // 服务
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}
```

## 配置选项示例

```csharp
using Microsoft.Extensions.Options;

namespace MyApp.Api.Configuration
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";
        
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpirationMinutes { get; set; } = 60;
    }

    public class RateLimitingOptions
    {
        public const string SectionName = "RateLimiting";
        
        public int PermitLimit { get; set; } = 100;
        public int WindowInSeconds { get; set; } = 60;
        public int QueueLimit { get; set; } = 10;
    }

    // 使用示例
    public class TokenService
    {
        private readonly JwtOptions _jwtOptions;

        public TokenService(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        public string GenerateToken(User user)
        {
            // 生成 JWT 令牌
        }
    }
}
```

## 配置文件示例 (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=MyApp;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  
  "Jwt": {
    "SecretKey": "your-256-bit-secret-key-here",
    "Issuer": "MyApp.Api",
    "Audience": "MyApp.Client",
    "ExpirationMinutes": 60
  },
  
  "RateLimiting": {
    "PermitLimit": 100,
    "WindowInSeconds": 60,
    "QueueLimit": 10
  },
  
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  
  "AllowedHosts": "*"
}
```
