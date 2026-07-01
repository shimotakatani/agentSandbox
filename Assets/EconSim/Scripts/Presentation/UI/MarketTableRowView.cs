using System;
using EconSim.Domain;
using TMPro;
using UnityEngine;

namespace EconSim.Presentation.UI
{
    public sealed class MarketTableRowView : MonoBehaviour
    {
        private static readonly Color PositiveDeltaColor = new(0.45f, 0.95f, 0.55f);
        private static readonly Color NegativeDeltaColor = new(1f, 0.45f, 0.45f);
        private static readonly Color NeutralDeltaColor = new(0.9f, 0.9f, 0.9f);

        public TextMeshProUGUI ResourceText;
        public TextMeshProUGUI StockText;
        public TextMeshProUGUI DemandText;
        public TextMeshProUGUI SupplyText;
        public TextMeshProUGUI PriceText;
        public TextMeshProUGUI DailyDeltaText;

        private MarketRow row;

        public void Bind(MarketRow marketRow)
        {
            row = marketRow ?? throw new ArgumentNullException(nameof(marketRow));
            Refresh();
        }

        public void Refresh()
        {
            if (row == null)
            {
                return;
            }

            SetText(ResourceText, MarketUiFormatter.FormatResource(row.Resource));
            SetText(StockText, MarketUiFormatter.FormatInteger(row.Stock));
            SetText(DemandText, MarketUiFormatter.FormatInteger(row.Demand));
            SetText(SupplyText, MarketUiFormatter.FormatInteger(row.Supply));
            SetText(PriceText, MarketUiFormatter.FormatPrice(row.Price));
            SetText(DailyDeltaText, MarketUiFormatter.FormatDailyDelta(row.DailyDelta));

            if (DailyDeltaText != null)
            {
                DailyDeltaText.color = row.DailyDelta > 0
                    ? PositiveDeltaColor
                    : row.DailyDelta < 0
                        ? NegativeDeltaColor
                        : NeutralDeltaColor;
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null)
            {
                text.text = value;
            }
        }
    }
}
