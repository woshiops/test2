using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Data.Repositories;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;

namespace MyApp.Tests.Repositories
{
    public class ProductRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly ProductRepository _repository;

        public ProductRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new ProductRepository(_context);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateProduct()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Electronics" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var product = new Product
            {
                Name = "Laptop",
                Description = "A nice laptop",
                Price = 999.99m,
                CategoryId = category.Id
            };

            await _repository.CreateAsync(product);

            var result = await _context.Products.FirstOrDefaultAsync(p => p.Name == "Laptop");
            Assert.NotNull(result);
            Assert.Equal(999.99m, result.Price);
            Assert.NotEqual(Guid.Empty, result.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingProduct_ShouldReturnProduct()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Books" };
            _context.Categories.Add(category);
            var product = new Product
            {
                Name = "Book1",
                Price = 19.99m,
                CategoryId = category.Id
            };
            await _repository.CreateAsync(product);

            var result = await _repository.GetByIdAsync(product.Id);

            Assert.NotNull(result);
            Assert.Equal("Book1", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingProduct_ShouldReturnNull()
        {
            var result = await _repository.GetByIdAsync(Guid.NewGuid());
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProducts()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Misc" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            await _repository.CreateAsync(new Product { Name = "A", Price = 10m, CategoryId = category.Id });
            await _repository.CreateAsync(new Product { Name = "B", Price = 20m, CategoryId = category.Id });

            var result = await _repository.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByCategoryAsync_ShouldReturnFilteredProducts()
        {
            var cat1 = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            var cat2 = new Category { Id = Guid.NewGuid(), Name = "Cat2" };
            _context.Categories.AddRange(cat1, cat2);
            await _context.SaveChangesAsync();

            await _repository.CreateAsync(new Product { Name = "P1", Price = 10m, CategoryId = cat1.Id });
            await _repository.CreateAsync(new Product { Name = "P2", Price = 20m, CategoryId = cat1.Id });
            await _repository.CreateAsync(new Product { Name = "P3", Price = 30m, CategoryId = cat2.Id });

            var result = await _repository.GetByCategoryAsync(cat1.Id);

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateProduct()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Tech" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var product = new Product { Name = "OldName", Price = 10m, CategoryId = category.Id };
            await _repository.CreateAsync(product);

            product.Name = "NewName";
            product.Price = 25m;
            await _repository.UpdateAsync(product);

            var result = await _context.Products.FindAsync(product.Id);
            Assert.NotNull(result);
            Assert.Equal("NewName", result.Name);
            Assert.Equal(25m, result.Price);
            Assert.NotNull(result.UpdatedAt);
        }

        [Fact]
        public async Task DeleteAsync_ExistingProduct_ShouldDelete()
        {
            var category = new Category { Id = Guid.NewGuid(), Name = "Temp" };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var product = new Product { Name = "ToDelete", Price = 5m, CategoryId = category.Id };
            await _repository.CreateAsync(product);

            await _repository.DeleteAsync(product.Id);

            var result = await _context.Products.FindAsync(product.Id);
            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingProduct_ShouldThrowEntityNotFoundException()
        {
            await Assert.ThrowsAsync<EntityNotFoundException>(
                () => _repository.DeleteAsync(Guid.NewGuid()));
        }

        [Fact]
        public void Constructor_NullContext_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ProductRepository(null!));
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
