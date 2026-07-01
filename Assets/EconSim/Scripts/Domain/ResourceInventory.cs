using System;
using System.Collections.Generic;

namespace EconSim.Domain
{
    public sealed class ResourceInventory
    {
        private readonly Dictionary<ResourceType, int> amounts = new();

        public int GetAmount(ResourceType resource)
        {
            return amounts.TryGetValue(resource, out var amount) ? amount : 0;
        }

        public void SetAmount(ResourceType resource, int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Resource amount cannot be negative.");
            }

            amounts[resource] = amount;
        }
    }
}
