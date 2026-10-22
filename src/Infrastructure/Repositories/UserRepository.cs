using System.Data;
using System.Data.Common;
using System.Text;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Repositories;

namespace FlashSale.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection _conn;

        public UserRepository(
            DbConnection conn
        )
        {
            _conn = conn;
        }

        public async Task<int> AddUserAsync(List<UserEntity> entities)
        {
            if (_conn.State != ConnectionState.Open) _conn.Open();
            int result = 0;
            var duplicateSql =
                """
                    ON DUPLICATE KEY UPDATE name = name
                """;

            using var transaction = _conn.BeginTransaction();
            foreach (var chunk in entities.Chunk(1000))
            {
                var parameters = new DynamicParameters();
                var sb = new StringBuilder("INSERT INTO users (name, email, created_at, updated_at) VALUES ");

                for (int i = 0; i < chunk.Length; i++)
                {
                    if (i > 0) sb.Append(',');

                    sb.Append($"(@name{i}, @email{i}, @createdAt{i}, @updatedAt{i})");
                    parameters.Add($"@name{i}", chunk[i].Name);
                    parameters.Add($"@email{i}", chunk[i].Email);
                    parameters.Add($"@createdAt{i}", chunk[i].CreatedAt);
                    parameters.Add($"@updatedAt{i}", chunk[i].UpdatedAt);
                }

                sb.Append(duplicateSql);
                var sql = sb.ToString();
                result += await _conn.ExecuteAsync(sql, parameters, transaction: transaction, commandTimeout: 120);
            }
            transaction.Commit();
            return result;
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUsersByKeysetAsync(long id, int limit)
        {
            var sql =
                """
                    SELECT
                        id, name, email, created_at, updated_at
                    FROM 
                        users
                    WHERE
                        id > @Id
                    ORDER BY
                        id
                    LIMIT
                        @Limit
                    ;
                """;
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@Limit", limit);
            var result = await _conn.QueryAsync<UserEntity>(sql, parameters, commandTimeout: 600);
            return result.AsList();
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUsersByOffsetAsync(int offset, int limit)
        {
            var sql =
                """
                    SELECT
                        id, name, email, created_at, updated_at
                    FROM
                        users
                    ORDER BY
                        id
                    LIMIT
                        @Limit
                    OFFSET
                        @Offset
                """;

            var parameters = new DynamicParameters();
            parameters.Add("@Offset", offset);
            parameters.Add("@Limit", limit);
            var result = await _conn.QueryAsync<UserEntity>(sql, parameters, commandTimeout: 600);
            return result.AsList();
        }

        public async Task<IReadOnlyList<UserEntity>> GetAllUsersBySlowCaseAsync()
        {
            var sql =
                """
                    SELECT 
                        id, name, email, created_at, updated_at
                    FROM
                        users
                    ;
                """;

            var result = await _conn.QueryAsync<UserEntity>(sql, commandTimeout: 600);
            return result.AsList();
        }
    }
}