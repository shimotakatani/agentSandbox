# EconSim Architecture

EconSim `0.1` is a minimal vertical slice isolated from the marketplace template. The core rule is to keep simulation data and gameplay rules independent from Unity scene objects.

## Layers

### Domain

Domain code contains plain C# data models and enums. It should not depend on Unity scene objects, MonoBehaviours, prefabs, or UI.

Expected responsibilities:

- agents, agent states, inventories, and ownership links;
- settlements, buildings, and building types;
- resources and resource stacks;
- market rows, prices, stock, demand, and supply.

### Systems

Systems code mutates domain data according to simulation rules. It should stay deterministic and testable without opening Unity scenes.

Expected responsibilities:

- agent daily routines;
- farm production;
- house consumption;
- market exchange and price updates;
- day-cycle and tick progression.

### Presentation

Presentation code renders the current simulation state in Unity. It may read domain data, but must not own economic rules or mutate inventories, prices, production, or consumption directly.

Expected responsibilities:

- map and building views;
- representative agent views for a small sample of simulated agents;
- runtime market table UI;
- visual state updates such as `AtHome`, `Working`, `GoingToMarket`, and `Idle`.

### Authoring

Authoring code and assets define editable scenario data for Unity. They configure the simulation, but should not become the place where runtime rules live.

Expected responsibilities:

- scenario assets;
- resource definitions;
- building definitions;
- prefab and scene references used by bootstrap code.

## Runtime Flow

1. Bootstrap loads an authoring scenario.
2. The scenario creates a plain C# simulation world.
3. Systems advance the world on discrete ticks.
4. Presentation reads the world state and updates Unity views.
5. UI reads market data and shows aggregated stock, prices, demand, supply, and daily changes.
