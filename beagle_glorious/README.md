# BEAGLE in Pure Glorious (`beagle_glorious`)

A ground-up, idiomatic pure-Glorious rewrite of Noblis's [BEAGLE](https://github.com/Noblis/beagle-v1.x) GPU Genetic Programming / Symbolic Regression engine — compiling host code and native CUDA PTX kernels directly from a single Glorious codebase with **zero C#, zero .NET runtime, zero ILGPU, and zero external PTX/CUDA toolchain (`nvcc`)**.

## Idiomatic Glorious Architecture

| Module | LOC | Highlights |
|---|---:|---|
| [vm.glorious](vm.glorious) | 343 | `Use<[0, *]>` GPU-native packed 8-byte `u64` bytecode `Cmd`, exact `f64` CPU VM, inline & LaTeX formula renderer |
| [genome.glorious](genome.glorious) | 544 | Algebraic `[1, 1] effect Rng`, O(1) pre-bucketed `OpTable`, O(L) 13-rule peephole optimizer, flat GPU-ready SoA `Colony`, 24-way `par_join` builder |
| [gpu.glorious](gpu.glorious) | 780 | `#[gpu_kernel] #[launch_bounds(512, 2)] #[smem(2048)] #[fast_math]` PTX kernels using `std::num::FastF32` operators, cooperative smem bytecode cache, 2-tier 8-register TOS + `#[inline(never)]` `.local` fallback, packed fused warp-shuffle reductions, affine `Use<[0, 1]>` multi-GPU `GpuPool` (`Gpu=0,1` / `Gpu=all`) |
| [engine.glorious](engine.glorious) | 934 | Algebraic `effect Notify`, O(N) Pareto Front 0 + O(1)-lookup Microcosm Pareto Layer table, parallel reproduction, CPU `f64` linear regression & 128-point validation |
| [problems.glorious](problems.glorious) | 104 | Complete AI Feynman 100 (`Eq1`–`Eq100` in [problems/feynman100.glorious](problems/feynman100.glorious)), `QuadraticEq`, `AreaOfCircle`, `Benchmark` |
| [tui.glorious](tui.glorious) | 220 | Zero-flicker ANSI live dashboard, affine `Use<[0, 1]>` `TermGuard` (`termios` + non-blocking `poll`), interactive `[ESC]` pause menu (`[Q]uit`, `Resu[M]e`, `[D]isplay`, `[V]erify`, `[H]OF`, `[R]eset`, `[S]ave`/`[L]oad` binary colony snapshots) |
| [beagle.glorious](beagle.glorious) | 178 | CLI entry point (`RunFeynman=1..100`, `StopAfterMin/Sec/Births`, `ResetAfterBirths`, `Gpu=all\|0,1` default `all`, `NoEarlyStop`, `SaveLog`/`LogDir`, `NoEscMenu`, `Tui`, `Seed`) & exact `--test` |
| [feynman100_suite.glorious](feynman100_suite.glorious) | 345 | Pure-Glorious `feynman100` `[[bin]]` port of Noblis `RunFullFeynman100Suite`: 4-tier `Easy (1m) -> Medium (4m) -> Hard (10m) -> VeryHard (30m)` ladder, all-GPU default, C#-faithful stop/verify & `AppOutput/` -> `FeynmanAppOutput_<ts>/` logging |

## Key v4 Upgrades (Zero-Saturation GPU + Fast Deep-Script VM + Exact Noblis Engine)
1. **Zero-Saturation Orthogonal-Residual GPU Correlation (`gpu.glorious`):** Computes $u = 1 - r^2 = \sum (dy_i - \frac{s_{xy}}{s_{xx}} dx_i)^2 / s_{yy}$ via hardware `fma.rn.f32` and subtracts the exact integer deficit $512{,}000{,}000 - \text{round}(512{,}000{,}000 \cdot u(4 - u(6 - u(4 - u))))$ — full FP32 speed with single-integer resolution down to $1 - r^2 \sim 10^{-10}$ (zero `f32` saturation near `512,000,000`).
2. **Zero-`.local` 8-Slot Packed Register Clipboard VM (`gpu.glorious`):** Keeps deep `len 76–100` organisms with up to 8 live `COPY/PASTE` slots 100% in hardware registers + shared-memory bytecode (~5× faster GPU on deep scripts, `<1s` for 5M organisms on RTX 3080).
3. **O(L) Constant Folding + Ping-Pong Reusable Colony Arena (`vm.glorious`, `genome.glorious`, `engine.glorious`):** Collapses finite constant sub-trees at birth time and reuses `Colony` / `scores` buffers across generations with zero memory leak over 10,000+ generations.
4. **Exact Noblis Long-Run NSGA-II Engine (`engine.glorious`):** 1-leader-per-length Pareto Front 0 (`decay = 1.5`, `MICROCOSM_SIZE = 100`), 4,096-sample Monte-Carlo crossover pool (Front 0 + Layers 0..3), CPU `f64` running-average Top-16 Hall of Fame, fresh 4,096-point Adaptive Learning, and optional stagnation colony reset (`ResetAfterBirths`).

## AI Feynman 100 & Hard-Equation Results (RTX 3080)
- **All 100 AI Feynman Equations (`StopAfterSec=45`, 1 pass each):** **`85 / 100 VERIFIED`** (`128/128` at 0.1% tol) in 38m 11s (median `14.8s`, see [feynman100_glorious.tsv](feynman100_glorious.tsv)). On `Eq1`–`Eq61` head-to-head under the same ~45s cap: **Glorious `50/61 (82.0%)`** vs **C# + ILGPU `27/61 (44.3%)`** (`23` Glorious-only, `0` C#-only).
- **Hard 10-Minute Benchmark (`Eq44` Planck's Radiation Law & `Eq90` Fermi's Golden Rule — 40 independent seeds × 10m across two 20-run sweeps):** **`11 / 40 (27.5%)` exact `128/128` verifications** within 10 minutes each (`StopAfterMin=10`, **93.0 billion total births** evaluated on RTX 3080; bit-for-bit determinism verified across 4,492 gens / 1.69B births / 24 CPU threads + GPU on `Eq90 seed=9071271`):
  - **Fresh Sweep 2 (`run=11..20`, 20 brand-new seeds, see [eq44_eq90_v4_10x10m_fresh.tsv](eq44_eq90_v4_10x10m_fresh.tsv)):** **`6 / 20 (30.0%) VERIFIED`**:
    - **`Eq44` (Planck's Radiation Law):** **`3 / 10 (30.0%) VERIFIED`** in **`2m 16.4s`** (`1,568` gens, `564M` births — fastest solve), **`5m 26.4s`** (`3,681` gens, `1.29B` births, **`512,000,000 / 512,000,000` exact analytical Planck's Law** `((w/c)^2 * (k*T)/(exp(w*h/(k*T)) - (-1.762448/-1.762448))) * (w*h/(k*T)) * 0.101321`), and **`5m 27.9s`** (`3,926` gens, `1.37B` births, `511,999,996 / 512M`); median **`109.5 / 128`**, peak **`7,784` gens** / **`2.87B` births** in 10m.
    - **`Eq90` (Fermi's Golden Rule):** **`3 / 10 (30.0%) VERIFIED`** in **`4m 38.1s`** (`3,200` gens, `1.15B` births — fastest Eq90 solve), **`6m 58.0s`** (`5,281` gens, `2.10B` births, `511,999,996 / 512M`), and **`9m 30.1s`** (`6,835` gens, `2.72B` births, 1 reset); median **`112.5 / 128`**, peak **`7,432` gens** / **`2.84B` births** in 10m.
  - **Sweep 1 (`run=01..10`, see [eq44_eq90_v4_10x10m.tsv](eq44_eq90_v4_10x10m.tsv)):** **`5 / 20 (25.0%) VERIFIED`** (`Eq44`: **`2 / 10`** in `4m 31.9s` and `7m 11.8s`, median `118 / 128`; `Eq90`: **`3 / 10`** in `4m 43.0s` at `511,999,999 / 512M`, `6m 36.9s`, and `6m 38.7s`, median `111 / 128`).
  - **Combined 40-Seed Totals (`run=01..20`):** **`Eq44` `5 / 20 (25.0%)`** (median `111.5 / 128`, solve range `2m 16s – 7m 12s`) and **`Eq90` `6 / 20 (30.0%)`** (median `111.5 / 128`, solve range `4m 38s – 9m 30s`).

## Head-to-Head Benchmark (NVIDIA RTX 3080 `sm_86` + 24-Thread CPU)

Exact solo benchmark on **BEAGLE v4** (full Noblis length-100 initial organism distribution — **5,000,000 deep organisms**, `243.3M` commands × 512 experiments = **2.56 billion VM evaluations per generation**) built with the unified Shared-SSA → LLVM 22 bitcode Glorious compiler (`GLORIOUS_LTO=full GLORIOUS_OPT=3 GLORIOUS_CPU=native`, `.text = 606 KB`):

| Metric | C# (.NET 10) + ILGPU | Pure Glorious v4 (Full-LTO + Native PTX) | Pure Glorious v4 (Direct x86-64 + PTX, Zero LLVM) | Speedup (Glorious vs C#) |
|---|---:|---:|---:|---:|
| **Cold Build Time (`--no-cache`)** | `5.00 s` (`dotnet build -c Release`) | **`4.18 s`** Full-LTO (`2.74 s` ThinLTO / `2.41 s` `-O2`) | **`0.41 s`** (`.text = 1,101 KB`) | **12.3× faster** (x86) / **1.82×** (ThinLTO) |
| **Init 5,000,000 Deep Organisms** *(len 1–100 + const-folding)* | `33.36 s` | **`31.11 s`** (`243.3M` cmds folded at birth) | — | **1.07× faster** |
| **Gen 1 GPU Scoring (2.56B VM runs)** | `4.01 s` | **`0.89–0.90 s`** (`893 ms` Eq44 / `897 ms` Eq1) | — | **4.47–4.49× faster** |
| **Gen 1 CPU Pareto + 5M Repro (`Eq44`, `9.88M` births)** | `2.04 s` | **`0.97 s`** (`968 ms`; `4 ms` on `Eq1` Gen-1 early-stop) | — | **2.11× faster** |
| **Gen 1 Total (GPU + full 5M Pareto + 5M Repro)** | `6.04 s` | **`1.86 s`** (`1,861 ms`; **`0.90 s`** on `Eq1` early-stop) | — | **3.25× faster** (**`6.70×`** on `Eq1`) |
| **Total Wall-Clock (`Eq1`, `128/128 VERIFIED` Gen 1)** | `40.99 s` | **`32.46 s`** (`32,146 ms` internal) | — | **1.26× faster** |
| **128-pt Validation (0.1% tol, `--test` & `Eq1`)** | `128 / 128` | **`128 / 128`** | **`128 / 128`** | 100% pass |

> **Note on v4 vs earlier v2 timings:** BEAGLE v4 matches Noblis's full length-100 initial organism distribution (`243.3M` commands across 5M organisms + birth-time O(L) constant folding + all 100 AI Feynman equations in [problems/feynman100.glorious](problems/feynman100.glorious)), making 5M initialization and full 5M reproduction heavier than earlier short-script prototypes while cutting 2.56B-run GPU scoring down to **`0.89–0.90 s` (`4.47–4.49×` faster than C# + ILGPU)** and cold zero-LLVM x86-64 + PTX builds to **`0.41 s` (`12.3×` faster than `dotnet build -c Release`)**.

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
5. **Unified Shared-SSA → LLVM 22 Bitcode, Niche Optimization & Zero-Copy Higher-Order Inlining:** Host code lowers through Glorious's shared SSA optimizer (`stage2::ssa::full` → `stage2::native::ssa_bc`) with Rust-style niche optimization (`Option<&T>`, `Option<NonZero>`, `Option<bool>`, tagged enums), lazy deferred closures, higher-order `when` inlining, and content-hashed `linkonce_odr` statics — shrinking BEAGLE's Full-LTO binary to **`606 KB` `.text`** (`-8.9%` vs direct LLVM emission), running 5M-organism Gen-1 CPU best-scan + HOF + validation in **`4 ms`**, and delivering **`893–897 ms`** 2.56B-run GPU scoring (`0.41 s` cold direct x86-64 + PTX build).

## Building & Running

### With `glorious-build` (Recommended — Full LTO + `-O3` + `-march=native` configured in [Glorious.toml](Glorious.toml))

```sh
cd beagle_glorious

# Build BOTH binaries (`target/bin/beagle` & `target/bin/feynman100`) with Full LTO + -O3 + -march=native + native CUDA PTX
glorious-build build --release

# Self-test CPU VM + LaTeX renderer
glorious-build run --release -- --test

# Run a single equation (defaults to using all available CUDA GPUs; live ANSI TUI + [ESC] pause menu)
glorious-build run --release -- RunFeynman=44 StopAfterMin=10
glorious-build run --release -- RunFeynman=44 StopAfterMin=10 Gpu=0,1 SaveLog

# Run the full C#-faithful Feynman 100 4-tier suite (Easy 1m -> Medium 4m -> Hard 10m -> VeryHard 30m, all GPUs, AppOutput/ -> FeynmanAppOutput_<ts>/)
glorious-build run --release --bin feynman100
glorious-build run --release --bin feynman100 -- Eq=44,90 Hard=44,90 Gpu=all
glorious-build run --release --bin feynman100 -- Eq=1..10 EarlyStop NoEscMenu
```

### Or directly with `glorious2`

From the Glorious compiler repository root:

```sh
# Maximum-speed Release build (Full LTO + -O3 + -march=native + native CUDA PTX, ~4.18s cold)
GLORIOUS_LTO=full GLORIOUS_OPT=3 GLORIOUS_CPU=native glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-glo

# Fast Release ThinLTO + native CUDA PTX build (~2.74s cold)
GLORIOUS_LTO=1 glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-glo

# Or zero-LLVM direct x86-64 + native CUDA PTX build (~0.41s cold)
GLORIOUS_BACKEND=x86 glorious2 native /path/to/beagle-glorious/beagle_glorious/beagle.glorious -o beagle-x86

# Self-test CPU VM + LaTeX renderer
./beagle-glo --test

# Full 5M-organism Feynman Eq1 benchmark (interactive ANSI TUI on TTY; add NoEscMenu for batch logs)
./beagle-glo RunFeynman=1 StopAfterBirths=2000000
./beagle-glo RunFeynman=44 StopAfterMin=10 Gpu=0,1
./beagle-glo RunFeynman=44 StopAfterMin=10 Gpu=all NoEscMenu

# Other problems & options
./beagle-glo Circle ColonySize=50000 StopAfterBirths=500000 MaxGen=10
./beagle-glo Circle StdFit ColonySize=50000 StopAfterBirths=500000 MaxGen=10
./beagle-glo Quadratic ColonySize=100000 StopAfterBirths=1500000 MaxGen=20
./beagle-glo RunFeynman=2 ColonySize=200000 StopAfterBirths=2000000 MaxGen=15
```
