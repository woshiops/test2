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
    public class ProductsControllerTests
    {
        private readonly Mock<IProductRepository> _mockRepo;
        private readonly Mock<ILogger<ProductsController>> _mockLogger;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockRepo = new Mock<IProductRepository>();
            _mockLogger = new Mock<ILogger<ProductsController>>();
            _controller = new ProductsController(_mockRepo.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Product1", Price = 10.00m },
                new Product { Id = Guid.NewGuid(), Name = "Product2", Price = 20.00m }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(products);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Equal(2, dtos.Count());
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
        public async Task GetById_ExistingProduct_ReturnsProduct()
        {
            var productId = Guid.NewGuid();
            var product = new Product { Id = productId, Name = "Test", Price = 15.00m };
            _mockRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(product);

            var result = await _controller.GetById(productId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<ProductDto>(okResult.Value);
            Assert.Equal("Test", dto.Name);
        }

        [Fact]
        public async Task GetById_EmptyGuid_ReturnsBadRequest()
        {
            var result = await _controller.GetById(Guid.Empty);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetById_NonExistingProduct_ReturnsNotFound()
        {
            var productId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync((Product?)null);

            var result = await _controller.GetById(productId);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetByCategory_ReturnsProducts()
        {
            var categoryId = Guid.NewGuid();
            var products = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "P1", CategoryId = categoryId }
            };
            _mockRepo.Setup(r => r.GetByCategoryAsync(categoryId)).ReturnsAsync(products);

            var result = await _controller.GetByCategory(categoryId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Single(dtos);
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreated()
        {
            var request = new CreateProductRequest
            {
                Name = "NewProduct",
                Description = "A new product",
                Price = 29.99m,
                CategoryId = Guid.NewGuid()
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Product>()))
                .Returns(Task.CompletedTask)
                .Callback<Product>(p => { p.Id = Guid.NewGuid(); p.CreatedAt = DateTime.UtcNow; });

            var result = await _controller.Create(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var dto = Assert.IsType<ProductDto>(createdResult.Value);
            Assert.Equal("NewProduct", dto.Name);
        }

        [Fact]
        public async Task Update_ValidRequest_ReturnsNoContent()
        {
            var productId = Guid.NewGuid();
            var existing = new Product { Id = productId, Name = "Old", Price = 10.00m };
            _mockRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(existing);
            _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

            var request = new UpdateProductRequest { Id = productId, Name = "Updated", Price = 15.00m };

            var result = await _controller.Update(productId, request);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            var request = new UpdateProductRequest { Id = Guid.NewGuid() };

            var result = await _controller.Update(Guid.NewGuid(), request);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_NonExistingProduct_ReturnsNotFound()
        {
            var productId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync((Product?)null);

            var request = new UpdateProductRequest { Id = productId, Name = "Updated" };

            var result = await _controller.Update(productId, request);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_ExistingProduct_ReturnsNoContent()
        {
            var productId = Guid.NewGuid();
            _mockRepo.Setup(r => r.DeleteAsync(productId)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(productId);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_NonExistingProduct_ReturnsNotFound()
        {
            var productId = Guid.NewGuid();
            _mockRepo.Setup(r => r.DeleteAsync(productId))
                .ThrowsAsync(new EntityNotFoundException("Product not found"));

            var result = await _controller.Delete(productId);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
