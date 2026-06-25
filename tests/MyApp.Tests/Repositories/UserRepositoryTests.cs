using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Data.Repositories;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Repositories
{
    public class UserRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new UserRepository(_context);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateUser()
        {
            var user = new User
            {
                Username = "testuser",
                Email = "test@example.com",
                FirstName = "Test",
                LastName = "User"
            };

            await _repository.CreateAsync(user);

            var result = await _context.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");
            Assert.NotNull(result);
            Assert.Equal("testuser", result.Username);
        }

        [Fact]
        public async Task CreateAsync_DuplicateEmail_ShouldThrowDuplicateEmailException()
        {
            var user1 = new User { Username = "user1", Email = "dup@example.com" };
            await _repository.CreateAsync(user1);

            var user2 = new User { Username = "user2", Email = "dup@example.com" };
            await Assert.ThrowsAsync<DuplicateEmailException>(() => _repository.CreateAsync(user2));
        }

        [Fact]
        public async Task GetByIdAsync_ExistingUser_ShouldReturnUser()
        {
            var user = new User { Username = "findme", Email = "find@example.com" };
            await _repository.CreateAsync(user);

            var result = await _repository.GetByIdAsync(user.Id);

            Assert.NotNull(result);
            Assert.Equal("findme", result.Username);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingUser_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(Guid.NewGuid());
            Assert.Null(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
