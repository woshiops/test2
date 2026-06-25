using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Data.Repositories;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Repositories
{
    public class OrderRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly OrderRepository _repository;

        public OrderRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new OrderRepository(_context);
        }

        private async Task<User> CreateTestUser()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "orderuser",
                Email = $"order{Guid.NewGuid():N}@test.com",
                CreatedAt = DateTime.UtcNow
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        private async Task<Product> CreateTestProduct()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "TestCat" };
            _context.Categories.Add(category);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "TestProduct",
                Price = 25.00m,
                CategoryId = category.Id,
                CreatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateOrder()
        {
            var user = await CreateTestUser();
            var product = await CreateTestProduct();

            var order = new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = product.Id, Quantity = 2, UnitPrice = 25.00m }
                }
            };

            await _repository.CreateAsync(order);

            var result = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == order.Id);
            Assert.NotNull(result);
            Assert.Equal(OrderStatus.Pending, result.Status);
            Assert.Equal(50.00m, result.TotalAmount);
            Assert.Single(result.Items);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingOrder_ShouldReturnOrder()
        {
            var user = await CreateTestUser();
            var product = await CreateTestProduct();

            var order = new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 25.00m }
                }
            };
            await _repository.CreateAsync(order);

            var result = await _repository.GetByIdAsync(order.Id);

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingOrder_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(Guid.NewGuid());
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllOrders()
        {
            var user = await CreateTestUser();
            var product = await CreateTestProduct();

            await _repository.CreateAsync(new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 10m } }
            });
            await _repository.CreateAsync(new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 2, UnitPrice = 20m } }
            });

            var result = await _repository.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByUserIdAsync_ShouldReturnUserOrders()
        {
            var user1 = await CreateTestUser();
            var user2 = new User { Id = Guid.NewGuid(), Username = "other", Email = "other@test.com", CreatedAt = DateTime.UtcNow };
            _context.Users.Add(user2);
            await _context.SaveChangesAsync();

            var product = await CreateTestProduct();

            await _repository.CreateAsync(new Order
            {
                UserId = user1.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 10m } }
            });
            await _repository.CreateAsync(new Order
            {
                UserId = user2.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 10m } }
            });

            var result = await _repository.GetByUserIdAsync(user1.Id);

            Assert.Single(result);
        }

        [Fact]
        public async Task UpdateStatusAsync_ExistingOrder_ShouldUpdateStatus()
        {
            var user = await CreateTestUser();
            var product = await CreateTestProduct();

            var order = new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 10m } }
            };
            await _repository.CreateAsync(order);

            await _repository.UpdateStatusAsync(order.Id, OrderStatus.Shipped);

            var result = await _context.Orders.FindAsync(order.Id);
            Assert.NotNull(result);
            Assert.Equal(OrderStatus.Shipped, result.Status);
        }

        [Fact]
        public async Task UpdateStatusAsync_NonExistingOrder_ShouldThrowEntityNotFoundException()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => _repository.UpdateStatusAsync(Guid.NewGuid(), OrderStatus.Shipped));
        }

        [Fact]
        public async Task DeleteAsync_ExistingOrder_ShouldDelete()
        {
            var user = await CreateTestUser();
            var product = await CreateTestProduct();

            var order = new Order
            {
                UserId = user.Id,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = 10m } }
            };
            await _repository.CreateAsync(order);

            await _repository.DeleteAsync(order.Id);

            var result = await _context.Orders.FindAsync(order.Id);
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingOrder_ShouldThrowEntityNotFoundException()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => _repository.DeleteAsync(Guid.NewGuid()));
        }

        [Fact]
        public void Constructor_NullContext_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new OrderRepository(null!));
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
