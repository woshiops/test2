using MyApp.Api.DTOs;
using MyApp.Domain.Entities;

namespace MyApp.Tests.DTOs
{
    public class OrderDtoTests
    {
        [Fact]
        public void Constructor_WithOrder_MapsAllFields()
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Widget" };
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                OrderDate = new DateTime(2024, 3, 15),
                TotalAmount = 150.00m,
                Status = OrderStatus.Shipped,
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = Guid.NewGuid(), ProductId = product.Id, Product = product, Quantity = 3, UnitPrice = 50.00m }
                }
            };

            var dto = new OrderDto(order);

            Assert.Equal(order.Id, dto.Id);
            Assert.Equal(order.UserId, dto.UserId);
            Assert.Equal(150.00m, dto.TotalAmount);
            Assert.Equal("Shipped", dto.Status);
            Assert.Single(dto.Items);
            Assert.Equal("Widget", dto.Items[0].ProductName);
        }

        [Fact]
        public void Constructor_WithNullItems_CreatesEmptyItemsList()
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Status = OrderStatus.Pending,
                Items = null!
            };

            var dto = new OrderDto(order);

            Assert.Empty(dto.Items);
        }

        [Fact]
        public void OrderItemDto_WithNullProduct_ProductNameIsNull()
        {
            var item = new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                Product = null,
                Quantity = 1,
                UnitPrice = 10.00m
            };

            var dto = new OrderItemDto(item);

            Assert.Null(dto.ProductName);
            Assert.Equal(1, dto.Quantity);
            Assert.Equal(10.00m, dto.UnitPrice);
        }

        [Fact]
        public void DefaultConstructor_CreatesEmptyDto()
        {
            var dto = new OrderDto();

            Assert.Equal(Guid.Empty, dto.Id);
            Assert.Equal(string.Empty, dto.Status);
            Assert.Empty(dto.Items);
        }
    }
}
