using MyApp.Api.DTOs;
using MyApp.Domain.Entities;

namespace MyApp.Tests.DTOs
{
    public class UserDtoTests
    {
        [Fact]
        public void Constructor_WithUser_MapsAllFields()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Email = "test@example.com",
                FirstName = "John",
                LastName = "Doe",
                CreatedAt = new DateTime(2024, 1, 1)
            };

            var dto = new UserDto(user);

            Assert.Equal(user.Id, dto.Id);
            Assert.Equal("testuser", dto.Username);
            Assert.Equal("test@example.com", dto.Email);
            Assert.Equal("John Doe", dto.FullName);
            Assert.Equal(new DateTime(2024, 1, 1), dto.CreatedAt);
        }

        [Fact]
        public void Constructor_WithNullFirstName_TrimsFullName()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "user",
                Email = "e@e.com",
                FirstName = null,
                LastName = "Doe"
            };

            var dto = new UserDto(user);

            Assert.Equal("Doe", dto.FullName);
        }

        [Fact]
        public void Constructor_WithNullLastName_TrimsFullName()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "user",
                Email = "e@e.com",
                FirstName = "John",
                LastName = null
            };

            var dto = new UserDto(user);

            Assert.Equal("John", dto.FullName);
        }

        [Fact]
        public void Constructor_WithBothNamesNull_ReturnsEmptyFullName()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "user",
                Email = "e@e.com",
                FirstName = null,
                LastName = null
            };

            var dto = new UserDto(user);

            Assert.Equal("", dto.FullName);
        }

        [Fact]
        public void DefaultConstructor_CreatesEmptyDto()
        {
            var dto = new UserDto();

            Assert.Equal(Guid.Empty, dto.Id);
            Assert.Equal(string.Empty, dto.Username);
            Assert.Equal(string.Empty, dto.Email);
        }
    }
}
