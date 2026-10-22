using System.Data.Common;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Repositories;

namespace FlashSale.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private DbConnection _conn;

        public ProductRepository
        (
            DbConnection conn
        )
        {
            _conn = conn;
        }

        public async Task<List<ProductEntity>> GetProductsAsync(List<long> ids)
        {
            var sql =
                """
                    SELECT
                        id, name, price, stock, sale_start_at, sale_end_at, 
                        created_at, updated_at
                    FROM
                        products
                    WHERE
                        id IN @Ids
                """;
            var results = await _conn.QueryAsync<ProductEntity>(sql, new { ids });
            return results.ToList();
        }

    }
}