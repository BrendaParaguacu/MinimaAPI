using minimal.Domain.Entities;
using minimal.Domain.Interfaces;

namespace minimal.Application.Services;

public class ProductService(IMinimalRepository<Product> repo)
{
    private readonly IMinimalRepository<Product> _repo = repo;

    public async Task<Guid?> Create(string name)
    {
        var product = new Product { Id = Guid.NewGuid(), Name = name };

        _repo.Add(product);
        await _repo.SaveChangesAsync();

        return product.Id;
    }

    public IEnumerable<Product> GetAll()
    {
        return [.. _repo.Get()];
    }
}