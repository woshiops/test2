using Microsoft.AspNetCore.Mvc;
using MyApp.Api.DTOs;
using MyApp.Domain.Entities;
using MyApp.Domain.Exceptions;
using MyApp.Domain.Interfaces;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductRepository productRepository,
            ILogger<ProductsController> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();
                var dtos = products.Select(p => new ProductDto(p));
                return Ok(dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve products");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Product ID cannot be empty");
            }

            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound($"Product not found: {id}");
            }

            return Ok(new ProductDto(product));
        }

        [HttpGet("category/{categoryId:guid}")]
        [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
        {
            var products = await _productRepository.GetByCategoryAsync(categoryId);
            var dtos = products.Select(p => new ProductDto(p));
            return Ok(dtos);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            await _productRepository.CreateAsync(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                new ProductDto(product));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest("ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound($"Product not found: {id}");
            }

            if (request.Name != null) existingProduct.Name = request.Name;
            if (request.Description != null) existingProduct.Description = request.Description;
            if (request.Price.HasValue) existingProduct.Price = request.Price.Value;
            if (request.CategoryId.HasValue) existingProduct.CategoryId = request.CategoryId.Value;

            await _productRepository.UpdateAsync(existingProduct);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _productRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (EntityNotFoundException)
            {
                return NotFound($"Product not found: {id}");
            }
        }
    }
}
