using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Kukushka.Data.Entities.Base;

namespace Kukushka.Data.Repositories.Base;

public interface IRepository<T> where T : class, IEntity
{
    Task<Guid?> Create(T item);
    
    Task<bool> Update(T item);
    
    Task<bool> Delete(T item);
    
    Task<IEnumerable<T>> GetAll(int? skip = null, int? take = null);
    
    public Task<T?> GetById(Guid id);
    
    public Task<IEnumerable<T>> FilterBy(Expression<Func<T, bool>> predicate, int? skip = null, int? take = null);
    
    public Task<bool> EraseAll();
    
    public bool IsReady { get; }
}