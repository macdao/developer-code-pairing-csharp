using DeveloperCodePairing.Domain;

namespace DeveloperCodePairing.Domain.Order
{
    public record OrderId(string Value)
    {
        public OrderId() : this(Identities.GenerateId())
        {
        }
    }
}