using System.Text.RegularExpressions;

namespace DeveloperCodePairing.Domain.Order
{
    public class DeliveryInfo
    {
        private static readonly Regex PhonePattern = new Regex(@"^1[3-9]\d{9}$", RegexOptions.Compiled);
        private const int MaxAddressLength = 500;

        public string RecipientName { get; }
        public string RecipientPhone { get; }
        public string Address { get; }

        public DeliveryInfo(string recipientName, string recipientPhone, string address)
        {
            if (string.IsNullOrWhiteSpace(recipientName))
            {
                throw new ArgumentException("收货人姓名不能为空", nameof(recipientName));
            }

            if (string.IsNullOrWhiteSpace(recipientPhone) || !PhonePattern.IsMatch(recipientPhone))
            {
                throw new ArgumentException("手机号格式不正确", nameof(recipientPhone));
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("收货地址不能为空", nameof(address));
            }

            if (address.Length > MaxAddressLength)
            {
                throw new ArgumentException($"收货地址长度不能超过{MaxAddressLength}字符", nameof(address));
            }

            RecipientName = recipientName;
            RecipientPhone = recipientPhone;
            Address = address;
        }

        public override bool Equals(object? obj)
        {
            return obj is DeliveryInfo other &&
                   RecipientName == other.RecipientName &&
                   RecipientPhone == other.RecipientPhone &&
                   Address == other.Address;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RecipientName, RecipientPhone, Address);
        }
    }
}