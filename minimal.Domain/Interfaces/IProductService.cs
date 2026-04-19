using minimal.Domain.DTOs;

namespace minimal.Domain.Interfaces;

public interface IProductService
{
    Task<Guid> CreateAsync(CreateProductDto dto);
    IEnumerable<ProductDto> GetAll();
}