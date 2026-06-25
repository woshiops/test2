using MyApp.Api.DTOs;
using MyApp.Domain.Entities;

namespace MyApp.Tests.DTOs
{
    public class ProductDtoTests
    {
        [Fact]
        public void Constructor_WithProduct_MapsAllFields()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Electronics" };
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop",
                Description = "A great laptop",
                Price = 1299.99m,
                Category = category,
                CreatedAt = new DateTime(2024, 6, 1)
            };

            var dto = new ProductDto(product);

            Assert.Equal(product.Id, dto.Id);
            Assert.Equal("Laptop", dto.Name);
            Assert.Equal("A great laptop", dto.Description);
            Assert.Equal(1299.99m, dto.Price);
            Assert.Equal("Electronics", dto.CategoryName);
            Assert.Equal(new DateTime(2024, 6, 1), dto.CreatedAt);
        }

        [Fact]
        public void Constructor_WithNullCategory_CategoryNameIsNull()
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Widget",
                Price = 5.00m,
                Category = null
            };

            var dto = new ProductDto(product);

            Assert.Null(dto.CategoryName);
        }

        [Fact]
        public void DefaultConstructor_CreatesEmptyDto()
        {
            var dto = new ProductDto();

            Assert.Equal(Guid.Empty, dto.Id);
            Assert.Equal(string.Empty, dto.Name);
        }
    }
}
