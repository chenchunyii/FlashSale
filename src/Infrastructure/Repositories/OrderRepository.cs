using System.Data;
using System.Data.Common;
using Dapper;
using FlashSale.Domain.Entities;
using FlashSale.Domain.Repositories;
using FlashSale.Domain.Models;

namespace FlashSale.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DbConnection _conn;

        public OrderRepository
        (
            DbConnection conn
        )
        {
            _conn = conn;
        }

        public async Task<long?> CreateFlashSaleOrderAsync(OrderEntity entity, CancellationToken ct)
        {
            if (_conn.State != ConnectionState.Open) await _conn.OpenAsync(ct);

            await using var transaction = await _conn.BeginTransactionAsync(ct);

            var isDecreased = await TryDecreaseStockAsync(entity, transaction, ct);
            if (!isDecreased)
            {
                await transaction.RollbackAsync();
                return null;
            }

            long orderId = await InsertAsync(entity, transaction, ct);

            await transaction.CommitAsync();
            return orderId;
        }

        public async Task<FlashSaleDetail> GetOrderDetailAsync
        (
            long orderId,
            CancellationToken ct
        )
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

            var command = new CommandDefinition(sql, parameters, cancellationToken: ct);
            return await _conn.QuerySingleAsync<FlashSaleDetail>(command);
        }

        private async Task<long> InsertAsync(
            OrderEntity entity,
            IDbTransaction transaction,
            CancellationToken ct
        )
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

            var command = new CommandDefinition(sql, parameters, transaction: transaction, cancellationToken: ct);
            return await _conn.ExecuteScalarAsync<long>(command);
        }

        private async Task<bool> TryDecreaseStockAsync
        (
            OrderEntity entity,
            IDbTransaction transaction,
            CancellationToken ct
        )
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
            var command = new CommandDefinition(sql, parameters, transaction: transaction, cancellationToken: ct);
            int rows = await _conn.ExecuteAsync(command);
            return rows > 0;
        }
    }
}