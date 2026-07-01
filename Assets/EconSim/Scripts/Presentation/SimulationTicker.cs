using System;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class SimulationTicker : MonoBehaviour
    {
        [SerializeField] private float secondsPerSimulationTick = 0.1f;
        [SerializeField] private bool isPaused;

        private SimulationWorld world;
        private SimulationSettings settings;
        private float accumulatedSeconds;

        public float SecondsPerSimulationTick
        {
            get => secondsPerSimulationTick;
            set => secondsPerSimulationTick = Mathf.Max(0.001f, value);
        }

        public bool IsPaused
        {
            get => isPaused;
            private set => isPaused = value;
        }

        public void Initialize(SimulationWorld simulationWorld, SimulationSettings simulationSettings)
        {
            world = simulationWorld ?? throw new ArgumentNullException(nameof(simulationWorld));
            settings = simulationSettings ?? throw new ArgumentNullException(nameof(simulationSettings));
            accumulatedSeconds = 0f;
        }

        public void Pause()
        {
            IsPaused = true;
        }

        public void Resume()
        {
            IsPaused = false;
        }

        public void StepOneTick()
        {
            if (world == null || settings == null)
            {
                return;
            }

            world.Tick(settings);
        }

        private void Update()
        {
            if (world == null || settings == null || isPaused)
            {
                return;
            }

            accumulatedSeconds += Time.deltaTime;
            while (accumulatedSeconds >= secondsPerSimulationTick)
            {
                StepOneTick();
                accumulatedSeconds -= secondsPerSimulationTick;
            }
        }
    }
}
