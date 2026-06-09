import pandas as pd
import numpy as np

df = pd.read_csv('output/pcg_results.csv')

def fmt(g, col):
    is_pct = col in ('Solvable', 'PhysicallySolvable')
    scale  = 100.0 if is_pct else 1.0
    fmt_s  = '.1f' if is_pct else ('.3f' if col in ('BranchingFactor', 'SpatialUtilization') else '.1f')
    unit   = '%' if is_pct else ''
    mean   = g[col].mean() * scale
    std    = g[col].std()  * scale
    return f"{mean:{fmt_s}}{unit} ± {std:{fmt_s}}{unit}"

def print_table(sub, cols):
    header = '  ' + '  '.join(f"{c:>14}" for c in cols)
    print(f"\n  {'Iters':>5}  {'n':>5}" + header)
    for iters in sorted(sub['Iterations'].unique()):
        g = sub[sub['Iterations'] == iters]
        row = '  '.join(f"{fmt(g, c):>14}" for c in cols)
        print(f"  {iters:5d}  {len(g):5d}  {row}")

MAIN_COLS = ['Solvable', 'NodeCount', 'BranchingFactor', 'CriticalPathLength', 'SpatialUtilization']


print("\n===== TIER 1: Rule-Set Comparison =====")
tier1 = df[df['Group'].str.match(r'^(Lin|LB35|DorB35|DorL)_')]

for ruleset in ['LinearOnly', 'LinearAndBranch', 'DormansAndBranch', 'DormansLinear']:
    sub = tier1[tier1['RuleSet'] == ruleset].sort_values('Iterations')
    if sub.empty:
        continue
    print(f"\n  RuleSet: {ruleset}")
    print_table(sub, MAIN_COLS)


print("\n\n===== TIER 2: Branch-Probability Sensitivity (iters=15) =====")

LB_SENS = [
    (0.20, 'Sens_P20_i15'),
    (0.35, 'LB35_i15'),
    (0.50, 'Sens_P50_i15'),
]
DOR_SENS = [
    (0.20, 'DorB_Sens_P20_i15'),
    (0.35, 'DorB_Sens_P35_i15'),
    (0.50, 'DorB_Sens_P50_i15'),
]

SENS_COLS = ['Solvable', 'NodeCount', 'BranchingFactor', 'CriticalPathLength', 'CycleCount']

def print_sens(label, pairs):
    print(f"\n  {label}")
    header = '  '.join(f"{c:>14}" for c in SENS_COLS)
    print(f"  {'P':>6}  {'n':>5}  {header}")
    for prob, group_name in pairs:
        g = df[df['Group'] == group_name]
        if g.empty:
            print(f"  {prob:.0%}  {'N/A':>5}  (no data — group '{group_name}' missing)")
            continue
        row = '  '.join(f"{fmt(g, c):>14}" for c in SENS_COLS)
        print(f"  {prob:.0%}  {len(g):5d}  {row}")

print_sens("LinearAndBranch", LB_SENS)
print_sens("DormansAndBranch", DOR_SENS)


print("\n\n===== TIER 3: Iteration-Count Impact (35%) =====")

tier3_lb  = df[df['Group'].str.startswith('Iter3_')].sort_values('Iterations')
tier3_dor = df[df['Group'].str.startswith('DorB3_')].sort_values('Iterations')

print("\n  LinearAndBranch 35%:")
print_table(tier3_lb, MAIN_COLS)

print("\n  DormansAndBranch 35%:")
print_table(tier3_dor, MAIN_COLS)


print("\n\n===== TIER 4: Cycle-Edge Impact (LinearAndBranch 35%) =====")

CYCLE_GROUPS = [
    ('NoCycle_i15',   'No CycleEdge, iters=15'),
    ('WithCycle_i15', 'With CycleEdge 20%, iters=15'),
    ('NoCycle_i30',   'No CycleEdge, iters=30'),
    ('WithCycle_i30', 'With CycleEdge 20%, iters=30'),
]
CYCLE_COLS = ['Solvable', 'NodeCount', 'BranchingFactor', 'CycleCount', 'CriticalPathLength']

print()
header = '  '.join(f"{c:>14}" for c in CYCLE_COLS)
print(f"  {'Group':<20}  {'n':>5}  {header}")
for group_name, desc in CYCLE_GROUPS:
    g = df[df['Group'] == group_name]
    if g.empty:
        print(f"  {group_name:<20}  {'N/A':>5}  (no data)")
        continue
    row = '  '.join(f"{fmt(g, c):>14}" for c in CYCLE_COLS)
    print(f"  {group_name:<20}  {len(g):5d}  {row}")


print("\n\n===== Physical Connectivity (all groups) =====")
phys = df.groupby('Group')[['PhysicallySolvable', 'PhysicalPathLength']].mean()
phys['PhysicallySolvable'] *= 100
print(phys.to_string(float_format=lambda x: f"{x:.2f}"))


def calculate_entropy(series, bins=10):
    series = series.dropna()
    if len(series) == 0:
        return float('nan')
    counts, _ = np.histogram(series, bins=bins)
    p = counts / counts.sum()
    p = p[p > 0]
    result = float(-np.sum(p * np.log2(p)))
    return 0.0 if result == 0.0 else result

ENTROPY_COLS  = ['NodeCount', 'BranchingFactor', 'CriticalPathLength', 'SpatialUtilization']
ENTROPY_BINS  = 10
ENTROPY_HEADS = ['NodeH', 'BranchH', 'CritH', 'SpatH']

entropy_rows = []
for group_name, g in df.groupby('Group'):
    first = g.iloc[0]
    Hs = [calculate_entropy(g[c], ENTROPY_BINS) for c in ENTROPY_COLS]
    avg_H = float(np.nanmean(Hs))
    entropy_rows.append({
        'Group':            group_name,
        'RuleSet':          first['RuleSet'],
        'BranchProbability':first['BranchProbability'],
        'Iterations':       first['Iterations'],
        **dict(zip(ENTROPY_HEADS, Hs)),
        'AvgH':             avg_H,
    })

edf = pd.DataFrame(entropy_rows).sort_values(['RuleSet', 'BranchProbability', 'Iterations'])

print("\n\n===== Shannon Entropy Analysis =====")
hdr = f"  {'Group':<20}  {'RuleSet':<26}  {'NodeH':>6}  {'BranchH':>7}  {'CritH':>6}  {'SpatH':>6}  {'AvgH':>6}"
print(hdr)
print('  ' + '-' * (len(hdr) - 2))
for _, row in edf.iterrows():
    print(f"  {row['Group']:<20}  {row['RuleSet']:<26}  "
          f"{row['NodeH']:6.3f}  {row['BranchH']:7.3f}  "
          f"{row['CritH']:6.3f}  {row['SpatH']:6.3f}  {row['AvgH']:6.3f}")

print("\n\n===== Entropy Summary by RuleSet (iters=15, Tier-1 groups) =====")

SUMMARY_RULESETS = [
    ('DormansLinear',    'DorL_i15'),
    ('DormansAndBranch', 'DorB35_i15'),
    ('LinearOnly',       'Lin_i15'),
    ('LinearAndBranch',  'LB35_i15'),
]

print(f"\n  {'RuleSet':<26}  {'NodeH':>6}  {'BranchH':>7}  {'CritH':>6}  {'SpatH':>6}  {'AvgH':>6}")
print('  ' + '-' * 68)
for ruleset_label, group_name in SUMMARY_RULESETS:
    row = edf[edf['Group'] == group_name]
    if row.empty:
        print(f"  {ruleset_label:<26}  (no data — '{group_name}' missing)")
        continue
    r = row.iloc[0]
    print(f"  {ruleset_label:<26}  "
          f"{r['NodeH']:6.3f}  {r['BranchH']:7.3f}  "
          f"{r['CritH']:6.3f}  {r['SpatH']:6.3f}  {r['AvgH']:6.3f}")


def peak_zone_analysis(rule_set_name, group_prefix):
    sub = df[df['Group'].str.startswith(group_prefix)].copy()
    if sub.empty:
        return None, None

    rows = []
    for iters in sorted(sub['Iterations'].unique()):
        g = sub[sub['Iterations'] == iters]
        rows.append({
            'Iterations':    int(iters),
            'n':             len(g),
            'Solvable_mean': g['Solvable'].mean() * 100,
            'Solvable_std':  g['Solvable'].std()  * 100,
            'Branch_std':    g['BranchingFactor'].std(),
        })

    stats = pd.DataFrame(rows)

    print(f"\n  {rule_set_name} (group prefix '{group_prefix}*')")
    print(f"  {'Iters':>5}  {'n':>5}  {'Solvable%':>12}  {'Solvable±':>10}  {'Branch±':>9}")
    for _, r in stats.iterrows():
        print(f"  {int(r['Iterations']):5d}  {int(r['n']):5d}  "
              f"{r['Solvable_mean']:10.1f}%  "
              f"{r['Solvable_std']:9.1f}%  "
              f"{r['Branch_std']:9.4f}")

    candidates = stats[(stats['Solvable_mean'] >= 25.0) & (stats['Solvable_mean'] <= 50.0)]
    if candidates.empty:
        return stats, None

    best = (candidates
            .sort_values(['Solvable_std', 'Branch_std'])
            .iloc[0])
    return stats, best


print("\n\n===== Peak Zone Analysis =====")

_, lb_best  = peak_zone_analysis('LinearAndBranch',  'Iter3_')
_, dor_best = peak_zone_analysis('DormansAndBranch', 'DorB3_')

print("\n  ── Stability Summary ──")
for label, best in [('LinearAndBranch ', lb_best),
                    ('DormansAndBranch', dor_best)]:
    if best is None:
        print(f"  {label}: no parameter combination in [25%, 50%] range")
    else:
        print(f"  {label} The most stable range: "
              f"iters={int(best['Iterations'])}, "
              f"Solvable={best['Solvable_mean']:.1f}% ± {best['Solvable_std']:.1f}%, "
              f"BranchFactor_std={best['Branch_std']:.4f}")


print("\n\n===== TIER 5: Fine-Grained Iteration Search (LB 35%, iters 18–25) =====")

tier5 = df[df['Group'].str.startswith('Fine_')].sort_values('Iterations')

FINE_COLS = ['Solvable', 'BranchingFactor', 'CriticalPathLength', 'SpatialUtilization']

print(f"\n  {'Iters':>5}  {'n':>5}", end='')
for c in FINE_COLS:
    print(f"  {c:>18}", end='')
print()

for iters in sorted(tier5['Iterations'].unique()):
    g = tier5[tier5['Iterations'] == iters]
    print(f"  {int(iters):5d}  {len(g):5d}", end='')
    for c in FINE_COLS:
        print(f"  {fmt(g, c):>18}", end='')
    print()


print("\n\n===== TIER 6: CycleEdge Crossover Analysis =====")

tier6_iters = [15, 18, 20, 22, 25, 28, 30]

CROSS_COLS = ['Solvable', 'BranchingFactor', 'CycleCount', 'CriticalPathLength']

print(f"\n  {'Iters':>5}  {'n':>5}  {'Type':<12}", end='')
for c in CROSS_COLS:
    print(f"  {c:>18}", end='')
print(f"  {'Solvable Diff':>14}")

prev_nc_solv = {}
for iters in tier6_iters:
    for prefix, label in [('T6NC', 'NoCycle'), ('T6WC', 'WithCycle')]:
        gname = f"{prefix}_i{iters}"
        g = df[df['Group'] == gname]
        if g.empty:
            print(f"  {iters:5d}  {'N/A':>5}  {label:<12}  (no data — '{gname}' missing)")
            continue
        solv_mean = g['Solvable'].mean() * 100
        if prefix == 'T6NC':
            prev_nc_solv[iters] = solv_mean
            diff_str = ''
        else:
            nc_solv = prev_nc_solv.get(iters)
            diff_str = f"  {solv_mean - nc_solv:+14.1f}%" if nc_solv is not None else ''
        print(f"  {iters:5d}  {len(g):5d}  {label:<12}", end='')
        for c in CROSS_COLS:
            print(f"  {fmt(g, c):>18}", end='')
        print(diff_str)

print(f"\n  ── Solvable% Diff (WithCycle − NoCycle) ──")
print(f"  {'Iters':>5}  {'NoCycle%':>10}  {'WithCycle%':>11}  {'Diff':>6}")
for iters in tier6_iters:
    gnc = df[df['Group'] == f'T6NC_i{iters}']
    gwc = df[df['Group'] == f'T6WC_i{iters}']
    if gnc.empty or gwc.empty:
        print(f"  {iters:5d}  (missing data)")
        continue
    nc  = gnc['Solvable'].mean() * 100
    wc  = gwc['Solvable'].mean() * 100
    print(f"  {iters:5d}  {nc:10.1f}%  {wc:11.1f}%  {wc - nc:+6.1f}%")


print("\n\n===== CycleEdge Entropy Impact =====")

CYCLE_ENTROPY_PAIRS = [
    (15,  'NoCycle_i15',   'WithCycle_i15'),
    (30,  'NoCycle_i30',   'WithCycle_i30'),
    (15,  'T6NC_i15',      'T6WC_i15'),
    (18,  'T6NC_i18',      'T6WC_i18'),
    (20,  'T6NC_i20',      'T6WC_i20'),
    (22,  'T6NC_i22',      'T6WC_i22'),
    (25,  'T6NC_i25',      'T6WC_i25'),
    (28,  'T6NC_i28',      'T6WC_i28'),
    (30,  'T6NC_i30',      'T6WC_i30'),
]

print(f"\n  {'Iters':>5}  {'NoCycle Group':<18}  {'WithCycle Group':<18}  "
      f"{'NoCycle_AvgH':>13}  {'WithCycle_AvgH':>15}  {'Diff':>6}")
print('  ' + '-' * 88)

for iters, nc_name, wc_name in CYCLE_ENTROPY_PAIRS:
    gnc = df[df['Group'] == nc_name]
    gwc = df[df['Group'] == wc_name]
    if gnc.empty or gwc.empty:
        missing = nc_name if gnc.empty else wc_name
        print(f"  {iters:5d}  {nc_name:<18}  {wc_name:<18}  (missing: '{missing}')")
        continue
    nc_Hs  = [calculate_entropy(gnc[c], ENTROPY_BINS) for c in ENTROPY_COLS]
    wc_Hs  = [calculate_entropy(gwc[c], ENTROPY_BINS) for c in ENTROPY_COLS]
    nc_avg = float(np.nanmean(nc_Hs))
    wc_avg = float(np.nanmean(wc_Hs))
    print(f"  {iters:5d}  {nc_name:<18}  {wc_name:<18}  "
          f"{nc_avg:13.3f}  {wc_avg:15.3f}  {wc_avg - nc_avg:+6.3f}")
