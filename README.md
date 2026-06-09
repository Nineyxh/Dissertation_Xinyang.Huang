# Extending Dormans' Lock-Key Graph Grammar with a Five-Element Cyclic State Machine for 3D Procedural Level Generation

A procedural content generation (PCG) engine for academic research, implemented in C#.  
Developed as part of COM6016M dissertation, York St John University, 2026.

Author: Xinyang Huang (240158318), Supervisor: David Gundry, Module: COM6016M Dissertation, University: York St John University.
---

## Overview

This engine generates dungeon/level graphs using **context-sensitive graph grammars** combined with a **Five-Element cyclic state machine**, extending the consumable lock-key model proposed by Dormans (2010) into a cyclic, transformation-based framework.

The project is structured as a pure algorithmic engine with no runtime dependency on Unity or any game engine. Unity serves only as a visualisation layer (separate project).

---

## Architecture

### Tier 1 — Logic Layer (Mission Graph Generation)

Graph grammar rules rewrite an initial Start→Goal edge into increasingly complex mission topologies:

| Rule | Effect |
|------|--------|
| `ApplyLockKeyRule` | Inserts a Catalyst→Seal pair on an existing edge |
| `ApplyBranchRule` | Replaces an edge with two parallel Catalyst→Seal branches converging at a Merge node |
| `ApplyCycleEdge` | Injects a CycleGate node on a back-edge, enforcing a Five-Element traversal condition |

**Five-Element state machine:**
- Generation chain: Metal → Water → Wood → Fire → Earth → Metal
- Overcoming chain: Metal overcomes Wood, Wood overcomes Earth, Earth overcomes Water, Water overcomes Fire, Fire overcomes Metal
- Player state is *transformed*, not consumed — enabling cyclic dependencies

**Dormans baseline:** `DormansEngine` implements the original consumable lock-key model (key element == lock element, state consumed on use) for direct empirical comparison.

### Tier 2 — Spatial Layer (Voxel Layout)

`SpatialLayoutEngine` assigns each logical node a unique 3-D voxel coordinate via BFS spiral expansion. `SpatialValidator` confirms physical connectivity between Start and Goal voxels.

---

## Project Structure

```
OneThroughtOneGrain/
├── Program.cs
├── Tier1/
│   ├── MissionGraphCore.cs       # Node/Edge types, ElementType enum, ElementRules
│   ├── GraphGrammarEngine.cs     # MissionGraph, GrammarRewriter (3 rules)
│   ├── GraphValidator.cs         # BFS state-space solvability checker
│   ├── GraphAnalyser.cs          # Structural metrics (branching factor, cycle count, etc.)
│   ├── DormansEngine.cs          # Dormans consumable model rewriter
│   ├── DormansValidator.cs       # BFS validator with inventory semantics
│   ├── HeadlessTester.cs         # Six-tier automated experiment pipeline
│   ├── DataExporter.cs           # CSV output (StreamWriter, row-by-row)
│   └── GraphTester.cs            # Interactive smoke tests
├── Tier2/
│   ├── VoxelCore.cs              # Vector3Int, VoxelGrid
│   ├── SpatialLayoutEngine.cs    # BFS spiral voxel placement
│   └── SpatialValidator.cs       # Physical path BFS on occupied voxels
├── analyse_results.py            # Statistical analysis (mean, std, Shannon entropy, peak zone)
├── generate_figures.py           # Publication-quality figure generation (matplotlib)
└── output/
    ├── pcg_results.csv           # Raw experiment data
    └── figures/                  # Generated PNG figures (300 dpi)
```

---

## Requirements

**C# engine:**
- .NET 10 SDK

**Python analysis scripts:**
- Python 3.9+
- `pandas`, `numpy`, `matplotlib`

```
pip install pandas numpy matplotlib
```

---

## Usage

### Interactive test (smoke test)

```bash
dotnet run
```

Runs Test A (linear, 5 iterations, seed=42) and Test B (branching, 15 iterations, seed=99), printing node count, solvability, branching factor, and spatial utilisation.

### Batch experiment (full pipeline)

```bash
dotnet run -- --headless output 1000
```

Runs all 79 experiment groups × 1000 seeds each, writing results to `output/pcg_results.csv`.

For a quick pre-run with 50 samples per group:

```bash
dotnet run -- --headless output 50
```

### Statistical analysis

```bash
python analyse_results.py
```

Prints per-group statistics across all six experiment tiers, including Shannon entropy and peak zone analysis.

### Figure generation

```bash
python generate_figures.py
```

Saves nine figures to `output/figures/`.

---

## Experiment Design

| Tier | Variable | Groups |
|------|----------|--------|
| Tier 1 | Rule-set comparison (LinearOnly / LinearAndBranch / DormansLinear / DormansAndBranch) | 24 |
| Tier 2 | Branch probability sensitivity at iters=15 (20% / 35% / 50%) | 5 |
| Tier 3 | Iteration-count sweep, 12 levels (1–30) | 24 |
| Tier 4 | CycleEdge impact at iters=15 and iters=30 | 4 |
| Tier 5 | Fine-grained iteration search, iters 18–25 | 8 |
| Tier 6 | CycleEdge crossover search, 7 iteration levels | 14 |
| **Total** | | **79 groups × 1000 runs = 79,000 generations** |

---

## CSV Schema

| Column | Type | Description |
|--------|------|-------------|
| Seed | int | RNG seed |
| Group | string | Experiment group label |
| RuleSet | string | Rule-set identifier |
| BranchProbability | float | Branch rule trigger probability |
| Iterations | int | Number of rewriting iterations |
| Solvable | 0/1 | Logical solvability (BFS state-space) |
| NodeCount | int | Total nodes in mission graph |
| EdgeCount | int | Total edges |
| BranchingFactor | float | Mean out-degree, Goal node excluded |
| CycleCount | int | Back-edge count (iterative DFS) |
| CriticalPathLength | int | BFS shortest path node count (−1 if unreachable) |
| SpatialUtilization | float | Occupied voxels / bounding-box volume |
| PhysicallySolvable | 0/1 | Voxel-level physical connectivity |
| PhysicalPathLength | int | BFS hop count on voxel grid |
