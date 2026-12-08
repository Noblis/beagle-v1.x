# BEAGLE in Pure Glorious (`beagle_glorious`)

A ground-up, idiomatic pure-Glorious rewrite of Noblis's [BEAGLE](https://github.com/Noblis/beagle-v1.x) GPU Genetic Programming / Symbolic Regression engine — compiling host code and native CUDA PTX kernels directly from a single Glorious codebase with **zero C#, zero .NET runtime, zero ILGPU, and zero external PTX/CUDA toolchain (`nvcc`)**.

## Idiomatic Glorious Architecture

| Module | LOC | Highlights |
|---|---:|---|
| [vm/vm.glorious](vm/vm.glorious) | 343 | `Use<[0, *]>` GPU-native packed 8-byte `u64` bytecode `Cmd`, exact `f64` CPU VM, inline & LaTeX formula renderer |
| [genome/genome.glorious](genome/genome.glorious) | 544 | Algebraic `[1, 1] effect Rng`, O(1) pre-bucketed `OpTable`, O(L) 13-rule peephole optimizer, flat GPU-ready SoA `Colony`, 24-way `par_join` builder |
| [gpu/gpu.glorious](gpu/gpu.glorious) | 628 | `#[gpu_kernel] #[launch_bounds(512, 2)] #[smem(2048)] #[fast_math]` PTX kernels, cooperative smem bytecode cache, 2-tier 8-register TOS + `#[inline(never)]` `.local` fallback, packed fused warp-shuffle reductions, affine `Use<[0, 1]>` `GpuEvaluator` |
| [engine/engine.glorious](engine/engine.glorious) | 462 | Algebraic `effect Notify`, O(N) Pareto Front 0 + O(1)-lookup Microcosm Pareto Layer table, parallel reproduction, CPU `f64` linear regression & 128-point validation |
| [problems/problems.glorious](problems/problems.glorious) | 104 | Complete AI Feynman 100 (`Eq1`–`Eq100` in [feynman100.glorious](problems/feynman100/feynman100.glorious)), `QuadraticEq`, `AreaOfCircle`, `Benchmark` |
| [beagle.glorious](beagle.glorious) | 128 | CLI entry point (`RunFeynman=1..100`, `StopAfterMin/Sec/Births`, `ResetAfterBirths`, `LogEverySec`, `Seed`) & exact `Eq1`/`Eq44`/`Eq90` `128/128` self-test (`--test`) |

## Key v4 Upgrades (Zero-Saturation GPU + Fast Deep-Script VM + Exact Noblis Engine)
1. **Zero-Saturation Orthogonal-Residual GPU Correlation (`gpu.glorious`):** Computes $u = 1 - r^2 = \sum (dy_i - \frac{s_{xy}}{s_{xx}} dx_i)^2 / s_{yy}$ via hardware `fma.rn.f32` and subtracts the exact integer deficit $512{,}000{,}000 - \text{round}(512{,}000{,}000 \cdot u(4 - u(6 - u(4 - u))))$ — full FP32 speed with single-integer resolution down to $1 - r^2 \sim 10^{-10}$ (zero `f32` saturation near `512,000,000`).
2. **Zero-`.local` 8-Slot Packed Register Clipboard VM (`gpu.glorious`):** Keeps deep `len 76–100` organisms with up to 8 live `COPY/PASTE` slots 100% in hardware registers + shared-memory bytecode (~5× faster GPU on deep scripts, `<1s` for 5M organisms on RTX 3080).
3. **O(L) Constant Folding + Ping-Pong Reusable Colony Arena (`vm.glorious`, `genome.glorious`, `engine.glorious`):** Collapses finite constant sub-trees at birth time and reuses `Colony` / `scores` buffers across generations with zero memory leak over 10,000+ generations.
4. **Exact Noblis Long-Run NSGA-II Engine (`engine.glorious`):** 1-leader-per-length Pareto Front 0 (`decay = 1.5`, `MICROCOSM_SIZE = 100`), 4,096-sample Monte-Carlo crossover pool (Front 0 + Layers 0..3), CPU `f64` running-average Top-16 Hall of Fame, fresh 4,096-point Adaptive Learning, and optional stagnation colony reset (`ResetAfterBirths`).

## AI Feynman 100 & Hard-Equation Results (RTX 3080)
- **All 100 AI Feynman Equations (`StopAfterSec=45`, 1 pass each):** **`85 / 100 VERIFIED`** (`128/128` at 0.1% tol) in 38m 11s (median `14.8s`, see [feynman100_glorious.tsv](feynman100_glorious.tsv)). On `Eq1`–`Eq61` head-to-head under the same ~45s cap: **Glorious `50/61 (82.0%)`** vs **C# + ILGPU `27/61 (44.3%)`** (`23` Glorious-only, `0` C#-only).
- **Hard 10-Minute Benchmark (`Eq44` Planck's Radiation Law & `Eq90` Fermi's Golden Rule, v4):**
  - **`Eq90`:** `VERIFIED 128/128` in **`4m 42.8s`** (`3,542` gens, `1.25B` births, score `511,999,999 / 512,000,000`).
  - **`Eq44`:** `VERIFIED 128/128` in **`4m 31.9s`** (`3,566` gens, `1.26B` births, score `511,999,984 / 512,000,000`) and **`7m 11.5s`** (`4,241` gens, `1.55B` births).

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

#### 1. Engine & Data-Layout Architecture (BEAGLE v4)
1. **Zero GC & Zero Per-Gen Repacking:** Organisms live directly in a flat Structure-of-Arrays `Colony { starts: Vec<i32>, cmds: Vec<u64>, scores: Vec<i32> }` with 8-byte GPU-ready commands, DMA-uploaded straight to pre-allocated reusable VRAM buffers and recycled across generations via ping-pong arenas (0.0 MB/gen leak over 10,000+ generations).
2. **Zero-`.local` 2-Tier GPU Register VM:** >99% of GP scripts (including deep `len 76–100` organisms) run entirely in an 8-deep hardware register stack (`s0..s7`) + 8-slot packed register clipboard (`c0_k..c7_k` / `c0_v..c7_v`) with cooperative shared-memory bytecode caching (`__glo_smem`); rare deeper scripts fall back uniformly to an `#[inline(never)]` `.local` device helper.
3. **Zero-Saturation Fused Warp-Shuffle Correlation:** Packed `(both_valid, both_invalid)` + `(sum_out, sum_tgt)` warp-shuffle reductions halve shared-memory traffic and barrier syncs, followed by an orthogonal-residual Phase 3 pass ($u = 1 - r^2 = \sum(dy_i - \frac{s_{xy}}{s_{xx}} dx_i)^2 / s_{yy}$ via hardware `fma.rn.f32`) that preserves single-integer resolution down to $1 - r^2 \sim 10^{-10}$ at full FP32 speed.
4. **O(1) Pareto Layer Lookup & O(L) Constant-Folding Simplifier:** Replaces O(200) per-organism microcosm scans and O(L²) peephole restarts with flat tables, linear backstepping, and birth-time constant folding.

#### 2. Glorious Compiler & Zero-LLVM PTX Backend Optimizations
Beyond data layout, the Glorious Stage 2 compiler itself generates tighter host and GPU machine code with **zero semantic change**:
1. **Hardware Jump-Table Dispatch (`brx.idx` / `brx.idx.uni`):** The SSA optimizer automatically folds dense `if (op == 0) ... else if (op == 1) ...` opcode chains (like BEAGLE's 26-opcode VM loop) into `STerm::Switch`, and `stage2::cuda` emits PTX **`brx.idx`** (and warp-uniform **`brx.idx.uni`**) jump tables — replacing up to 26 sequential `setp` + `bra` checks with a **1-cycle O(1) indirect dispatch** (`967 ms → 870 ms`, `-10%` on 5M-organism Gen 1 = **4.61× faster than C# + ILGPU's `4.01 s`**).
2. **SSA Bitcast Constant Folding & Native PTX Float Literals (`0f` / `0d`):** Bitcasts of integer constants to `f32`/`f64` fold in SSA into `ConstF32`/`ConstF64`, enabling hardware FMA fusion (`fadd`/`fsub` + `fmul` → `fma.rn.f32`) and direct `0fXXXXXXXX` immediates inside `fma`, `add`, `mul`, `setp`, and `selp` (eliminating extra register moves and register pressure).
3. **Direct GPU Addressing & Cache Hints:** Global index loads fuse 32-bit `ZExt` + shift + pointer add into single-instruction **`mad.wide.u32`**; constant shared/global offsets fold into `[__glo_smem+K]` / `[%rdPtr+K]`; read-only buffers (inferred automatically from `&T`/`Ptr<T>` or `#[readonly(...)]`) emit `.param .u64 .ptr .global` + **`ld.global.nc`**; and `#[inline(never)]` emits `.pragma "noinline";` so the cold `.local` fallback VM never bloats the hot kernel's register count.
4. **Surgical Fast Math & Full-LTO Native CPU Codegen:** Type-level `std::num::{FastF32, FastF64}` and `.ftz` flush subnormals without touching strict IEEE-754 reductions; on the host CPU, `GLORIOUS_LTO=full GLORIOUS_OPT=3 GLORIOUS_CPU=native` runs monolithic whole-program LLVM LTO (`-flto=full -Wl,--lto-O3 -march=native`) unlocking AVX2, hardware FMA, BMI2, and automatic `&T`/`&mut T` `noalias readonly` vectorization.

## Building & Running

From the Glorious compiler repository root:

```sh
# Maximum-speed Release build (Full LTO + -O3 + -march=native + native CUDA PTX)
GLORIOUS_LTO=full GLORIOUS_OPT=3 GLORIOUS_CPU=native glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-glo

# Fast Release ThinLTO + native CUDA PTX build (~0.88s cold)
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
