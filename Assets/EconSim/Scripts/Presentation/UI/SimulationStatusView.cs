using System;
using EconSim.Simulation;
using TMPro;
using UnityEngine;

namespace EconSim.Presentation.UI
{
    public sealed class SimulationStatusView : MonoBehaviour
    {
        public TextMeshProUGUI DayText;
        public TextMeshProUGUI TickText;
        public TextMeshProUGUI TimeOfDayText;
        public TextMeshProUGUI AgentsText;
        public TextMeshProUGUI VisibleAgentsText;

        private SimulationWorld world;
        private SimulationSettings settings;

        public void Initialize(SimulationWorld simulationWorld, SimulationSettings simulationSettings)
        {
            world = simulationWorld ?? throw new ArgumentNullException(nameof(simulationWorld));
            settings = simulationSettings ?? throw new ArgumentNullException(nameof(simulationSettings));
            Refresh();
        }

        public void Refresh()
        {
            if (world == null || settings == null)
            {
                return;
            }

            SetText(DayText, $"Day {world.CurrentDay}");
            SetText(TickText, MarketUiFormatter.FormatTick(world, settings));
            SetText(TimeOfDayText, MarketUiFormatter.FormatTimeOfDay(world, settings));
            SetText(AgentsText, $"Agents {settings.AgentsCount}");
            SetText(VisibleAgentsText, $"Visible {settings.RepresentativeAgentsCount}");
        }

        private void Update()
        {
            Refresh();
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
