# BEAGLE in Pure Glorious (`beagle_glorious`)

A ground-up, idiomatic pure-Glorious rewrite of Noblis's [BEAGLE](https://github.com/Noblis/beagle-v1.x) GPU Genetic Programming / Symbolic Regression engine — compiling host code and native CUDA PTX kernels directly from a single Glorious codebase with **zero C#, zero .NET runtime, zero ILGPU, and zero external PTX/CUDA toolchain (`nvcc`)**.

## Idiomatic Glorious Architecture

| Module | LOC | Highlights |
|---|---:|---|
| [vm/vm.glorious](vm/vm.glorious) | 343 | `Use<[0, *]>` GPU-native packed 8-byte `u64` bytecode `Cmd`, exact `f64` CPU VM, inline & LaTeX formula renderer |
| [genome/genome.glorious](genome/genome.glorious) | 544 | Algebraic `[1, 1] effect Rng`, O(1) pre-bucketed `OpTable`, O(L) 13-rule peephole optimizer, flat GPU-ready SoA `Colony`, 24-way `par_join` builder |
| [gpu/gpu.glorious](gpu/gpu.glorious) | 628 | `#[gpu_kernel] #[launch_bounds(512, 2)] #[smem(2048)] #[fast_math]` PTX kernels, cooperative smem bytecode cache, 2-tier 8-register TOS + `#[inline(never)]` `.local` fallback, packed fused warp-shuffle reductions, affine `Use<[0, 1]>` `GpuEvaluator` |
| [engine/engine.glorious](engine/engine.glorious) | 462 | Algebraic `effect Notify`, O(N) Pareto Front 0 + O(1)-lookup Microcosm Pareto Layer table, parallel reproduction, CPU `f64` linear regression & 128-point validation |
| [problems/problems.glorious](problems/problems.glorious) | 122 | Feynman `Eq1` & `Eq2`, `QuadraticEq`, `AreaOfCircle`, `Benchmark` |
| [beagle.glorious](beagle.glorious) | 85 | CLI entry point & VM self-test (`--test`) |
| **Total** | **2,184** | vs **11,211 LOC** C# (`Beagle/`) / **6,429 LOC** (`BeagleLib/`) — **5.1× smaller** |

## Head-to-Head Benchmark (NVIDIA RTX 3080 `sm_86` + 24-Thread CPU)

Exact solo benchmark on **Feynman Eq1 (`exp(-Theta^2 / 2) / sqrt(2*pi)`)**, `RunFeynman=1 StopAfterBirths=2000000`: **5,000,000 initial organisms × 512 experiments = 2.56 billion VM evaluations** (10,000,838 total organisms created).

| Metric | C# (.NET 10) + ILGPU | Pure Glorious (ThinLTO + Native PTX) | Pure Glorious (Direct x86-64 + PTX, Zero LLVM) | Speedup (ThinLTO vs C#) |
|---|---:|---:|---:|---:|
| **Cold Build Time** | `5.00 s` (`dotnet build -c Release`) | **`0.88 s`** (`--no-cache`) | **`0.45 s`** (`--no-cache`) | **5.70× faster** (`11.2×` x86) |
| **Init 5,000,000 Organisms** | `33.36 s` | **`12.39 s`** | — | **2.69× faster** |
| **Gen 1 GPU Scoring (2.56B VM runs)** | `4.01 s` | **`1.15 s`** (`1,154 ms`) | — | **3.48× faster** |
| **Gen 1 CPU Pareto + Reproduction** | `2.04 s` | **`0.40 s`** (`399 ms`) | — | **5.11× faster** |
| **Gen 1 Total** | `6.04 s` | **`1.55 s`** (`1,553 ms`) | — | **3.89× faster** |
| **Total Wall-Clock (`real`)** | `40.99 s` | **`14.57 s`** (`14,004 ms` internal) | — | **2.81× faster** |
| **Discovered Formula** | `sqrt(exp(-(Theta^2))) * 0.398942` | `(\sqrt{e^{(-(Theta^2))}} \cdot 0.398942)` (len 5) | exact | Exact match |
| **128-pt Validation (0.1% tol)** | `128 / 128` | **`128 / 128`** | **`128 / 128`** | 100% pass |

### Why Glorious Is Faster Than C# + ILGPU
1. **Zero GC & Zero Per-Gen Repacking:** Organisms live directly in a flat Structure-of-Arrays `Colony { starts: Vec<i32>, cmds: Vec<u64>, scores: Vec<i32> }` with 8-byte GPU-ready commands, DMA-uploaded straight to pre-allocated reusable VRAM buffers.
2. **Zero-`.local` 2-Tier GPU Register VM:** >99% of GP scripts run entirely in an 8-deep hardware register stack (`s0..s7`) + 4-slot register clipboard (`c0..c3`) with cooperative shared-memory bytecode caching (`#[launch_bounds(512, 2)] #[smem(2048)] #[fast_math]`); rare deeper scripts fall back uniformly to an `#[inline(never)]` `.local` device helper.
3. **Fused Warp-Shuffle Reductions:** Packed `(both_valid, both_invalid)` + `(sum_out, sum_tgt)` 3-way reductions cut shared-memory traffic and barrier synchronization in half, with overflow-safe `r = (sxy / sqrt(sxx)) / sqrt(syy)`.
4. **O(1) Pareto Layer Lookup & O(L) Peephole Simplifier:** Replaces O(200) per-organism microcosm scans and O(L²) peephole restarts with flat tables and linear backstepping.

## Building & Running

From the Glorious compiler repository root:

```sh
# Release ThinLTO + native CUDA PTX build (~0.88s cold)
GLORIOUS_LTO=1 glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-glo

# Or zero-LLVM direct x86-64 + native CUDA PTX build (~0.45s cold)
GLORIOUS_BACKEND=x86 glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-x86

# Self-test CPU VM + LaTeX renderer
./beagle-glo --test

# Full 5M-organism Feynman Eq1 benchmark
./beagle-glo RunFeynman=1 StopAfterBirths=2000000

# Other problems & options
./beagle-glo Circle ColonySize=50000 StopAfterBirths=500000 MaxGen=10
./beagle-glo Circle StdFit ColonySize=50000 StopAfterBirths=500000 MaxGen=10
./beagle-glo Quadratic ColonySize=100000 StopAfterBirths=1500000 MaxGen=20
./beagle-glo RunFeynman=2 ColonySize=200000 StopAfterBirths=2000000 MaxGen=15
```
