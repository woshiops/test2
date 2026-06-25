using MyApp.Domain.Entities;

namespace MyApp.Tests.Domain
{
    public class EntitiesTests
    {
        [Fact]
        public void User_DefaultProperties()
        {
            var user = new User();

            Assert.Equal(Guid.Empty, user.Id);
            Assert.Equal(string.Empty, user.Username);
            Assert.Equal(string.Empty, user.Email);
            Assert.Null(user.FirstName);
            Assert.Null(user.LastName);
            Assert.Null(user.Profile);
            Assert.NotNull(user.Roles);
            Assert.Empty(user.Roles);
        }

        [Fact]
        public void User_SetProperties()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "test",
                Email = "test@test.com",
                FirstName = "First",
                LastName = "Last",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            Assert.NotEqual(Guid.Empty, user.Id);
            Assert.Equal("test", user.Username);
            Assert.NotNull(user.UpdatedAt);
        }

        [Fact]
        public void UserProfile_DefaultProperties()
        {
            var profile = new UserProfile();

            Assert.Equal(Guid.Empty, profile.Id);
            Assert.Equal(Guid.Empty, profile.UserId);
            Assert.Null(profile.Bio);
            Assert.Null(profile.AvatarUrl);
        }

        [Fact]
        public void UserProfile_SetProperties()
        {
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, Username = "u", Email = "e@e.com" };
            var profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Bio = "My bio",
                AvatarUrl = "https://example.com/avatar.png",
                User = user
            };

            Assert.Equal(userId, profile.UserId);
            Assert.Equal("My bio", profile.Bio);
            Assert.Equal("https://example.com/avatar.png", profile.AvatarUrl);
            Assert.Equal(user, profile.User);
        }

        [Fact]
        public void Role_DefaultProperties()
        {
            var role = new Role();

            Assert.Equal(Guid.Empty, role.Id);
            Assert.Equal(string.Empty, role.Name);
            Assert.NotNull(role.Users);
            Assert.Empty(role.Users);
        }

        [Fact]
        public void Role_SetProperties()
        {
            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Admin"
            };

            Assert.Equal("Admin", role.Name);
            Assert.NotEqual(Guid.Empty, role.Id);
        }

        [Fact]
        public void Role_AddUsers()
        {
            var role = new Role { Id = Guid.NewGuid(), Name = "Editor" };
            var user = new User { Id = Guid.NewGuid(), Username = "u", Email = "e@e.com" };
            role.Users.Add(user);

            Assert.Single(role.Users);
        }

        [Fact]
        public void Product_DefaultProperties()
        {
            var product = new Product();

            Assert.Equal(Guid.Empty, product.Id);
            Assert.Equal(string.Empty, product.Name);
            Assert.Null(product.Description);
            Assert.Equal(0m, product.Price);
        }

        [Fact]
        public void Category_DefaultProperties()
        {
            var category = new Category();

            Assert.Equal(Guid.Empty, category.Id);
            Assert.Equal(string.Empty, category.Name);
            Assert.NotNull(category.Products);
            Assert.Empty(category.Products);
        }

        [Fact]
        public void Order_DefaultProperties()
        {
            var order = new Order();

            Assert.Equal(Guid.Empty, order.Id);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.NotNull(order.Items);
            Assert.Empty(order.Items);
        }

        [Fact]
        public void Order_AllStatusValues()
        {
            Assert.Equal(0, (int)OrderStatus.Pending);
            Assert.Equal(1, (int)OrderStatus.Processing);
            Assert.Equal(2, (int)OrderStatus.Shipped);
            Assert.Equal(3, (int)OrderStatus.Delivered);
            Assert.Equal(4, (int)OrderStatus.Cancelled);
        }

        [Fact]
        public void OrderItem_DefaultProperties()
        {
            var item = new OrderItem();

            Assert.Equal(Guid.Empty, item.Id);
            Assert.Equal(Guid.Empty, item.OrderId);
            Assert.Equal(Guid.Empty, item.ProductId);
            Assert.Equal(0, item.Quantity);
            Assert.Equal(0m, item.UnitPrice);
        }

        [Fact]
        public void OrderItem_SetProperties()
        {
            var orderId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var item = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                ProductId = productId,
                Quantity = 5,
                UnitPrice = 12.50m
            };

            Assert.Equal(orderId, item.OrderId);
            Assert.Equal(productId, item.ProductId);
            Assert.Equal(5, item.Quantity);
            Assert.Equal(12.50m, item.UnitPrice);
        }
    }
}
