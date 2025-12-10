namespace DeveloperCodePairing.Domain.Order
{
    public record OrderNumber(string Value)
    {
        public OrderNumber() : this(GenerateOrderNumber())
        {
        }

        private static string GenerateOrderNumber()
        {
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000000).ToString("D6");
            return timestamp + random;
        }
    }
}