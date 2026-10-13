using System.Data;
using System.Text;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.IRepositories;

namespace FlashSale.Infrastructure.Repositories
{
    public class LastNameRepository : ILastNameRepository
    {
        private readonly IDbConnection _db;

        public LastNameRepository(
            IDbConnection db
        )
        {
            _db = db;
        }

        public async Task AddLastName(List<LastNameEntity> entities)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var transaction = _db.BeginTransaction();

            var sb = new StringBuilder("INSERT INTO last_name (Name) VALUES ");
            var parameters = new DynamicParameters();

            foreach (var chunk in entities.Chunk(1000))
            {
                for (var i = 0; i < chunk.Length; i++)
                {
                    if (i > 0)
                        sb.Append(',');

                    sb.Append($"(@n{i})");
                    parameters.Add($"n{i}", chunk[i].Name);
                }

                var sql = sb.ToString();
                await _db.ExecuteAsync(sql, parameters, transaction, commandTimeout: 120);
            }

            transaction.Commit();
        }
    }
}