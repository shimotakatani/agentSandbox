using System;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class SimulationClock
    {
        public void Tick(SimulationWorld world, SimulationSettings settings)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (settings.TicksPerDay <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(settings.TicksPerDay), "Ticks per day must be greater than zero.");
            }

            if (world.CurrentDay < 0)
            {
                throw new InvalidOperationException("Current day cannot be negative.");
            }

            if (world.CurrentTick < 0)
            {
                throw new InvalidOperationException("Current tick cannot be negative.");
            }

            var nextTick = world.CurrentTick + 1;
            var nextDay = world.CurrentDay;

            if (nextTick >= settings.TicksPerDay)
            {
                nextTick = 0;
                nextDay++;
            }

            world.SetTime(nextDay, nextTick);
        }
    }
}
