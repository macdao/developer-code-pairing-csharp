using DeveloperCodePairing.Domain.Order;

namespace DeveloperCodePairing.Application.Port
{
    /// <summary>
    /// Port for saving orders.
    /// Outbound port - called by application layer, implemented by adapters.
    /// </summary>
    public interface ISaveOrderPort
    {
        /// <summary>
        /// Save an order.
        /// </summary>
        /// <param name="order">the order to save</param>
        Task Save(Order order);
    }
}