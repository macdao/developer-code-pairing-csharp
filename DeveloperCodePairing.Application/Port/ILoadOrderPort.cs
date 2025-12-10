using DeveloperCodePairing.Domain.Order;

namespace DeveloperCodePairing.Application.Port
{
    /// <summary>
    /// Port for loading orders.
    /// Outbound port - called by application layer, implemented by adapters.
    /// </summary>
    public interface ILoadOrderPort
    {
        /// <summary>
        /// Find an order by its ID.
        /// </summary>
        /// <param name="orderId">the order ID</param>
        /// <returns>Optional containing the order if found</returns>
        Task<Order?> FindById(OrderId orderId);
    }
}