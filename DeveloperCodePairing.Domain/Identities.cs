using System;

namespace DeveloperCodePairing.Domain
{
    public static class Identities
    {
        public static string GenerateId()
        {
            return Guid.NewGuid().ToString();
        }
    }
}