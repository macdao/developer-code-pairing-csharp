using DeveloperCodePairing.Domain.Order;
using DeveloperCodePairing.Domain.User;
using Order = DeveloperCodePairing.Domain.Order.Order;
using OrderId = DeveloperCodePairing.Domain.Order.OrderId;

namespace DeveloperCodePairing.Infrastructure.Persistence.OrderRepository
{
    /// <summary>
    /// In-memory implementation of IOrderRepository for testing/demo purposes
    /// </summary>
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<string, Order> _orders = new();

        /// <summary>
        /// Saves an order to the in-memory storage
        /// </summary>
        /// <param name="order">The order to save</param>
        /// <returns>A task representing the save operation</returns>
        /// <exception cref="ArgumentNullException">Thrown when order is null</exception>
        public Task Save(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            _orders[order.Id.Value] = order;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Finds an order by its ID
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <returns>A task representing the find operation with the order if found, null otherwise</returns>
        /// <exception cref="ArgumentNullException">Thrown when orderId is null</exception>
        public Task<Order?> FindById(OrderId orderId)
        {
            if (orderId == null)
                throw new ArgumentNullException(nameof(orderId));

            _orders.TryGetValue(orderId.Value, out var order);
            return Task.FromResult(order);
        }

        /// <summary>
        /// Finds orders by user ID with pagination
        /// </summary>
        /// <param name="userId">The user ID to search for</param>
        /// <param name="page">The page number (default: 1)</param>
        /// <param name="pageSize">The page size (default: 10)</param>
        /// <returns>A task representing the find operation with a tuple of orders and total count</returns>
        /// <exception cref="ArgumentException">Thrown when userId is null or empty</exception>
        public Task<(List<Order> Orders, int TotalCount)> FindByUserId(string userId, int page = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be null or empty", nameof(userId));

            var userOrders = _orders.Values
                .Where(o => o.UserId.Value == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            var totalCount = userOrders.Count;
            var pagedOrders = userOrders
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult((pagedOrders, totalCount));
        }
    }
}