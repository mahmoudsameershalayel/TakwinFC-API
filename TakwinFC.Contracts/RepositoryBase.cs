using TakwinFC.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Takwin.Infrastructure.Data;

namespace TakwinFC.Contracts
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    private readonly TakwinFCDbContext _context;
    public RepositoryBase(TakwinFCDbContext masterContext) => _context = masterContext;
    public IQueryable<T> FindAll() => _context.Set<T>().AsNoTracking();
    public IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression) => _context.Set<T>().Where(expression);
    public void Create(T entity) => _context.Set<T>().Add(entity);
    public void Create(List<T> entities) => _context.Set<T>().AddRange(entities);
    public void Update(T entity) => _context.Set<T>().Update(entity);
    public void Delete(T entity) => _context.Set<T>().Remove(entity);
    public void ClearAll(Expression<Func<T, bool>> expression) => _context.Set<T>().RemoveRange(FindByCondition(expression));
    public void ClearAll() => _context.Set<T>().RemoveRange(_context.Set<T>());
    public void ClearAll(List<T> entities) => _context.Set<T>().RemoveRange(entities);
    }
}