using minimal.Domain.Entities;
using minimal.Domain.Interfaces;
using minimal.Infrastructure.Context;

namespace minimal.Infrastructure.Repository;

public class MinimalRepository<T>(AppDbContext context) : IMinimalRepository<T>
    where T : BaseEntity
{
    public T Add(T entity) => context.Set<T>().Add(entity).Entity;

    public T Update(T entity) => context.Set<T>().Update(entity).Entity;

    public void Remove(T entity) => context.Set<T>().Remove(entity);

    public IQueryable<T> Get() => context.Set<T>();

    public T? GetOne(params object[] ids) => context.Find<T>(ids);

    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}