# EconSim Roadmap

## Version 0.1

Goal: build a minimal isolated vertical slice for one settlement and one aggregated market.

Scope:

- simulate 100 agents as plain data;
- show 10 representative agents in the Unity scene;
- create one settlement with houses, farms, and a market;
- track `food`, `wood`, and `money`;
- run a discrete day cycle with tick-based simulation;
- show market stock, price, demand, supply, and daily change in runtime UI;
- keep all EconSim work isolated under `Assets/EconSim`.

Non-goals:

- no DOTS/ECS;
- no multi-settlement transport;
- no full agent AI;
- no realistic exchange model.

## Version 0.2

Goal: expand the vertical slice into a small playable economy loop.

Scope:

- add more building roles and production chains;
- add clearer household consumption and income rules;
- improve market price reactions to demand and supply;
- add basic scenario balancing data;
- improve representative agent visualization;
- add diagnostics for daily production, consumption, and market movement.

## Version 0.3

Goal: prepare the simulation for multiple settlements and inter-market exchange.

Scope:

- support several settlements in one simulation world;
- keep separate market state per settlement;
- add resource movement between markets;
- introduce simple route or distance costs;
- compare local prices and shortages across settlements;
- keep simulation systems testable without Unity scenes.
