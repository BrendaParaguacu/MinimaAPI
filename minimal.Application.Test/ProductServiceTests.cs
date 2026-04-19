using Xunit;
using Moq;
using minimal.Application.Services;
using minimal.Domain.Entities;
using minimal.Domain.Interfaces;

public class ProductServiceTests
{
    private readonly Mock<IMinimalRepository<Product>> _repoMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repoMock = new Mock<IMinimalRepository<Product>>();
        _service = new ProductService(_repoMock.Object);
    }

    [Fact]
    public async Task Create_ShouldAddProduct_AndReturnId()
    {
        // Arrange
        var name = "Produto Teste";

        // Act
        var result = await _service.Create(name);

        // Assert
        Assert.NotNull(result);

        _repoMock.Verify(r => r.Add(It.Is<Product>(p =>
            p.Name == name &&
            p.Id == result
        )), Times.Once);

        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public void GetAll_ShouldReturnProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "A" },
            new() { Id = Guid.NewGuid(), Name = "B" }
        };

        _repoMock
            .Setup(r => r.Get())
            .Returns(products.AsQueryable());

        // Act
        var result = _service.GetAll();

        // Assert
        Assert.Equal(2, result.Count());
        Assert.Contains(result, p => p.Name == "A");
        Assert.Contains(result, p => p.Name == "B");

        _repoMock.Verify(r => r.Get(), Times.Once);
    }
}