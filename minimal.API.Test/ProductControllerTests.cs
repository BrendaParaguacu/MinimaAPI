using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using minimal.API.Controllers;
using minimal.Domain.Interfaces;
using minimal.Domain.DTOs;

public class ProductControllerTests
{
    private readonly Mock<IProductService> _productServiceMock;
    private readonly ProductController _controller;

    public ProductControllerTests()
    {
        _productServiceMock = new Mock<IProductService>();
        _controller = new ProductController(_productServiceMock.Object);
    }

    [Fact]
    public async Task Create_ShouldReturnOk_WithCorrectId()
    {
        // Arrange
        var request = new CreateProductRequest("Produto Teste", 10.0m);
        var expectedId = Guid.NewGuid();

        _productServiceMock
            .Setup(x => x.CreateAsync(It.IsAny<CreateProductDto>()))
            .ReturnsAsync(expectedId);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);

        var value = okResult.Value;
        var idProperty = value!.GetType().GetProperty("id");
        var returnedId = (Guid)idProperty!.GetValue(value)!;

        Assert.Equal(expectedId, returnedId);

        // valida se o service foi chamado
        _productServiceMock.Verify(
            x => x.CreateAsync(It.Is<CreateProductDto>(dto =>
                dto.Name == request.Name &&
                dto.Price == request.Price
            )),
            Times.Once
        );
    }

    [Fact]
    public void GetAll_ShouldReturnOk_WithProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new("A", 10),
            new("B", 20)
        };

        _productServiceMock
            .Setup(x => x.GetAll())
            .Returns(products);

        // Act
        var result = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<IEnumerable<ProductDto>>(okResult.Value, exactMatch: false);

        Assert.Equal(2, returned.Count());
    }
}

