using ArchForge.Core.Persistence.Paging;
using System.Data;
using System.Linq.Expressions;

namespace ArchForge.Core.Persistence.Repositories;
public interface IDapperBaseRepository<T> where T : class
{
    Task<bool> ExecuteAsync(string sql, object? param = null);
    Task<bool> ExecuteScalarAsync(string sql, object? param = null);
    Task<T?> GetAsync(string sql, object? param = null);
    Task<T?> GetAsync(string tableName, Expression<Func<T, bool>>? predicate = null);
    Task<IEnumerable<T>> GetAllAsync(string sql, object? param = null);
    Task<IEnumerable<T>> GetAllAsync(string sql, bool isDesc, string orderByName = "", object? param = null);
    Task<IEnumerable<T>> GetAllWithCommandTypeAsync(string sql, object? param = null, CommandType commandType = CommandType.Text);
    Task<IPaginate<T>> GetAllAsync(string tableName, string primaryColumnName, string orderByColumnName, Expression<Func<T, bool>>? predicate = null, int index = 0, int size = 10);
}
