using DeveloperCodePairing.Domain.Order;
using Order = DeveloperCodePairing.Domain.Order.Order;
using OrderId = DeveloperCodePairing.Domain.Order.OrderId;

namespace DeveloperCodePairing.Infrastructure.Persistence.OrderRepository
{
    /// <summary>
    /// Repository interface for Order persistence
    /// </summary>
    public interface IOrderRepository
    {
        /// <summary>
        /// Saves an order to the persistence layer
        /// </summary>
        /// <param name="order">The order to save</param>
        Task Save(Order order);

        /// <summary>
        /// Finds an order by its ID
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <returns>The order if found, null otherwise</returns>
        Task<Order?> FindById(OrderId orderId);

        /// <summary>
        /// Finds orders by user ID
        /// </summary>
        /// <param name="userId">The user ID</param>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>List of orders</returns>
        Task<(List<Order> Orders, int TotalCount)> FindByUserId(string userId, int page = 1, int pageSize = 10);
    }
}