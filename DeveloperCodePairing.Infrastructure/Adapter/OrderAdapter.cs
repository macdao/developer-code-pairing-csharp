using DeveloperCodePairing.Application.Port;
using DeveloperCodePairing.Domain.Order;
using DeveloperCodePairing.Infrastructure.Persistence.OrderRepository;

namespace DeveloperCodePairing.Infrastructure.Adapter
{
    /// <summary>
    /// Implementation of ISaveOrderPort for persisting orders
    /// </summary>
    public class SaveOrderAdapter : ISaveOrderPort
    {
        private readonly IOrderRepository _orderRepository;

        /// <summary>
        /// Initializes a new instance of the SaveOrderAdapter class
        /// </summary>
        /// <param name="orderRepository">The order repository</param>
        public SaveOrderAdapter(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        /// <summary>
        /// Saves an order to the repository
        /// </summary>
        /// <param name="order">The order to save</param>
        /// <returns>A task representing the save operation</returns>
        /// <exception cref="ArgumentNullException">Thrown when order is null</exception>
        public async Task Save(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            await _orderRepository.Save(order);
        }
    }

    /// <summary>
    /// Implementation of ILoadOrderPort for loading orders
    /// </summary>
    public class LoadOrderAdapter : ILoadOrderPort
    {
        private readonly IOrderRepository _orderRepository;

        /// <summary>
        /// Initializes a new instance of the LoadOrderAdapter class
        /// </summary>
        /// <param name="orderRepository">The order repository</param>
        public LoadOrderAdapter(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        /// <summary>
        /// Finds an order by its ID
        /// </summary>
        /// <param name="orderId">The order ID</param>
        /// <returns>A task representing the find operation with the order if found, null otherwise</returns>
        /// <exception cref="ArgumentNullException">Thrown when orderId is null</exception>
        public async Task<Order?> FindById(OrderId orderId)
        {
            ArgumentNullException.ThrowIfNull(orderId);

            return await _orderRepository.FindById(orderId);
        }
    }
}