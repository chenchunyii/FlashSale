using System.Data;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Enums;
using FlashSale.Domain.IRepositories;
using FlashSale.Domain.Models;

namespace FlashSale.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDbConnection _conn;

        public OrderRepository
        (
            IDbConnection conn
        )
        {
            _conn = conn;
        }

        public async Task<FlashSaleDetail?> FlashSaleAsync(OrderEntity entity)
        {
            if (_conn.State != ConnectionState.Open) _conn.Open();

            using var transaction = _conn.BeginTransaction();

            var isDecreased = await TryDecreaseStockAsync(entity, transaction);
            if (!isDecreased)
            {
                transaction.Rollback();
                return null;
            }

            long orderId = await InsertAsync(entity, transaction);

            transaction.Commit();

            return await GetOrderDetailAsync(orderId);
        }

        private async Task<FlashSaleDetail> GetOrderDetailAsync(long orderId)
        {
            var sql =
                    """
                        SELECT
                            u.email, 
                            p.name AS product_name,
                            o.quantity, o.price, o.status, o.updated_at
                        FROM
                            orders o
                        JOIN
                            users u
                        ON
                            u.id = o.user_id
                        JOIN
                            products p
                        ON
                            p.id = o.product_id
                        WHERE
                            o.id = @id
                        ;                        
                    """
                    ;

            var parameters = new DynamicParameters();
            parameters.Add("@id", orderId);

            return await _conn.QuerySingleAsync<FlashSaleDetail>(sql, parameters);
        }

        private async Task<long> InsertAsync(OrderEntity entity, IDbTransaction transaction)
        {
            var sql =
                    """
                        INSERT INTO
                            orders (user_id, product_id, quantity, price, status)
                        SELECT
                            @UserId, id, @Quantity, price, @Status
                        FROM 
                            products
                        WHERE
                            id = @ProductId
                        ;

                        SELECT LAST_INSERT_ID()
                        ;
                    """
                    ;
            var parameters = new DynamicParameters();
            parameters.Add("UserId", entity.UserId);
            parameters.Add("ProductId", entity.ProductId);
            parameters.Add("Quantity", entity.Quantity);
            parameters.Add("Status", entity.Status);
            return await _conn.ExecuteScalarAsync<long>(sql, parameters, transaction: transaction);
        }

        private async Task<bool> TryDecreaseStockAsync(OrderEntity entity, IDbTransaction transaction)
        {
            var sql =
                    """
                        UPDATE
                            products
                        SET
                            stock = stock - @Quantity
                        WHERE
                            id = @ProductId
                            AND stock >= @Quantity
                        ;
                    """;
            var parameters = new DynamicParameters();
            parameters.Add("@ProductId", entity.ProductId);
            parameters.Add("@Quantity", entity.Quantity);
            int rows = await _conn.ExecuteAsync(sql, parameters, transaction: transaction);
            return rows > 0;
        }
    }
}