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
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderRepository> _mockRepo;
        private readonly Mock<ILogger<OrdersController>> _mockLogger;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _mockRepo = new Mock<IOrderRepository>();
            _mockLogger = new Mock<ILogger<OrdersController>>();
            _controller = new OrdersController(_mockRepo.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOrders()
        {
            var orders = new List<Order>
            {
                new Order { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), TotalAmount = 100m, Status = OrderStatus.Pending, Items = new List<OrderItem>() }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(orders);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<OrderDto>>(okResult.Value);
            Assert.Single(dtos);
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
        public async Task GetById_ExistingOrder_ReturnsOrder()
        {
            var orderId = Guid.NewGuid();
            var order = new Order
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                TotalAmount = 50m,
                Status = OrderStatus.Processing,
                Items = new List<OrderItem>()
            };
            _mockRepo.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            var result = await _controller.GetById(orderId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<OrderDto>(okResult.Value);
            Assert.Equal(50m, dto.TotalAmount);
        }

        [Fact]
        public async Task GetById_EmptyGuid_ReturnsBadRequest()
        {
            var result = await _controller.GetById(Guid.Empty);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetById_NonExistingOrder_ReturnsNotFound()
        {
            var orderId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync((Order?)null);

            var result = await _controller.GetById(orderId);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetByUserId_ReturnsUserOrders()
        {
            var userId = Guid.NewGuid();
            var orders = new List<Order>
            {
                new Order { Id = Guid.NewGuid(), UserId = userId, TotalAmount = 25m, Items = new List<OrderItem>() },
                new Order { Id = Guid.NewGuid(), UserId = userId, TotalAmount = 75m, Items = new List<OrderItem>() }
            };
            _mockRepo.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(orders);

            var result = await _controller.GetByUserId(userId);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<OrderDto>>(okResult.Value);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public async Task Create_ValidRequest_ReturnsCreated()
        {
            var request = new CreateOrderRequest
            {
                UserId = Guid.NewGuid(),
                Items = new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest { ProductId = Guid.NewGuid(), Quantity = 2, UnitPrice = 10.00m }
                }
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Order>()))
                .Returns(Task.CompletedTask)
                .Callback<Order>(o =>
                {
                    o.Id = Guid.NewGuid();
                    o.OrderDate = DateTime.UtcNow;
                    o.TotalAmount = 20.00m;
                });

            var result = await _controller.Create(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, createdResult.StatusCode);
        }

        [Fact]
        public async Task UpdateStatus_ValidRequest_ReturnsNoContent()
        {
            var orderId = Guid.NewGuid();
            _mockRepo.Setup(r => r.UpdateStatusAsync(orderId, OrderStatus.Shipped))
                .Returns(Task.CompletedTask);

            var request = new UpdateOrderStatusRequest { Status = OrderStatus.Shipped };

            var result = await _controller.UpdateStatus(orderId, request);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task UpdateStatus_NonExistingOrder_ReturnsNotFound()
        {
            var orderId = Guid.NewGuid();
            _mockRepo.Setup(r => r.UpdateStatusAsync(orderId, It.IsAny<OrderStatus>()))
                .ThrowsAsync(new EntityNotFoundException("Order not found"));

            var request = new UpdateOrderStatusRequest { Status = OrderStatus.Shipped };

            var result = await _controller.UpdateStatus(orderId, request);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_ExistingOrder_ReturnsNoContent()
        {
            var orderId = Guid.NewGuid();
            _mockRepo.Setup(r => r.DeleteAsync(orderId)).Returns(Task.CompletedTask);

            var result = await _controller.Delete(orderId);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_NonExistingOrder_ReturnsNotFound()
        {
            var orderId = Guid.NewGuid();
            _mockRepo.Setup(r => r.DeleteAsync(orderId))
                .ThrowsAsync(new EntityNotFoundException("Order not found"));

            var result = await _controller.Delete(orderId);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
