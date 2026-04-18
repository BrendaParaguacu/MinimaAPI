using minimal.Domain.Entities;

namespace minimal.Domain.Interfaces;

public interface IMinimalRepository<T> where T : BaseEntity
{
    T Add(T entity);
    T Update(T entity);
    void Remove(T entity);
    IQueryable<T> Get();
    T? GetOne(params object[] ids);
    Task SaveChangesAsync();
}