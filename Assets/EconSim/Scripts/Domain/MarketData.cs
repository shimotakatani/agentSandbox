using System;
using System.Collections.Generic;

namespace EconSim.Domain
{
    public sealed class MarketData
    {
        public MarketData()
        {
            Rows.Add(new MarketRow { Resource = ResourceType.Food });
            Rows.Add(new MarketRow { Resource = ResourceType.Wood });
            Rows.Add(new MarketRow { Resource = ResourceType.Money });
        }

        public int BuildingId { get; set; }

        public List<MarketRow> Rows { get; } = new();

        public MarketRow GetRow(ResourceType resource)
        {
            if (TryGetRow(resource, out var row))
            {
                return row;
            }

            throw new InvalidOperationException($"Market row for resource '{resource}' was not found.");
        }

        public bool TryGetRow(ResourceType resource, out MarketRow row)
        {
            for (var i = 0; i < Rows.Count; i++)
            {
                if (Rows[i].Resource == resource)
                {
                    row = Rows[i];
                    return true;
                }
            }

            row = null;
            return false;
        }
    }
}
