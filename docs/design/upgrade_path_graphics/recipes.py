"""One composition per row of ProgenitorUpgradeCatalog.cs, in UiTheme.Layer form.

Layer dict keys mirror UiTheme.Layer's arguments:
  s = SpriteShapes name, c = tint, scale, dx, dy (fractions of the box),
  alpha, rotate, flip, w/h (the proposed LayerRect overload).
"""

# ---- UiTheme tokens (0-255) ----
INK = (51, 31, 41)
INKDIM = (122, 99, 105)
ACCENT = (33, 148, 224)
ACCENTLIP = (20, 77, 122)
GOLD = (255, 199, 56)
BAD = (204, 41, 41)
CARD = (252, 245, 230)
TILE = (255, 255, 255)
TILEDIM = (232, 224, 217)
CHIPDIM = (214, 204, 199)
PORTRAITBG = (245, 240, 235)
DESK = (46, 33, 43)

# ---- Palette.cs ----
P_DEBRIS = (168, 148, 153)
P_HOST = (252, 219, 209)
P_HOSTVIRAL = (204, 168, 242)
P_BACT = (92, 194, 31)
P_VIRION = (148, 51, 235)
P_CYTOHOT = (255, 140, 13)
P_IFN = (255, 224, 140)
P_DEGRAN = (255, 199, 26)
P_EFFERO = (140, 242, 217)
P_STRESSKILL = (255, 64, 179)
P_REPAIR = (115, 230, 140)
P_MEMORY = (140, 115, 255)
P_KNOWLEDGE = (38, 204, 255)
P_ANTIBODY = (184, 214, 255)
P_GUTWALL = (250, 173, 153)
P_BREACH = (255, 76, 38)
P_DENDRITIC = (235, 56, 184)
P_HELPERT = (26, 189, 173)

# ---- BoneMarrowManager.GetKindColor -> UnitProfile.Color (NOT Palette) ----
KIND_COLOR = {
    "Macrophage": (77, 102, 204),        # GameBootstrap (0.30,0.40,0.80)
    "Neutrophil": (237, 189, 77),        # (0.93,0.74,0.30)
    "DendriticCell": P_DENDRITIC,        # Palette.Dendritic
    "HelperT": P_HELPERT,                # Palette.HelperT
    "CytotoxicT": (199, 66, 82),         # (0.78,0.26,0.32)
    "NaturalKiller": (117, 77, 158),     # (0.46,0.30,0.62)
    "GammaDeltaT": (107, 133, 158),      # (0.42,0.52,0.62)
    "PlasmaCell": (235, 140, 51),        # (0.92,0.55,0.20)
}

KIND_SPRITE = {
    "Macrophage": "Macrophage", "Neutrophil": "Neutrophil",
    "DendriticCell": "DendriteStar", "HelperT": "Lymphocyte",
    "CytotoxicT": "CytotoxicT", "NaturalKiller": "NaturalKiller",
    "GammaDeltaT": "GammaDeltaT", "PlasmaCell": "PlasmaCell",
}

DISPLAY = {
    "Macrophage": "Macrophage", "Neutrophil": "Neutrophil",
    "DendriticCell": "Dendritic cell", "HelperT": "Helper-T cell",
    "CytotoxicT": "Cytotoxic T cell", "NaturalKiller": "NK cell (ILC1)",
    "GammaDeltaT": "γδ T cell (IEL)", "PlasmaCell": "B cell",
}


def K(kind):
    return KIND_COLOR[kind]


# =====================================================================
# ROWS: (name, effect, mechanism, base_price, cap, layers, tell, drawback)
# "tell" = the one-word operator the graphic spends its contrast on.
# Layers are listed BACK to FRONT.
# =====================================================================

ROWS = {}

ROWS["Macrophage"] = [
    dict(name="Efferocytic capacity",
         effect="Clears debris markedly faster — frees dead ground to regrow.",
         mech="A dying cell flips phosphatidylserine to its outer face as an eat-me signal. "
              "Bridging proteins coat it, MerTK grips those, and the meal actively calms the tissue.",
         price=30, cap=3, tell="flags",
         layers=[
             dict(s="Debris", c=P_DEBRIS, scale=0.46, dx=0.18, dy=0.14),
             dict(s="FlagRing", c=P_EFFERO, scale=0.72, dx=0.18, dy=0.14),
             dict(s="Macrophage", c=K("Macrophage"), scale=0.62, dx=-0.21, dy=-0.14),
         ]),
    dict(name="Sustained respiratory burst",
         effect="+2 kills before the cell is spent — a macrophage line that works for longer "
                "before the marrow has to replace it.",
         mech="NADPH oxidase pushes electrons onto oxygen to make superoxide inside the phagosome "
              "— a corrosive burst that costs the cell its whole sugar supply to run.",
         price=40, cap=3, tell="burst",
         layers=[
             dict(s="Macrophage", c=K("Macrophage"), scale=0.96),
             dict(s="KnowledgeRing", c=(26, 18, 24), scale=0.52, dx=0.12, dy=0.09),
             dict(s="BreachStar", c=P_DEGRAN, scale=0.42, dx=0.12, dy=0.09),
         ]),
    dict(name="Pseudopod reach",
         effect="The cell touches — and clears — pathogens one tile further out.",
         mech="Arp2/3 grows a branching mesh of actin that pushes the membrane outward and wraps "
              "it around the target.",
         price=45, cap=1, tell="reach",
         layers=[
             dict(s="KnowledgeRing", c=ACCENT, scale=1.0, alpha=0.60),
             dict(s="Macrophage", c=K("Macrophage"), scale=0.58, dx=-0.09, dy=-0.04),
             dict(s="LargeBacterium", c=P_BACT, scale=0.30, dx=0.29, dy=0.22),
         ]),
]

ROWS["Neutrophil"] = [
    dict(name="Controlled degranulation",
         effect="The terminal burst does less collateral damage — less scarring from your own defence.",
         mech="Granules are released in a set order. The most destructive, the azurophil granules "
              "carrying elastase, are the hardest to trigger.",
         price=40, cap=4, tell="less",
         layers=[
             dict(s="GranuleBurst", c=P_BREACH, scale=0.98),
             dict(s="Neutrophil", c=K("Neutrophil"), scale=0.50),
             dict(s="IconArrowDown", c=INK, scale=0.36, dx=0.30, dy=0.30),
         ]),
    dict(name="Extended lifespan (GM-CSF priming)",
         effect="+1 kill before the cell degranulates — fewer terminal bursts, and less of your "
                "own collateral damage.",
         mech="A neutrophil lives about a day, kept alive by the short-lived protein Mcl-1. GM-CSF "
              "keeps Mcl-1 topped up and postpones apoptosis.",
         price=30, cap=4, tell="longer",
         layers=[
             dict(s="Neutrophil", c=K("Neutrophil"), scale=0.82, dx=-0.05, dy=-0.05),
             dict(s="IconHourglass", c=INK, scale=0.40, dx=0.30, dy=0.28),
         ]),
    dict(name="Rapid chemokinesis",
         effect="The cell covers ground faster on its way to a signal.",
         mech="Chemoattractants polarise the cell: actin pushes at the front while myosin II "
              "squeezes from the rear.",
         price=45, cap=2, tell="speed",
         layers=[
             dict(s="IconChevrons", c=ACCENT, scale=0.72, dx=0.19),
             dict(s="Neutrophil", c=K("Neutrophil"), scale=0.58, dx=-0.23),
         ]),
]

ROWS["DendriticCell"] = [
    dict(name="pMHC-II stabilisation",
         effect="Each trip to the node is worth more presentations before the cell goes back for antigen.",
         mech="A maturing dendritic cell switches off MARCH1, the enzyme that tags MHC II for "
              "destruction, so a peptide display that lasted ten hours now lasts over a hundred.",
         price=35, cap=3, tell="longer",
         layers=[
             dict(s="DendriteStarLoaded", c=K("DendriticCell"), scale=0.88, dx=-0.03, dy=-0.03),
             dict(s="FlagRing", c=P_KNOWLEDGE, scale=0.60, dx=-0.03, dy=-0.03),
             dict(s="IconHourglass", c=INK, scale=0.36, dx=0.31, dy=0.30),
         ]),
    dict(name="CCR7 expression",
         effect="The cell migrates faster — antigen reaches the node sooner.",
         mech="CCR7 reads the chemokines CCL19 and CCL21, laid down by lymphatic vessels and the "
              "node itself — a trail straight to the T-cell zone.",
         price=40, cap=3, tell="gradient",
         layers=[
             dict(s="IconWaves", c=P_CYTOHOT, scale=0.94, dx=0.12, flip=True),
             dict(s="DendriteStar", c=K("DendriticCell"), scale=0.54, dx=-0.26),
         ]),
    dict(name="Fascin-bundled dendrites",
         effect="Docks with one more helper-T cell at the same time — a cargo of antigen is shown "
                "to the node far sooner.",
         mech="Fascin bundles actin filaments into the stiff cores of dendrites, spreading the cell's "
              "surface so that more T cells can touch it at once.",
         price=40, cap=2, tell="more",
         layers=[
             dict(s="DendriteStar", c=K("DendriticCell"), scale=0.80),
             dict(s="Lymphocyte", c=P_HELPERT, scale=0.28, dx=-0.31, dy=-0.25),
             dict(s="Lymphocyte", c=P_HELPERT, scale=0.28, dx=0.31, dy=0.21),
         ]),
]

ROWS["HelperT"] = [
    dict(name="Clonal expansion",
         effect="Proliferates faster and holds more helper-T cells in the node — a busier node "
                "teaches faster.",
         mech="A matched T cell makes IL-2 and its own high-affinity IL-2 receptor, then divides "
              "every few hours. One cell becomes thousands.",
         price=35, cap=3, tell="more",
         layers=[
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.44, dx=0.21, dy=-0.19, alpha=0.70),
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.44, dx=0.23, dy=0.21, alpha=0.85),
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.58, dx=-0.17, dy=0.01),
         ]),
    dict(name="Functional avidity maturation",
         effect="A near-miss barcode still teaches — and one cell's barcode can now serve two species.",
         mech="The receptor itself never changes. The cell gathers its receptors and tunes its "
              "signalling so that less antigen is enough to trigger it.",
         price=45, cap=1, tell="cluster",
         layers=[
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.80, dx=-0.04, dy=0.02),
             dict(s="GranuleCluster", c=ACCENT, scale=0.36, dx=0.24, dy=-0.21),
             dict(s="PlaqueBlister", c=P_VIRION, scale=0.19, dx=0.35, dy=-0.32),
         ]),
    dict(name="Lymph-node egress (S1P)",
         effect="Cells cycle out sooner, refreshing the repertoire — but each one has less time "
                "to find its match.",
         mech="S1P is plentiful in lymph and scarce inside the node. A T cell that puts its receptor "
              "S1PR1 back on its surface follows the gradient out.",
         price=30, cap=3, tell="gradient", drawback=True,
         layers=[
             dict(s="IconChevrons", c=ACCENT, scale=0.70, dx=0.19, dy=-0.06),
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.50, dx=-0.23, dy=-0.06),
             dict(s="IconArrowDown", c=BAD, scale=0.30, dx=0.00, dy=0.31),
         ]),
    dict(name="Memory T cells",
         effect="The better you already know a pathogen, the more readily a meeting recognises it again.",
         mech="When the fight ends about 95% of the clone dies. The few percent left stay as memory "
              "cells, kept alive by IL-7: far more numerous than before, and already primed.",
         price=50, cap=3, tell="survivor",
         layers=[
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.40, dx=-0.26, dy=0.18, alpha=0.28),
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.38, dx=0.08, dy=0.28, alpha=0.28),
             dict(s="Lymphocyte", c=K("HelperT"), scale=0.40, dx=0.27, dy=-0.17, alpha=0.28),
             dict(s="Lymphocyte", c=P_MEMORY, scale=0.56, dx=-0.10, dy=-0.13),
         ]),
]

ROWS["CytotoxicT"] = [
    dict(name="Granzyme B loading",
         effect="Recognises and kills an infected cell faster once it is in contact.",
         mech="Perforin punches pores and granzyme B gets through into the target, switching on the "
              "cell's own suicide enzymes. It dies from the inside, with its contents kept in.",
         price=45, cap=3, tell="granules",
         layers=[
             dict(s="HostCellRecognised", c=P_HOSTVIRAL, scale=0.52, dx=0.23, dy=0.17),
             dict(s="CytotoxicT", c=K("CytotoxicT"), scale=0.58, dx=-0.21, dy=-0.15),
             dict(s="GranuleCluster", c=P_DEGRAN, scale=0.26, dx=0.03, dy=0.05),
         ]),
    dict(name="Interstitial patrol",
         effect="Covers ground faster between targets.",
         mech="T cells crawl like amoebae along collagen fibres, squeezing through gaps in the "
              "tissue instead of digesting a path.",
         price=40, cap=2, tell="speed",
         layers=[
             dict(s="IconChevrons", c=ACCENT, scale=0.72, dx=0.19),
             dict(s="CytotoxicT", c=K("CytotoxicT"), scale=0.56, dx=-0.23),
         ]),
    dict(name="Immunological synapse reach",
         effect="Engages infected cells one tile further out.",
         mech="LFA-1 on the T cell grips ICAM-1 on the target and seals a ring. The granules fire "
              "into the gap inside it, so almost all the damage lands on the cell being held.",
         price=45, cap=1, tell="reach",
         layers=[
             dict(s="KnowledgeRing", c=ACCENT, scale=1.0, alpha=0.60),
             dict(s="CytotoxicT", c=K("CytotoxicT"), scale=0.54, dx=-0.10, dy=-0.04),
             dict(s="HostCellInfectedViral", c=P_HOSTVIRAL, scale=0.27, dx=0.29, dy=0.22),
         ]),
]

ROWS["NaturalKiller"] = [
    dict(name="IL-12 and IL-18 priming",
         effect="Pulses its interferon signal more often.",
         mech="A dendritic cell feeds an NK cell IL-12 and IL-18 together. Either one alone does "
              "little; the pair is what makes it pour out interferon.",
         price=40, cap=2, tell="the pair",
         layers=[
             dict(s="IconWaves", c=P_IFN, scale=0.90, dx=0.02, dy=-0.06),
             dict(s="NaturalKiller", c=K("NaturalKiller"), scale=0.48, dx=-0.19, dy=-0.06),
             dict(s="PlaqueBlister", c=P_DENDRITIC, scale=0.19, dx=-0.08, dy=0.29),
             dict(s="PlaqueBlister", c=P_CYTOHOT, scale=0.19, dx=0.12, dy=0.33),
         ]),
    dict(name="IFN-γ diffusion",
         effect="The interferon field reaches further — more macrophages caught per pulse.",
         mech="Interferon-γ flips a macrophage into its killing state, flooding whatever it has "
              "swallowed with reactive oxygen and acid. Mouse cells add nitric oxide; human ones barely do.",
         price=45, cap=2, tell="field",
         layers=[
             dict(s="IconWaves", c=P_IFN, scale=1.0, dx=0.0, dy=-0.02),
             dict(s="NaturalKiller", c=K("NaturalKiller"), scale=0.38, dx=-0.234, dy=-0.02),
             dict(s="Macrophage", c=KIND_COLOR["Macrophage"], scale=0.32, dx=0.30, dy=0.24),
         ]),
    dict(name="NKG2D expression",
         effect="Senses stressed cells more readily — including some that are merely stressed.",
         mech="Stressed cells raise surface flags (MICA, MICB, ULBPs) that the NKG2D receptor reads. "
              "Stress alone raises them; infection is not required.",
         price=45, cap=1, tell="flags", drawback=True,
         layers=[
             dict(s="HostCell", c=P_GUTWALL, scale=0.56, dx=0.16, dy=0.12),
             dict(s="FlagRing", c=P_STRESSKILL, scale=0.80, dx=0.16, dy=0.12),
             dict(s="NaturalKiller", c=K("NaturalKiller"), scale=0.40, dx=-0.27, dy=-0.20),
         ]),
]

ROWS["GammaDeltaT"] = [
    dict(name="Occludin-dependent intercalation",
         effect="Patrols a wider stretch of wall.",
         mech="The γδ cell makes its own occludin, the tight-junction protein, and uses it to "
              "slide between epithelial cells without breaking the seal.",
         price=35, cap=3, tell="wedged",
         layers=[
             dict(s="EpithelialBar", c=P_GUTWALL, w=1.0, h=0.56, dy=0.04),
             dict(s="GammaDeltaT", c=K("GammaDeltaT"), scale=0.54, dy=0.03),
         ]),
    dict(name="KGF-1 (FGF7) delivery",
         effect="Mends dead barrier segments faster.",
         mech="Keratinocyte growth factor from the γδ cell tells the surrounding epithelial "
              "cells to divide and close the gap.",
         price=40, cap=3, tell="repair",
         layers=[
             dict(s="EpithelialBar", c=P_GUTWALL, w=1.0, h=0.34, dy=0.31),
             dict(s="PlusGlyph", c=P_REPAIR, scale=0.46, dy=-0.13),
             dict(s="GammaDeltaT", c=K("GammaDeltaT"), scale=0.36, dx=-0.29, dy=-0.25),
         ]),
    dict(name="IL-15 trans-presentation",
         effect="Holds more γδ cells in the epithelium.",
         mech="Enterocytes hold IL-15 on their surface to keep these cells alive. Too much of it, as "
              "in coeliac disease, licenses them to kill the wall.",
         price=45, cap=2, tell="more", drawback=True,
         layers=[
             dict(s="EpithelialBar", c=P_GUTWALL, w=1.0, h=0.30, dy=0.33),
             dict(s="PlaqueBlister", c=P_CYTOHOT, scale=0.15, dx=-0.04, dy=0.14),
             dict(s="GammaDeltaT", c=K("GammaDeltaT"), scale=0.36, dx=-0.23, dy=-0.12),
             dict(s="GammaDeltaT", c=K("GammaDeltaT"), scale=0.36, dx=0.19, dy=-0.18),
         ]),
]

ROWS["PlasmaCell"] = [
    dict(name="Polymeric IgA assembly",
         effect="Antibody is assembled and exported faster.",
         mech="The J chain joins IgA molecules tail to tail. Only J-chain-linked IgA fits the "
              "transporter that carries antibody across the gut wall; a lone IgA cannot.",
         price=45, cap=2, tell="dimer",
         layers=[
             dict(s="IgaY", c=P_ANTIBODY, scale=0.60, dx=-0.09, dy=-0.17, rotate=-16),
             dict(s="IgaY", c=P_ANTIBODY, scale=0.60, dx=0.09, dy=0.17, rotate=164),
             dict(s="PlaqueBlister", c=ACCENT, scale=0.18),
         ]),
    dict(name="Secretory component",
         effect="Each antibody survives longer before it is spent.",
         mech="The transporter, pIgR, is cut as it delivers the antibody. A piece stays wrapped "
              "around the IgA and shields it from the gut's proteases.",
         price=40, cap=2, tell="longer",
         layers=[
             dict(s="KnowledgeRing", c=ACCENT, scale=0.96, dx=-0.03, dy=-0.03),
             dict(s="IgaY", c=P_ANTIBODY, scale=0.58, dx=-0.03, dy=-0.03),
             dict(s="IconHourglass", c=INK, scale=0.34, dx=0.32, dy=0.31),
         ]),
    dict(name="Tissue survival niche",
         effect="Holds more plasma cells in the tissue at once.",
         mech="A plasma cell lives only where the gut wall feeds it BAFF and APRIL. In people the "
              "longest-lived sit in that wall for a median of 22 years.",
         price=40, cap=2, tell="more",
         layers=[
             dict(s="EpithelialBar", c=P_GUTWALL, w=1.0, h=0.30, dy=0.33),
             dict(s="PlaqueBlister", c=P_CYTOHOT, scale=0.13, dx=0.0, dy=0.15),
             dict(s="PlasmaCell", c=K("PlasmaCell"), scale=0.40, dx=-0.21, dy=-0.07),
             dict(s="PlasmaCell", c=K("PlasmaCell"), scale=0.40, dx=0.21, dy=-0.11),
         ]),
]

ORDER = ["Macrophage", "Neutrophil", "DendriticCell", "HelperT",
         "CytotoxicT", "NaturalKiller", "GammaDeltaT", "PlasmaCell"]
