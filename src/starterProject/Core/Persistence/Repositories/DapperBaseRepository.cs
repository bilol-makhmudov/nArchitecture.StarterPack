using ArchForge.Core.Persistence.Helper;
using ArchForge.Core.Persistence.Paging;
using Dapper;
using System.Data;
using System.Linq.Expressions;

namespace ArchForge.Core.Persistence.Repositories;
public class DapperBaseRepository<T> : IDapperBaseRepository<T> where T : class
{
    protected IDbConnection GetConnection()
    {
        return DapperDbConnectionProvider.GetConnection();
    }

    public async Task<bool> ExecuteAsync(string sql, object? param = null)
    {
        bool result = false;

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.ExecuteAsync(sql, param) > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        return result;
    }

    public async Task<bool> ExecuteScalarAsync(string sql, object? param = null)
    {
        bool result = false;

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.ExecuteScalarAsync<int>(sql, param) > 0;
            }
            finally
            {
                conn.Close();
            }
        }

        return result;
    }

    public async Task<IEnumerable<T>> GetAllAsync(string sql, object? param = null)
    {
        var result = Enumerable.Empty<T>();

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.QueryAsync<T>(sql, param);
            }
            finally
            {
                conn.Close();
            }
        }
        return result;
    }

    public async Task<IEnumerable<T>> GetAllWithCommandTypeAsync(string sql, object? param = null, CommandType commandType = CommandType.Text)
    {
        var result = Enumerable.Empty<T>();

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.QueryAsync<T>(sql, param, commandType: commandType);
            }
            finally
            {
                conn.Close();
            }
        }
        return result;
    }

    public async Task<IPaginate<T>> GetAllAsync(string tableName, string primaryColumnName, string orderByColumnName, Expression<Func<T, bool>>? predicate = null, int index = 0, int size = 10)
    {
        var items = Enumerable.Empty<T>();
        var totalCount = 0;

        string sql = $"Select * from {tableName} {{where}}";
        var param = new KeyValuePair<string, DynamicParameters>(sql, new DynamicParameters());

        if (predicate != null)
        {
            param = DapperExpressionHelper.GetWhere(predicate, sql);
            sql = param.Key;
        }

        string itemsQuery = $"SELECT COUNT({primaryColumnName}) AS WiseTotalCount FROM ({sql}) AS WiseQuery; SELECT * FROM ({sql}) AS WiseQuery ORDER BY {orderByColumnName} OFFSET {(index > 0 ? (index - 1) : 0) * size} ROWS FETCH NEXT {size} ROWS ONLY;";

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                var query = await conn.QueryMultipleAsync(itemsQuery, param.Value);
                totalCount = query.Read<int>().First();
                items = query.Read<T>();
            }
            finally
            {
                conn.Close();
            }
        }

        return new Paginate<T>
        {
            Index = index,
            Size = size,
            From = 0,
            Count = totalCount,
            Items = items.ToList(),
            Pages = (int)Math.Ceiling((double)totalCount / (double)size)
        };
    }

    public async Task<T?> GetAsync(string sql, object? param)
    {
        T? result;

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.QueryFirstOrDefaultAsync<T?>(sql, param);
            }
            finally
            {
                conn.Close();
            }
        }
        return result;
    }

    public Task<T?> GetAsync(string tableName, Expression<Func<T, bool>>? predicate = null)
    {
        string sql = $"Select * from {tableName} {{where}}";
        var param = new KeyValuePair<string, DynamicParameters>(sql, new DynamicParameters());

        if (predicate != null)
        {
            param = DapperExpressionHelper.GetWhere(predicate, sql);
            sql = param.Key;
        }

        return GetAsync(sql, param.Value);
    }

    public async Task<IEnumerable<T>> GetAllAsync(string sql, bool isDesc, string orderByName = "", object? param = null)
    {
        var result = Enumerable.Empty<T>();

        if (!string.IsNullOrEmpty(orderByName))
            sql += $" ORDER BY {orderByName}";

        sql += isDesc ? " DESC" : " ASC";

        using (IDbConnection conn = DapperDbConnectionProvider.GetConnection())
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                result = await conn.QueryAsync<T>(sql, param);
            }
            finally
            {
                conn.Close();
            }
        }
        return result;
    }
}
