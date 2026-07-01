using System;

namespace EconSim.Domain
{
    public readonly struct ResourceAmount
    {
        public ResourceAmount(ResourceType resource, int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Resource amount cannot be negative.");
            }

            Resource = resource;
            Amount = amount;
        }

        public ResourceType Resource { get; }

        public int Amount { get; }
    }
}
