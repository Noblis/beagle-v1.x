# GPU-Resident BEAGLE (`gpu_resident_beagle`)

A **100% GPU-resident** pure-Glorious rewrite of BEAGLE where the entire evolutionary lifecycle — initial colony generation, fitness scoring, 101-bucket Pareto Front 0 reduction, microcosm sampling, 32-bucket layer counting, elite partner packing, Front 0 & layer reproduction (mutation + 30% in-place subtree crossover + 13-rule peephole pruning), and stagnation resets — lives permanently in double-buffered GPU VRAM (`buf_a ↔ buf_b`).

## Architecture Highlights
- **Zero `O(N)` CPU loops & zero full-colony PCIe transfers:** PCIe traffic drops from ~2.1 GB/gen (`5M` organisms) to ~2 KB–200 KB/gen (just the 512 experiments, 832 B Front 0 summary, 128 B layer histogram, and optional multi-GPU elite partner sync).
- **12 Embedded Pure-Glorious `#[gpu_kernel]` PTX Kernels** ([gpu.glorious](gpu.glorious)):
  1. `beagle_init_colony` — `O(L)` direct stack-balanced RPN colony builder in conflict-free striped shared memory (`(idx * 32 + tid) * 8`) with warp-uniform target lengths `1..=100`
  2. `beagle_eval_corr_res` & `beagle_eval_std_res` — VRAM-resident 8-deep register-TOS + 8-slot register-clipboard VM evaluators
  3. `beagle_reduce_front_p1` & `beagle_reduce_front_p2` — lock-free 101-bucket Front 0 + best + shortest near-perfect reduction
  4. `beagle_sample_meta` — microcosm (100) + partner candidate (4,096) gather
  5. `beagle_count_layers` — conflict-free 32-bucket Pareto layer histogram
  6. `beagle_pack_partners` — compact elite partner pool packer (0 B PCIe on 1 GPU; ~200 KB global merge across multi-GPU)
  7. `beagle_reproduce_front` — 1 GPU thread per Front 0 child (eliminates 55K-child Front 0 thread skew on 5M waves!) with warp-uniform crossover/mutation & mutation-rep counts
  8. `beagle_reproduce_layers` — parallel non-Front-0 mutation + zero-temp-buffer in-place subtree crossover + 13-rule peephole pruning
  9. `beagle_extract_scripts` & `beagle_inject_scripts` — tiny top-2 script download & 20-gen Hall-of-Fame VRAM injection
- **Native Multi-GPU (`Gpu=all`):** Splits the colony evenly across all detected CUDA GPUs (e.g., 2× RTX PRO 6000 Blackwells), launching init, scoring, reduction, layer counting, and reproduction simultaneously across GPUs while sharing global Front 0 + global elite crossover partners every generation.

## Verified RTX 3080 Benchmarks (vs 24-CPU + RTX 3080 `beagle_glorious`)

| Benchmark (Single RTX 3080, `Eq1`) | `beagle_glorious` (24 CPUs + GPU) | `gpu_resident_beagle` (100% GPU) | Speedup |
|---|---:|---:|---:|
| **1,000,000 initial colony build** | 6,303 ms | **50 ms** | **126× faster** |
| **2,000,000 initial colony build** | ~12,600 ms | **87 ms** | **145× faster** |
| **1M steady-state generation (Score + Evo)** | 164 ms/gen | **51–57 ms/gen** | **~3× faster** |
| **1M × 10 gens wall-clock (10.6M births)** | ~8.5 s | **1,018 ms** | **~8.3× faster** |
| **Eq44 Planck Law (`200K` × 5s)** | — | **194 gens, 39.0M births (10 ms init)** | — |

## Build & Run
```bash
# Build with glorious-build (release = -O3, native CPU, full LTO)
cd gpu_resident_beagle
glorious-build build --release

# Self-test
./target/bin/gpu-resident-beagle --test

# Run on all GPUs (e.g. 2x RTX PRO 6000 Blackwell) with 5M initial colony
./target/bin/gpu-resident-beagle RunFeynman=44 Gpu=all
./target/bin/gpu-resident-beagle RunFeynman=90 ColonySize=5000000 StopAfterMin=10 Gpu=all NoEscMenu
```
