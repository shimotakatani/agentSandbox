using System;
using System.Collections.Generic;

namespace EconSim.Domain
{
    public sealed class ResourceInventory
    {
        private readonly Dictionary<ResourceType, ResourceAmount> amounts = new();

        public int GetAmount(ResourceType resource)
        {
            return amounts.TryGetValue(resource, out var amount) ? amount.Amount : 0;
        }

        public void SetAmount(ResourceType resource, int amount)
        {
            amounts[resource] = new ResourceAmount(resource, amount);
        }
    }
}
