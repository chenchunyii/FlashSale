using System.Data;
using System.Data.Common;
using System.Text;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.IRepositories;

namespace FlashSale.Infrastructure.Repositories
{
    public class FirstNameRepository : IFirstNameRepository
    {
        private readonly IDbConnection _conn;
        public FirstNameRepository(
            IDbConnection conn
        )
        {
            _conn = conn;
        }
        public async Task InsertAsync(List<FirstNameEntity> request)
        {
            if (_conn.State != ConnectionState.Open)
                _conn.Open();
            using var transaction = _conn.BeginTransaction();

            // INSERT INTO first_name (name) VALUES (@n0),(@n1),(@n2)
            foreach (var chunk in request.Chunk(1000))
            {
                var sb = new StringBuilder("INSERT INTO first_name (name) VALUES ");
                var duplicateSql = " ON DUPLICATE KEY UPDATE name = name";
                var parameters = new DynamicParameters();

                for (int i = 0; i < chunk.Length; i++)
                {
                    if (i > 0)
                        sb.Append(", ");
                    sb.Append($"(@n{i})");
                    parameters.Add($"n{i}", chunk[i].Name);
                }
                sb.Append(duplicateSql);
                var sql = sb.ToString();
                await _conn.ExecuteAsync(sql, parameters, transaction, commandTimeout: 120);
            }

            transaction.Commit();
            // 匯入 28638 筆，耗時 967 ms，29603 筆/秒
        }

        public async Task InsertOneByOneAsync(List<FirstNameEntity> request)
        {
            if (_conn.State != ConnectionState.Open) _conn.Open();
            using var transaction = _conn.BeginTransaction();
            await _conn.ExecuteAsync("INSERT INTO first_name (name) VALUES (@Name);", request, transaction, commandTimeout: 600);
            transaction.Commit();
            // 匯入 28638 筆，耗時 12928 ms，2215 筆/秒
        }

        public async Task<long> GetFirstNameCountAsync()
        {
            var sql =
                """
                    SELECT 
                        Count(name)
                    FROM
                        first_name
                    ;
                """;
            var result = await _conn.ExecuteScalarAsync<long>(sql);
            return result;
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetPageByOffsetAsync(long offset, int limit)
        {
            var sql =
                """
                    SELECT 
                        Id, Name
                    FROM 
                        first_name
                    ORDER BY
                        Id
                    LIMIT
                        @Limit
                    OFFSET
                        @Offset
                    ;
                """;
            var parameters = new { Limit = limit, Offset = offset };
            var result = await _conn.QueryAsync<FirstNameEntity>(sql, parameters);
            return result.AsList();
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetPageByKeysetAsync(long id, int limit)
        {
            var sql =
                """
                    SELECT
                        Id, Name
                    FROM 
                        first_name
                    WHERE
                        Id > @Id
                    ORDER BY
                        Id
                    LIMIT
                        @Limit
                    ;
                """;

            var parameters = new { Id = id, Limit = limit };
            var result = await _conn.QueryAsync<FirstNameEntity>(sql, parameters);
            return result.AsList();
        }

        public IAsyncEnumerable<FirstNameEntity> GetAllByUnbufferedAsync()
        {
            var sql =
                """
                    SELECT
                        Id, Name 
                    FROM 
                        first_name
                    ;
                """;
            var conn = (DbConnection)_conn;
            return conn.QueryUnbufferedAsync<FirstNameEntity>(sql, commandTimeout: 600);
        }

        public async Task<IReadOnlyList<FirstNameEntity>> GetAllBySlowCaseAsync()
        {
            var sql =
                """
                    SELECT
                        Id, Name 
                    FROM 
                        first_name
                    ;
                """;
            var results = await _conn.QueryAsync<FirstNameEntity>(sql, commandTimeout: 120);
            return results.AsList();
        }
    }
}