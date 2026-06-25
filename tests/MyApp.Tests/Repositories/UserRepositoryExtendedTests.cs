using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Data.Repositories;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Repositories
{
    public class UserRepositoryExtendedTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly UserRepository _repository;

        public UserRepositoryExtendedTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new UserRepository(_context);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllUsers()
        {
            await _repository.CreateAsync(new User { Username = "u1", Email = "a@test.com" });
            await _repository.CreateAsync(new User { Username = "u2", Email = "b@test.com" });
            await _repository.CreateAsync(new User { Username = "u3", Email = "c@test.com" });

            var result = await _repository.GetAllAsync();

            Assert.Equal(3, result.Count());
        }

        [Fact]
        public async Task GetByEmailDomainAsync_ShouldReturnMatchingUsers()
        {
            await _repository.CreateAsync(new User { Username = "u1", Email = "user1@company.com" });
            await _repository.CreateAsync(new User { Username = "u2", Email = "user2@company.com" });
            await _repository.CreateAsync(new User { Username = "u3", Email = "user3@other.com" });

            var result = await _repository.GetByEmailDomainAsync("company.com");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByEmailDomainAsync_EmptyDomain_ShouldThrowArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _repository.GetByEmailDomainAsync(""));
        }

        [Fact]
        public async Task GetByEmailDomainAsync_WhitespaceDomain_ShouldThrowArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _repository.GetByEmailDomainAsync("   "));
        }

        [Fact]
        public async Task GetByUsernameAsync_ExistingUsername_ShouldReturnUser()
        {
            await _repository.CreateAsync(new User { Username = "uniqueuser", Email = "unique@test.com" });

            var result = await _repository.GetByUsernameAsync("uniqueuser");

            Assert.NotNull(result);
            Assert.Equal("uniqueuser", result.Username);
        }

        [Fact]
        public async Task GetByUsernameAsync_NonExistingUsername_ShouldReturnNull()
        {
            var result = await _repository.GetByUsernameAsync("nonexistent");
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByUsernameAsync_EmptyUsername_ShouldThrowArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _repository.GetByUsernameAsync(""));
        }

        [Fact]
        public async Task GetByEmailAsync_ExistingEmail_ShouldReturnUser()
        {
            await _repository.CreateAsync(new User { Username = "emailuser", Email = "findme@test.com" });

            var result = await _repository.GetByEmailAsync("findme@test.com");

            Assert.NotNull(result);
            Assert.Equal("emailuser", result.Username);
        }

        [Fact]
        public async Task GetByEmailAsync_NonExistingEmail_ShouldReturnNull()
        {
            var result = await _repository.GetByEmailAsync("notfound@test.com");
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmailAsync_EmptyEmail_ShouldThrowArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _repository.GetByEmailAsync(""));
        }

        [Fact]
        public async Task UpdateAsync_ShouldSetUpdatedAt()
        {
            var user = new User { Username = "updateme", Email = "update@test.com" };
            await _repository.CreateAsync(user);

            user.FirstName = "Updated";
            await _repository.UpdateAsync(user);

            var result = await _context.Users.FindAsync(user.Id);
            Assert.NotNull(result);
            Assert.Equal("Updated", result.FirstName);
            Assert.NotNull(result.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingUser_ShouldThrowEntityNotFoundException()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => _repository.DeleteAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task DeleteAsync_ExistingUser_ShouldRemoveUser()
        {
            var user = new User { Username = "deleteme", Email = "delete@test.com" };
            await _repository.CreateAsync(user);

            await _repository.DeleteAsync(user.Id);

            var result = await _context.Users.FindAsync(user.Id);
            Assert.Null(result);
        }

        [Fact]
        public void Constructor_NullContext_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UserRepository(null!));
        }

        [Fact]
        public async Task CreateAsync_ShouldAssignNewIdAndCreatedAt()
        {
            var user = new User { Username = "newuser", Email = "new@test.com" };

            await _repository.CreateAsync(user);

            Assert.NotEqual(Guid.Empty, user.Id);
            Assert.NotEqual(default, user.CreatedAt);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
