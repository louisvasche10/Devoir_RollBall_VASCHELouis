# Kit "billard" de Boulie : bandes, quilles, queue, poche, flèches, râteau, lampe et grand décor.
# Chaque objet est exporté seul en FBX dans Assets/Models/Billard (les couleurs sont refaites dans Unity,
# d'après le NOM des matériaux : Tapis, TapisFonce, Bois, Nacre, Laiton, Trou, ...).
# Repère Blender : +Y = vers l'avant de la piste, +X = à droite, Z = haut (le prefab Unity tourne le modèle de 180°).
# Lancement : blender -b --factory-startup -P Tools/make_billard_kit.py -- <dossier du projet Unity>
import bpy, math, os, sys

ROOT = sys.argv[sys.argv.index("--") + 1]
OUT = os.path.join(ROOT, "Assets", "Models", "Billard")
os.makedirs(OUT, exist_ok=True)
R = math.radians

bpy.ops.wm.read_factory_settings(use_empty=True)

COLORS = {  # aperçu dans Blender seulement
    "Tapis": (0.01, 0.25, 0.06), "TapisFonce": (0.008, 0.15, 0.03), "Bois": (0.1, 0.025, 0.006),
    "BoisClair": (0.25, 0.1, 0.025), "Nacre": (0.9, 0.85, 0.75), "Laiton": (0.6, 0.37, 0.07),
    "Trou": (0.002, 0.002, 0.003), "Tourbillon": (0.4, 0.15, 1.0), "QuilleBlanche": (0.92, 0.9, 0.85),
    "QuilleRouge": (0.65, 0.02, 0.02), "QueueCrosse": (0.03, 0.008, 0.003), "QueueFut": (0.8, 0.55, 0.28),
    "Procede": (0.03, 0.15, 0.65), "FlecheCraie": (0.2, 0.9, 1.0), "AbatJour": (0.01, 0.15, 0.04),
    "Ampoule": (1.0, 0.9, 0.6), "Anneau": (1.0, 0.7, 0.1),
}


def mat(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.diffuse_color = (*COLORS[name], 1)
    return m


def part(op, m, **kw):
    op(**kw)
    o = bpy.context.object
    o.data.materials.append(mat(m))
    return o


def box(size, loc, m, bevel=0.0, rot=(0, 0, 0), segments=3):
    o = part(bpy.ops.mesh.primitive_cube_add, m, size=1, location=loc, rotation=rot)
    o.scale = size
    bpy.ops.object.transform_apply(scale=True)
    if bevel:
        b = o.modifiers.new("b", "BEVEL")
        b.width = bevel
        b.segments = segments
    return o


def cyl(r, depth, loc, m, rot=(0, 0, 0), r2=None, verts=32):
    if r2 is None:
        o = part(bpy.ops.mesh.primitive_cylinder_add, m, radius=r, depth=depth, location=loc, rotation=rot, vertices=verts)
    else:
        o = part(bpy.ops.mesh.primitive_cone_add, m, radius1=r, radius2=r2, depth=depth, location=loc, rotation=rot, vertices=verts)
    bpy.ops.object.shade_smooth()
    return o


def sphere(r, loc, m):
    o = part(bpy.ops.mesh.primitive_uv_sphere_add, m, radius=r, location=loc, segments=32, ring_count=16)
    bpy.ops.object.shade_smooth()
    return o


def torus(r, thick, loc, m, scale_z=1.0):
    o = part(bpy.ops.mesh.primitive_torus_add, m, major_radius=r, minor_radius=thick, location=loc,
             major_segments=48, minor_segments=12)
    o.scale.z = scale_z
    bpy.ops.object.transform_apply(scale=True)
    bpy.ops.object.shade_smooth()
    return o


def cut(target, cutter):
    b = target.modifiers.new("cut", "BOOLEAN")
    b.operation = "DIFFERENCE"
    b.object = cutter
    return cutter


def make(name, parts, cutters=()):
    """Applique les modificateurs, fusionne les morceaux en un seul objet et l'exporte en FBX."""
    for p in parts:
        bpy.ops.object.select_all(action="DESELECT")
        p.select_set(True)
        bpy.context.view_layer.objects.active = p
        bpy.ops.object.convert(target="MESH")
    for c in cutters:
        bpy.data.objects.remove(c, do_unlink=True)
    bpy.ops.object.select_all(action="DESELECT")
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    o = bpy.context.object
    o.name = name
    o.data.name = name
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True,
                             apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True, mesh_smooth_type="FACE")
    print("EXPORT", name, tuple(round(d, 2) for d in o.dimensions))
    return o


placed = []


def park(o):
    """Range l'objet à côté des autres dans le .blend (l'export est déjà fait, à l'origine)."""
    o.location.x += 30 * len(placed)
    placed.append(o)


# ---------- Bande : module de 10 m, face intérieure en x = 0, vers l'extérieur en +X, tapis à z = 0 ----------
def bande():
    p = [box((0.5, 10, 0.42), (0.25, 5, 0.21), "TapisFonce", bevel=0.12),
         box((1.3, 10, 1.25), (1.05, 5, 0.025), "Bois", bevel=0.12)]
    for y in (2.5, 7.5):
        p.append(box((0.3, 0.3, 0.06), (1.05, y, 0.66), "Nacre", rot=(0, 0, R(45))))
    return make("Bande", p)


# ---------- Quille (billard 5 quilles), 2 m de haut, posée à z = 0 ----------
def quille():
    p = [cyl(0.34, 0.16, (0, 0, 0.08), "QuilleBlanche"),
         cyl(0.34, 1.25, (0, 0, 0.78), "QuilleBlanche", r2=0.16),
         cyl(0.16, 0.3, (0, 0, 1.55), "QuilleRouge", r2=0.14),
         sphere(0.24, (0, 0, 1.86), "QuilleBlanche")]
    return make("Quille", p)


# ---------- Queue : procédé en x = 0, crosse vers +X (10 m), axe à z = 0 ----------
def queue():
    p = []
    x = 0.0
    for length, r1, r2, m in ((0.07, 0.12, 0.12, "Procede"), (0.25, 0.12, 0.12, "Nacre"),
                              (4.9, 0.12, 0.17, "QueueFut"), (0.4, 0.17, 0.18, "Laiton"),
                              (4.3, 0.18, 0.24, "QueueCrosse"), (0.08, 0.24, 0.24, "Laiton")):
        p.append(cyl(r1, length, (x + length / 2, 0, 0), m, rot=(0, R(90), 0), r2=r2))
        x += length
    return make("Queue", p)


# ---------- Poche : trou noir + tourbillon lumineux + bord en laiton, posée sur le tapis (z = 0) ----------
def poche():
    p = [cyl(1.65, 0.03, (0, 0, 0.015), "Trou", verts=48),
         cyl(1.2, 0.02, (0, 0, 0.035), "Tourbillon", verts=48),
         torus(0.6, 0.07, (0, 0, 0.05), "Tourbillon"),
         torus(1.65, 0.16, (0, 0, 0.06), "Laiton", scale_z=0.6)]
    return make("Poche", p)


# ---------- Tête de râteau : plaque en laiton à 3 encoches, 6 m de large (étirée dans Unity) ----------
def rateau_tete():
    plate = box((6, 0.35, 1.4), (0, 0, 0.7), "Laiton", bevel=0.05)
    cutters = [cyl(0.5, 1.0, (x, 0, 1.4), "Laiton", rot=(R(90), 0, 0)) for x in (-2, 0, 2)]
    for c in cutters:
        cut(plate, c)
    return make("RateauTete", [plate], cutters)


# ---------- Flèches à la craie (accélérateur) : 3 chevrons qui pointent vers +Y ----------
def fleches():
    p = []
    for i in range(3):
        for side in (-1, 1):
            p.append(box((2.3, 0.42, 0.03), (side * 0.85, i * 1.6 - 1.6, 0.015), "FlecheCraie", rot=(0, 0, R(-side * 38))))
    return make("Fleches", p)


# ---------- Lampe de billard : 3 abat-jour sur une barre, chaînes vers le haut (25 m) ----------
def lampe():
    p = []
    for y in (-2.2, 0, 2.2):
        p.append(cyl(1.0, 0.8, (0, y, 0.4), "AbatJour", r2=0.42))
        p.append(cyl(0.9, 0.02, (0, y, 0.02), "Ampoule"))
    p.append(box((0.14, 6.2, 0.14), (0, 0, 0.9), "Laiton"))
    for y in (-3, 3):
        p.append(cyl(0.035, 25, (0, y, 13.4), "Laiton", verts=8))
    return make("Lampe", p)


# ---------- Grande table (décor) : 40 x 20 m, 6 poches, pieds ----------
def table_geante():
    L, W = 40.0, 20.0
    p = [box((W, L, 0.8), (0, 0, -0.4), "Tapis", bevel=0.05),
         box((W + 4, L + 4, 2.4), (0, 0, -1.6), "Bois", bevel=0.3)]
    for sx in (-1, 1):
        p.append(box((0.9, L, 0.6), (sx * (W / 2 - 0.2), 0, 0.3), "TapisFonce", bevel=0.2))
        p.append(box((2, L + 4, 1.4), (sx * (W / 2 + 1), 0, 0.3), "Bois", bevel=0.25))
        for k in range(7):
            p.append(box((0.5, 0.5, 0.08), (sx * (W / 2 + 1), -L / 2 + 5 * (k + 1) - 0, 1.02), "Nacre", rot=(0, 0, R(45))))
    for sy in (-1, 1):
        p.append(box((W, 0.9, 0.6), (0, sy * (L / 2 - 0.2), 0.3), "TapisFonce", bevel=0.2))
        p.append(box((W + 4, 2, 1.4), (0, sy * (L / 2 + 1), 0.3), "Bois", bevel=0.25))
    for px, py in ((-1, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (1, 1)):
        p.append(cyl(1.5, 0.05, (px * (W / 2 - 0.4), py * (L / 2 - 0.4), 0.02), "Trou"))
        p.append(torus(1.5, 0.2, (px * (W / 2 - 0.4), py * (L / 2 - 0.4), 0.35), "Laiton", scale_z=0.6))
    for px in (-1, 1):
        for py in (-1, 1):
            p.append(cyl(1.4, 12, (px * (W / 2 - 1), py * (L / 2 - 2), -8), "Bois", r2=0.9))
            p.append(sphere(1.6, (px * (W / 2 - 1), py * (L / 2 - 2), -14.2), "Laiton"))
    return make("TableGeante", p)


# ---------- Triangle (décor) : cadre en bois, 15 boules ajoutées dans Unity ----------
def triangle():
    side, t = 9.0, 0.45
    p = []
    h = side * math.sqrt(3) / 2
    pts = [(-side / 2, -h / 3), (side / 2, -h / 3), (0, 2 * h / 3)]
    for i in range(3):
        a, b = pts[i], pts[(i + 1) % 3]
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        ang = math.atan2(b[1] - a[1], b[0] - a[0])
        p.append(box((side + t, t, 0.8), (mx, my, 0.4), "Bois", bevel=0.1, rot=(0, 0, ang)))
    return make("Triangle", p)


# ---------- Porte-queues (décor) : planche murale avec 6 queues debout ----------
def porte_queues():
    p = [box((7, 0.5, 10), (0, 0.4, 5), "Bois", bevel=0.15),
         box((7, 1.6, 0.4), (0, -0.4, 0.6), "Bois", bevel=0.1),
         box((7, 1.0, 0.3), (0, -0.2, 8.6), "Laiton", bevel=0.05)]
    for i in range(6):
        x = -2.9 + i * 1.16
        z = 0.9
        for length, r1, r2, m in ((4.3, 0.24, 0.18, "QueueCrosse"), (0.4, 0.18, 0.17, "Laiton"),
                                  (4.6, 0.17, 0.12, "QueueFut"), (0.25, 0.12, 0.12, "Nacre"), (0.07, 0.12, 0.12, "Procede")):
            p.append(cyl(r1, length, (x, -0.3, z + length / 2), m, r2=r2, verts=16))
            z += length
    return make("PorteQueues", p)


# ---------- Anneau lumineux (malus / bonus de saut) : rayon 1, à plat ----------
def anneau():
    return make("Anneau", [torus(1.0, 0.06, (0, 0, 0), "Anneau")])


for fn in (bande, quille, queue, poche, rateau_tete, fleches, lampe, table_geante, triangle, porte_queues, anneau):
    park(fn())

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT, "Assets", "Blender", "BillardKit.blend"))
print("KIT_DONE")
