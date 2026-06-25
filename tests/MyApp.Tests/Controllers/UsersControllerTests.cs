using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MyApp.Api.Controllers;
using MyApp.Api.DTOs;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;
using MyApp.Domain.Interfaces;

namespace MyApp.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserRepository> _mockRepo;
        private readonly Mock<ILogger<UsersController>> _mockLogger;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mockRepo = new Mock<IUserRepository>();
            _mockLogger = new Mock<ILogger<UsersController>>();
            _controller = new UsersController(_mockRepo.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsPagedResult()
        {
            var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "user1", Email = "u1@test.com", CreatedAt = DateTime.UtcNow },
                new User { Id = Guid.NewGuid(), Username = "user2", Email = "u2@test.com", CreatedAt = DateTime.UtcNow }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

            var result = await _controller.GetAll(1, 10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var pagedResult = Assert.IsType<PagedResult<UserDto>>(okResult.Value);
            Assert.Equal(2, pagedResult.Total);
            Assert.Equal(1, pagedResult.Page);
        }

        [Fact]
        public async Task GetAll_WithPagination_ReturnsCorrectPage()
        {
            var users = Enumerable.Range(1, 25).Select(i => new User
            {
                Id = Guid.NewGuid(),
                Username = $"user{i}",
                Email = $"u{i}@test.com",
                CreatedAt = DateTime.UtcNow
            }).ToList();
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

            var result = await _controller.GetAll(2, 10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var pagedResult = Assert.IsType<PagedResult<UserDto>>(okResult.Value);
            Assert.Equal(25, pagedResult.Total);
            Assert.Equal(2, pagedResult.Page);
            Assert.Equal(10, pagedResult.Items.Count());
        }

        [Fact]
        public async Task GetAll_WhenExceptionOccurs_Returns500()
        {
            _mockRepo.Setup(r => r.GetAllAsync()).ThrowsAsync(new Exception("DB error"));

            var result = await _controller.GetAll();

            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsUser()
        {
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Username = "testuser", Email = "t@test.com", CreatedAt = DateTime.UtcNow };
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);

            var result = await _controller.GetById(userId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<UserDto>(okResult.Value);
            Assert.Equal("testuser", dto.Username);
        }

        [Fact]
        public async Task GetById_EmptyGuid_ReturnsBadRequest()
        {
            var result = await _controller.GetById(Guid.Empty);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            var userId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            var result = await _controller.GetById(userId);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreated()
        {
            var request = new CreateUserRequest
            {
                Username = "newuser",
                Email = "new@test.com",
                FirstName = "New",
                LastName = "User"
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask)
                .Callback<User>(u => { u.Id = Guid.NewGuid(); u.CreatedAt = DateTime.UtcNow; });

            var result = await _controller.Create(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, createdResult.StatusCode);
            var dto = Assert.IsType<UserDto>(createdResult.Value);
            Assert.Equal("newuser", dto.Username);
        }

        [Fact]
        public async Task Create_DuplicateEmail_ReturnsConflict()
        {
            var request = new CreateUserRequest
            {
                Username = "user",
                Email = "dup@test.com"
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<User>()))
                .ThrowsAsync(new DuplicateEmailException("Email already in use"));

            var result = await _controller.Create(request);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Update_ValidRequest_ReturnsNoContent()
        {
            var userId = Guid.NewGuid();
            var existingUser = new User { Id = userId, Username = "existing", Email = "e@test.com" };
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(existingUser);
            _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<User>())).Returns(Task.CompletedTask);

            var request = new UpdateUserRequest
            {
                Id = userId,
                FirstName = "Updated",
                LastName = "Name",
                Email = "updated@test.com"
            };

            var result = await _controller.Update(userId, request);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var request = new UpdateUserRequest { Id = Guid.NewGuid() };

            var result = await _controller.Update(Guid.NewGuid(), request);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_NonExistingUser_ReturnsNotFound()
        {
            var userId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            var request = new UpdateUserRequest { Id = userId, FirstName = "Updated" };

            var result = await _controller.Update(userId, request);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_ExistingUser_ReturnsNoContent()
        {
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Username = "todelete", Email = "d@test.com" };
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
            _mockRepo.Setup(r => r.DeleteAsync(userId)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(userId);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_NonExistingUser_ReturnsNotFound()
        {
            var userId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);

            var result = await _controller.Delete(userId);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
