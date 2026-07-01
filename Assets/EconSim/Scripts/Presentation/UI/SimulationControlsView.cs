using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EconSim.Presentation.UI
{
    public sealed class SimulationControlsView : MonoBehaviour
    {
        public Button PauseResumeButton;
        public Button StepButton;
        public TextMeshProUGUI PauseResumeLabel;
        public TextMeshProUGUI SpeedLabel;
        public Slider SpeedSlider;

        private SimulationTicker simulationTicker;

        public void Initialize(SimulationTicker ticker)
        {
            simulationTicker = ticker ?? throw new ArgumentNullException(nameof(ticker));

            if (PauseResumeButton != null)
            {
                PauseResumeButton.onClick.RemoveListener(TogglePause);
                PauseResumeButton.onClick.AddListener(TogglePause);
            }

            if (StepButton != null)
            {
                StepButton.onClick.RemoveListener(StepOneTick);
                StepButton.onClick.AddListener(StepOneTick);
            }

            if (SpeedSlider != null)
            {
                SpeedSlider.minValue = 0.02f;
                SpeedSlider.maxValue = 0.5f;
                SpeedSlider.value = simulationTicker.SecondsPerSimulationTick;
                SpeedSlider.onValueChanged.RemoveListener(SetSpeed);
                SpeedSlider.onValueChanged.AddListener(SetSpeed);
            }

            Refresh();
        }

        private void OnDestroy()
        {
            if (PauseResumeButton != null)
            {
                PauseResumeButton.onClick.RemoveListener(TogglePause);
            }

            if (StepButton != null)
            {
                StepButton.onClick.RemoveListener(StepOneTick);
            }

            if (SpeedSlider != null)
            {
                SpeedSlider.onValueChanged.RemoveListener(SetSpeed);
            }
        }

        private void Update()
        {
            Refresh();
        }

        private void TogglePause()
        {
            if (simulationTicker == null)
            {
                return;
            }

            if (simulationTicker.IsPaused)
            {
                simulationTicker.Resume();
            }
            else
            {
                simulationTicker.Pause();
            }

            Refresh();
        }

        private void StepOneTick()
        {
            simulationTicker?.StepOneTick();
            Refresh();
        }

        private void SetSpeed(float secondsPerTick)
        {
            if (simulationTicker == null)
            {
                return;
            }

            simulationTicker.SecondsPerSimulationTick = secondsPerTick;
            Refresh();
        }

        private void Refresh()
        {
            if (simulationTicker == null)
            {
                return;
            }

            if (PauseResumeLabel != null)
            {
                PauseResumeLabel.text = simulationTicker.IsPaused ? "Resume" : "Pause";
            }

            if (SpeedLabel != null)
            {
                SpeedLabel.text = $"Tick: {simulationTicker.SecondsPerSimulationTick:0.00}s";
            }
        }
    }
}
