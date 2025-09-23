using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Kukushka.Data.Entities.Base;
using SQLite;

namespace Kukushka.Data.Repositories.Base;

public abstract class BaseSQLRepository<T> : IRepository<T>  where T : class, IEntity, new()
{
    private readonly ISQLiteAsyncConnection _connection;

    protected BaseSQLRepository(ISQLiteAsyncConnection connection)
    {
        _connection = connection;
        _connection.CreateTableAsync<T>().Wait();
        IsReady = true;
    }

    public bool IsReady { get; private set; }

    public async Task<Guid?> Create(T item)
    {
        if (!IsReady)
            return null;
        
        if (await _connection.InsertAsync(item) != 1)
            return null;
        
        return item.Id;
    }

    public async Task<bool> Update(T item)
    {
        if (!IsReady)
            return false;

        return await _connection.UpdateAsync(item) == 1;
    }

    public async Task<bool> Delete(T item)
    {
        if (!IsReady)
            return false;

        return await _connection.DeleteAsync(item) == 1;
    }

    public async Task<IEnumerable<T>> GetAll(int? skip = null, int? take = null)
    {
        if (!IsReady)
            return [];

        var query = _connection.Table<T>();
        if (skip.HasValue)
            query = query.Skip(skip.Value);
        
        if (take.HasValue)
            query = query.Take(take.Value);
        
        return await query.ToArrayAsync();
    }

    public async Task<T?> GetById(Guid id)
    {
        if (!IsReady)
            return null;
        
        return await _connection.FindAsync<T>(x => x.Id == id);
    }

    public async Task<IEnumerable<T>> FilterBy(Expression<Func<T, bool>> predicate, int? skip = null, int? take = null)
    {
        if (!IsReady)
            return [];
        
        var query = _connection.Table<T>().Where(predicate);
        if (skip.HasValue)
            query = query.Skip(skip.Value);
        
        if (take.HasValue)
            query = query.Take(take.Value);
        
        return await query.ToArrayAsync();
    }
    
    public async Task<bool> EraseAll()
    {
        if (!IsReady)
            return false;
        
        await _connection.Table<T>().DeleteAsync(x => true);
        return true;
    }
}