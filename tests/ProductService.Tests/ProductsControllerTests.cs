using Microsoft.AspNetCore.Mvc;
using Moq;
using ProductService.Controllers;
using ProductService.Models;
using ProductService.Services;
using Shared.Models;

namespace ProductService.Tests;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _mockService;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockService = new Mock<IProductService>();
        _controller = new ProductsController(_mockService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithListOfProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "Product 1", Price = 10.00m },
            new() { Id = Guid.NewGuid(), Name = "Product 2", Price = 20.00m }
        };
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<IEnumerable<Product>>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal(2, response.Data!.Count());
    }

    [Fact]
    public async Task GetById_WithValidId_ReturnsOkResult()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Name = "Test Product", Price = 15.00m };
        _mockService.Setup(s => s.GetByIdAsync(productId)).ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(productId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<Product>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Test Product", response.Data!.Name);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.GetByIdAsync(productId)).ReturnsAsync((Product?)null);

        // Act
        var result = await _controller.GetById(productId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<Product>>(notFoundResult.Value);
        Assert.False(response.Success);
        Assert.Equal("Product not found", response.Message);
    }

    [Fact]
    public async Task Create_WithValidProduct_ReturnsCreatedResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "New Product",
            Description = "A new product",
            Price = 25.00m,
            StockQuantity = 50
        };
        var createdProduct = new Product
        {
            Id = Guid.NewGuid(),
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
        _mockService.Setup(s => s.CreateAsync(It.IsAny<Product>())).ReturnsAsync(createdProduct);

        // Act
        var result = await _controller.Create(product);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        var response = Assert.IsType<ApiResponse<Product>>(createdResult.Value);
        Assert.True(response.Success);
        Assert.Equal("New Product", response.Data!.Name);
    }

    [Fact]
    public async Task Delete_WithValidId_ReturnsOk()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(productId)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(productId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<bool>>(okResult.Value);
        Assert.True(response.Success);
    }

    [Fact]
    public async Task Delete_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(productId)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(productId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<bool>>(notFoundResult.Value);
        Assert.False(response.Success);
    }

    [Fact]
    public async Task Update_WithValidProduct_ReturnsOk()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product { Name = "Updated", Price = 30.00m, StockQuantity = 10 };
        var updatedProduct = new Product
        {
            Id = productId,
            Name = "Updated",
            Price = 30.00m,
            StockQuantity = 10
        };
        _mockService.Setup(s => s.UpdateAsync(productId, It.IsAny<Product>())).ReturnsAsync(updatedProduct);

        // Act
        var result = await _controller.Update(productId, product);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<ApiResponse<Product>>(okResult.Value);
        Assert.True(response.Success);
        Assert.Equal("Updated", response.Data!.Name);
    }

    [Fact]
    public async Task Update_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product { Name = "Updated", Price = 30.00m };
        _mockService.Setup(s => s.UpdateAsync(productId, It.IsAny<Product>())).ReturnsAsync((Product?)null);

        // Act
        var result = await _controller.Update(productId, product);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        var response = Assert.IsType<ApiResponse<Product>>(notFoundResult.Value);
        Assert.False(response.Success);
    }
}
