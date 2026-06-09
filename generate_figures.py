import os
import numpy as np
import pandas as pd
import matplotlib
import matplotlib.pyplot as plt

matplotlib.rcParams['font.family'] = 'sans-serif'

C_LB = '#185FA5'
C_LO = '#185FA5'
C_DB = '#D85A30'
C_DL = '#D85A30'
C_WC = '#1D9E75'

TITLE_FS  = 14
LABEL_FS  = 12
LEGEND_FS = 10


def style_ax(ax):
    ax.set_facecolor('white')
    ax.figure.patch.set_facecolor('white')
    ax.spines['top'].set_visible(False)
    ax.spines['right'].set_visible(False)
    ax.grid(color='#D8D8D8', linewidth=0.8, zorder=0)
    ax.set_axisbelow(True)


df = pd.read_csv('output/pcg_results.csv')

os.makedirs('output/figures', exist_ok=True)


def gmean(group_name, col):
    g = df[df['Group'] == group_name]
    return float('nan') if g.empty else g[col].mean()


iters1 = [5, 10, 15, 20, 25, 30]

t1_lo  = [f'Lin_i{i:02d}'    for i in iters1]
t1_lb  = [f'LB35_i{i:02d}'   for i in iters1]
t1_dl  = [f'DorL_i{i:02d}'   for i in iters1]
t1_db  = [f'DorB35_i{i:02d}' for i in iters1]

fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters1, [gmean(g, 'Solvable') * 100 for g in t1_lo],
        color=C_LO, linestyle='--', marker='o', markersize=6, linewidth=1.8,
        label='LinearOnly')
ax.plot(iters1, [gmean(g, 'Solvable') * 100 for g in t1_lb],
        color=C_LB, linestyle='-',  marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch')
ax.plot(iters1, [gmean(g, 'Solvable') * 100 for g in t1_dl],
        color=C_DL, linestyle='--', marker='o', markersize=6, linewidth=1.8,
        label='DormansLinear')
ax.plot(iters1, [gmean(g, 'Solvable') * 100 for g in t1_db],
        color=C_DB, linestyle='-',  marker='^', markersize=6, linewidth=1.8,
        label='DormansAndBranch')

ax.set_title('Solvability Rate by Iteration Count', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Solvability Rate (%)', fontsize=LABEL_FS)
ax.set_xticks(iters1)
ax.set_ylim(0, 100)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_01_Solvability_by_Iteration.png', dpi=300)
plt.close(fig)
print('Saved Figure 01')


probs      = [20, 35, 50]
lb_t2      = ['Sens_P20_i15',      'LB35_i15',          'Sens_P50_i15']
dor_t2     = ['DorB_Sens_P20_i15', 'DorB_Sens_P35_i15', 'DorB_Sens_P50_i15']

fig, ax = plt.subplots(figsize=(7, 5))
style_ax(ax)

ax.plot(probs, [gmean(g, 'Solvable') * 100 for g in lb_t2],
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch')
ax.plot(probs, [gmean(g, 'Solvable') * 100 for g in dor_t2],
        color=C_DB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='DormansAndBranch')

ax.set_title('Solvability Rate by Branch Probability (iters=15)', fontsize=TITLE_FS)
ax.set_xlabel('Branch Probability (%)', fontsize=LABEL_FS)
ax.set_ylabel('Solvability Rate (%)', fontsize=LABEL_FS)
ax.set_xticks(probs)
ax.set_ylim(0, 100)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_02_Solvability_by_BranchProbability.png', dpi=300)
plt.close(fig)
print('Saved Figure 02')


iters3  = [1, 3, 5, 8, 10, 12, 15, 18, 20, 22, 25, 30]
lb3_grp = [f'Iter3_i{i:02d}' for i in iters3]
db3_grp = [f'DorB3_i{i:02d}' for i in iters3]

fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters3, [gmean(g, 'BranchingFactor') for g in lb3_grp],
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch')
ax.plot(iters3, [gmean(g, 'BranchingFactor') for g in db3_grp],
        color=C_DB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='DormansAndBranch')

ax.set_title('Branching Factor by Iteration Count', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Average Branching Factor', fontsize=LABEL_FS)
ax.set_xticks(iters3)
ax.set_ylim(1.0, 1.2)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_03_BranchingFactor_by_Iteration.png', dpi=300)
plt.close(fig)
print('Saved Figure 03')


fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters3, [gmean(g, 'CriticalPathLength') for g in lb3_grp],
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch')
ax.plot(iters3, [gmean(g, 'CriticalPathLength') for g in db3_grp],
        color=C_DB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='DormansAndBranch')

ax.set_title('Critical Path Length by Iteration Count', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Average Critical Path Length (nodes)', fontsize=LABEL_FS)
ax.set_xticks(iters3)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_04_CriticalPath_by_Iteration.png', dpi=300)
plt.close(fig)
print('Saved Figure 04')


fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters1, [gmean(g, 'SpatialUtilization') for g in t1_lo],
        color=C_LO, linestyle='--', marker='o', markersize=6, linewidth=1.8,
        label='LinearOnly')
ax.plot(iters1, [gmean(g, 'SpatialUtilization') for g in t1_lb],
        color=C_LB, linestyle='-',  marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch')
ax.plot(iters1, [gmean(g, 'SpatialUtilization') for g in t1_dl],
        color=C_DL, linestyle='--', marker='o', markersize=6, linewidth=1.8,
        label='DormansLinear')
ax.plot(iters1, [gmean(g, 'SpatialUtilization') for g in t1_db],
        color=C_DB, linestyle='-',  marker='^', markersize=6, linewidth=1.8,
        label='DormansAndBranch')

ax.set_title('Spatial Utilisation by Iteration Count', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Average Spatial Utilisation', fontsize=LABEL_FS)
ax.set_xticks(iters1)
ax.set_ylim(0, 1)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_05_SpatialUtilisation_by_Iteration.png', dpi=300)
plt.close(fig)
print('Saved Figure 05')


metric_labels = ['NodeCount', 'BranchingFactor', 'CriticalPath', 'SpatialUtil']

entropy_vals = {
    'LinearOnly':       [0.000, 0.000, 0.000, 0.000],
    'LinearAndBranch':  [2.502, 2.367, 3.145, 2.752],
    'DormansLinear':    [0.000, 0.000, 0.000, 0.000],
    'DormansAndBranch': [2.876, 2.849, 3.183, 2.715],
}

x     = np.arange(len(metric_labels))
width = 0.2

fig, ax = plt.subplots(figsize=(9, 5))
style_ax(ax)

bar_cfg = [
    ('LinearOnly',       C_LO, '//', -1.5),
    ('LinearAndBranch',  C_LB, '',   -0.5),
    ('DormansLinear',    C_DL, '//',  0.5),
    ('DormansAndBranch', C_DB, '',    1.5),
]
for label, color, hatch, offset in bar_cfg:
    ax.bar(x + offset * width, entropy_vals[label], width,
           label=label, color=color, hatch=hatch,
           alpha=0.85, edgecolor='white', linewidth=0.5)

ax.set_title('Shannon Entropy by Rule Set (iters=15)', fontsize=TITLE_FS)
ax.set_xlabel('Metric', fontsize=LABEL_FS)
ax.set_ylabel('Shannon Entropy (bits)', fontsize=LABEL_FS)
ax.set_xticks(x)
ax.set_xticklabels(metric_labels)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_06_ShannonEntropy_by_RuleSet.png', dpi=300)
plt.close(fig)
print('Saved Figure 06')


iters6   = [15, 18, 20, 22, 25, 28, 30]
t6nc_grp = [f'T6NC_i{i}' for i in iters6]
t6wc_grp = [f'T6WC_i{i}' for i in iters6]

fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters6, [gmean(g, 'Solvable') * 100 for g in t6nc_grp],
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='NoCycle')
ax.plot(iters6, [gmean(g, 'Solvable') * 100 for g in t6wc_grp],
        color=C_WC, linestyle='-', marker='s', markersize=6, linewidth=1.8,
        label='WithCycle')

ax.set_title('CycleEdge Impact on Solvability Rate', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Solvability Rate (%)', fontsize=LABEL_FS)
ax.set_xticks(iters6)
ax.set_ylim(0, 100)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_07_CycleEdge_Solvability.png', dpi=300)
plt.close(fig)
print('Saved Figure 07')


nc_entropy = [2.841, 2.927, 2.823, 2.649, 2.795, 2.752, 2.732]
wc_entropy = [2.922, 2.898, 2.748, 2.660, 2.836, 2.814, 2.757]

fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.plot(iters6, nc_entropy,
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='NoCycle')
ax.plot(iters6, wc_entropy,
        color=C_WC, linestyle='-', marker='s', markersize=6, linewidth=1.8,
        label='WithCycle')

ax.set_title('CycleEdge Impact on Shannon Entropy', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Average Shannon Entropy (bits)', fontsize=LABEL_FS)
ax.set_xticks(iters6)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_08_CycleEdge_Entropy.png', dpi=300)
plt.close(fig)
print('Saved Figure 08')


iters5    = [18, 19, 20, 21, 22, 23, 24, 25]
fine_solv = [30.6, 29.3, 30.6, 26.1, 29.0, 25.8, 24.0, 24.0]

fig, ax = plt.subplots(figsize=(8, 5))
style_ax(ax)

ax.axvspan(17.6, 20.4, alpha=0.13, color='#185FA5', zorder=0)
ax.text(19.0, 33.5, 'Stability plateau', ha='center', va='bottom',
        fontsize=LEGEND_FS, color='#185FA5')

ax.plot(iters5, fine_solv,
        color=C_LB, linestyle='-', marker='^', markersize=6, linewidth=1.8,
        label='LinearAndBranch 35%')

ax.set_title('Fine-Grained Solvability Search (LinearAndBranch 35%)', fontsize=TITLE_FS)
ax.set_xlabel('Iteration Count', fontsize=LABEL_FS)
ax.set_ylabel('Solvability Rate (%)', fontsize=LABEL_FS)
ax.set_xticks(iters5)
ax.set_ylim(0, 45)
ax.legend(fontsize=LEGEND_FS)
fig.tight_layout()
fig.savefig('output/figures/Figure_09_StabilityPeak_FinGrained.png', dpi=300)
plt.close(fig)
print('Saved Figure 09')


print('\nAll 9 figures saved to output/figures/')
