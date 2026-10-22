using System.Data;
using System.Data.Common;
using System.Text;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Repositories;

namespace FlashSale.Infrastructure.Repositories
{
    public class LastNameRepository : ILastNameRepository
    {
        private readonly DbConnection _conn;

        public LastNameRepository(
            DbConnection conn
        )
        {
            _conn = conn;
        }

        public async Task AddLastNameAsync(List<LastNameEntity> entities)
        {
            if (_conn.State != ConnectionState.Open)
                _conn.Open();

            using var transaction = _conn.BeginTransaction();

            foreach (var chunk in entities.Chunk(1000))
            {
                var sb = new StringBuilder("INSERT INTO last_name (Name) VALUES ");
                var parameters = new DynamicParameters();
                for (var i = 0; i < chunk.Length; i++)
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
        }

        public async Task<IReadOnlyList<LastNameEntity>> GetAllByKeysetAsync(long id, int limit)
        {
            var sql =
                """
                    SELECT
                        Id, Name
                    FROM
                        last_name
                    WHERE
                        Id > @Id
                    ORDER BY
                        Id
                    LIMIT
                        @Limit
                    ;
                """;

            var result = await _conn.QueryAsync<LastNameEntity>(sql, new { Id = id, Limit = limit });
            return result.AsList();
        }
    }
}