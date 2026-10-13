using System.Data;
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
                var parameters = new DynamicParameters();

                for (int i = 0; i < chunk.Length; i++)
                {
                    if (i > 0)
                        sb.Append(',');
                    sb.Append($"(@n{i})");
                    parameters.Add($"n{i}", chunk[i].Name);
                }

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

        public async Task<IEnumerable<FirstNameEntity>> GetAllAsync()
        {
            if (_conn.State != ConnectionState.Open) _conn.Open();
            using var transaction = _conn.BeginTransaction();

            var sql =
                """
                    SELECT
                        Id, Name 
                    FROM 
                        first_name
                    ;
                """;
            var results = await _conn.QueryAsync<FirstNameEntity>(sql, null, transaction, commandTimeout: 120);
            transaction.Commit();
            return results;
        }
    }
}