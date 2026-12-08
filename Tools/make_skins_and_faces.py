# Skins de Boulie (sphères de 1 m, comme les skins existants) + visages du HUD.
# Lancer : blender -b --python Tools/make_skins_and_faces.py
# Écrit : Assets/Resources/Skins/*.fbx, Assets/Image/Skins/*.png (aperçus), Assets/Image/Boulie/*.png (visages).
import bpy, bmesh, math, os
from mathutils import Vector, noise

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
SKINS = os.path.join(ROOT, "Resources", "Skins")
PREVIEWS = os.path.join(ROOT, "Image", "Skins")
FACES = os.path.join(ROOT, "Image", "Boulie")
os.makedirs(FACES, exist_ok=True)

BILLARD = {1: (0.95, 0.72, 0.04), 2: (0.05, 0.18, 0.75), 3: (0.82, 0.05, 0.05), 4: (0.36, 0.10, 0.56),
           5: (0.96, 0.40, 0.04), 6: (0.04, 0.50, 0.20), 7: (0.45, 0.08, 0.06), 8: (0.02, 0.02, 0.02)}


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    try:
        s.render.engine = "BLENDER_EEVEE"
    except TypeError:
        s.render.engine = "BLENDER_EEVEE_NEXT"
    s.render.resolution_x = s.render.resolution_y = 256
    s.render.film_transparent = True
    world = bpy.data.worlds.new("W")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.55, 0.6, 1)
    s.world = world
    bpy.ops.object.light_add(type="SUN", rotation=(math.radians(50), math.radians(10), math.radians(-30)))
    bpy.context.object.data.energy = 3.5
    bpy.ops.object.camera_add(location=(0, -3.2, 0.35), rotation=(math.radians(84), 0, 0))
    s.camera = bpy.context.object
    s.camera.data.lens = 70


def mat(name, color, metal=0.0, rough=0.3, emit=None, strength=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*color, 1)
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = (*emit, 1)
        b.inputs["Emission Strength"].default_value = strength
    return m


def sphere(name, base, seg=128, rings=64):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=seg, ring_count=rings, radius=0.5)
    o = bpy.context.object
    o.name = name
    o.data.materials.append(base)
    bpy.ops.object.shade_smooth()
    return o


# Peint les faces dont le centre (direction normalisée) vérifie la règle ; la dernière règle vraie gagne.
def paint(o, rules):
    me = o.data
    for m, _ in rules:
        if m.name not in [x.name for x in me.materials]:
            me.materials.append(m)
    idx = {x.name: i for i, x in enumerate(me.materials)}
    for p in me.polygons:
        c = p.center.normalized()
        for m, rule in rules:
            if rule(c):
                p.material_index = idx[m.name]


# Texte (chiffre) collé sur la sphère, face à la direction d.
def label(o, text, d, size, m):
    d = Vector(d).normalized()
    bpy.ops.object.text_add()
    t = bpy.context.object
    t.data.body = text
    t.data.align_x = "CENTER"
    t.data.align_y = "CENTER"
    t.data.size = size
    t.rotation_mode = "QUATERNION"
    t.rotation_quaternion = d.to_track_quat("Z", "Y")
    t.location = d * 0.5
    bpy.ops.object.convert(target="MESH")
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    # Triangule et subdivise avant de plaquer sur la sphère : un long polygone plat (le « 1 ») se tordrait.
    bm = bmesh.new()
    bm.from_mesh(t.data)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=2, use_grid_fill=True)
    for v in bm.verts:
        v.co = v.co.normalized() * 0.506
    bm.to_mesh(t.data)
    bm.free()
    t.data.materials.clear()
    t.data.materials.append(m)
    return t


def join(o, parts):
    bpy.ops.object.select_all(action="DESELECT")
    for p in parts:
        p.select_set(True)
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.join()
    return o


def export(o, file):
    bpy.ops.object.select_all(action="DESELECT")
    o.select_set(True)
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(SKINS, file + ".fbx"), use_selection=True,
                             apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
    bpy.context.scene.render.filepath = os.path.join(PREVIEWS, file + ".png")
    bpy.ops.render.render(write_still=True)


def billiard(n):
    reset()
    color = BILLARD[n if n <= 8 else n - 8]
    white = mat("Blanc", (0.95, 0.94, 0.9), rough=0.15)
    paintc = mat("Boule%d" % n, color, rough=0.15)
    o = sphere("boule%02d" % n, white if n > 8 else paintc)
    disk = lambda c: abs(c.y) > 0.86
    rules = []
    if n > 8:
        rules.append((paintc, lambda c: abs(c.z) < 0.42))
    rules.append((white, disk))
    paint(o, rules)
    black = mat("Chiffre", (0.02, 0.02, 0.02))
    size = 0.3 if n < 10 else 0.24
    parts = [label(o, str(n), (0, -1, 0), size, black), label(o, str(n), (0, 1, 0), size, black)]
    export(join(o, parts), "boule%02d" % n)


def bowling():
    reset()
    o = sphere("bowling", mat("BowlingBleu", (0.06, 0.08, 0.35), rough=0.12))
    paint(o, [(mat("BowlingViolet", (0.25, 0.05, 0.35), rough=0.12), lambda c: noise.noise(c * 2.5) > 0.15)])
    hole = mat("TrouBowling", (0.01, 0.01, 0.01), rough=0.9)
    for x, z in [(-0.1, 0.32), (0.1, 0.32), (0, 0.12)]:
        bpy.ops.mesh.primitive_cylinder_add(radius=0.06, depth=0.5, location=Vector((x, -0.5, z)), rotation=(math.radians(90), 0, 0))
        cut = bpy.context.object
        cut.data.materials.append(hole)
        mod = o.modifiers.new("b", "BOOLEAN")
        mod.object = cut
        mod.operation = "DIFFERENCE"
        mod.material_mode = "TRANSFER"
        bpy.context.view_layer.objects.active = o
        bpy.ops.object.modifier_apply(modifier="b")
        bpy.data.objects.remove(cut)
    export(o, "bowling")


def tennis():
    reset()
    o = sphere("tennis", mat("TennisJaune", (0.78, 0.92, 0.12), rough=0.85))
    seam = lambda c: abs(c.z - 0.62 * math.sin(2 * math.atan2(c.y, c.x))) < 0.07
    paint(o, [(mat("TennisCouture", (0.97, 0.97, 0.95), rough=0.7), seam)])
    export(o, "tennis")


def snow():
    reset()
    o = sphere("neige", mat("Neige", (0.92, 0.95, 1.0), rough=0.9), seg=96, rings=48)
    for v in o.data.vertices:
        v.co *= 1 + 0.035 * noise.noise(v.co * 7)
    export(o, "neige")


def eye():
    reset()
    o = sphere("oeil", mat("BlancOeil", (0.97, 0.96, 0.94), rough=0.2))
    paint(o, [(mat("Veine", (0.7, 0.05, 0.05), rough=0.4), lambda c: c.y > -0.55 and abs(noise.noise(c * 9)) < 0.03),
              (mat("Iris", (0.1, 0.45, 0.85), rough=0.2), lambda c: c.y < -0.82),
              (mat("Pupille", (0.01, 0.01, 0.01), rough=0.1), lambda c: c.y < -0.95)])
    export(o, "oeil")


def lava():
    reset()
    o = sphere("lave", mat("Roche", (0.05, 0.04, 0.04), rough=0.95))
    paint(o, [(mat("Lave", (1.0, 0.35, 0.02), emit=(1.0, 0.3, 0.02), strength=6),
               lambda c: abs(noise.noise(c * 3.5)) < 0.07)])
    export(o, "lave")


def gold():
    reset()
    o = sphere("or", mat("Or", (1.0, 0.76, 0.3), metal=1.0, rough=0.12))
    export(o, "or")


def cosmic8():
    reset()
    o = sphere("cosmique8", mat("Cosmos", (0.01, 0.0, 0.03), rough=0.1))
    paint(o, [(mat("Etoile", (0.8, 0.95, 1.0), emit=(0.7, 0.9, 1.0), strength=8), lambda c: noise.noise(c * 40) > 0.62),
              (mat("Nebuleuse", (0.35, 0.05, 0.5), emit=(0.45, 0.08, 0.8), strength=1.5),
               lambda c: noise.noise(c * 2.2 + Vector((5, 5, 5))) > 0.35),
              (mat("Blanc8", (0.95, 0.94, 0.9), rough=0.15), lambda c: c.y < -0.86)])
    violet = mat("Huit", (0.55, 0.1, 0.9), emit=(0.6, 0.15, 1.0), strength=5)
    export(join(o, [label(o, "8", (0, -1, 0), 0.3, violet)]), "cosmique8")


# Visages de Boulie (boule 3 rouge) pour le HUD, style cartoon avec contours.
def face(expr):
    reset()
    s = bpy.context.scene
    s.render.use_freestyle = True
    s.render.line_thickness = 3.0
    s.camera.location = (0, -3.2, 0)
    s.camera.rotation_euler = (math.radians(90), 0, 0)
    red = mat("Rouge", (0.85, 0.08, 0.08), rough=0.25)
    white = mat("Blanc", (0.97, 0.96, 0.93))
    black = mat("Noir", (0.02, 0.02, 0.03), rough=0.4)
    pink = mat("Joue", (1.0, 0.45, 0.55), rough=0.8)
    o = sphere("boulie", red)
    d3 = Vector((-0.8, -0.35, 0.45)).normalized()
    paint(o, [(white, lambda c: c.dot(d3) > 0.9)])
    label(o, "3", d3, 0.2, black)

    def on_surface(x, z):
        return Vector((x, -math.sqrt(max(0.0, 0.25 - x * x - z * z)) - 0.01, z))

    def blob(x, z, sx, sz, m, sy=0.02):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=1, location=on_surface(x, z))
        b = bpy.context.object
        b.scale = (sx, sy, sz)
        b.data.materials.append(m)
        bpy.ops.object.shade_smooth()

    def arc(x, z, r, up, m, thick=0.018, full=False):
        bpy.ops.mesh.primitive_torus_add(major_radius=r, minor_radius=thick, location=on_surface(x, z), rotation=(math.radians(90), 0, 0))
        t = bpy.context.object
        t.data.materials.append(m)
        if not full:
            bm = bmesh.new()
            bm.from_mesh(t.data)
            bmesh.ops.delete(bm, geom=[v for v in bm.verts if (v.co.y < 0) == up], context="VERTS")
            bm.to_mesh(t.data)
            bm.free()

    def bar(x, z, angle, m):
        bpy.ops.mesh.primitive_cube_add(size=1, location=on_surface(x, z), rotation=(0, math.radians(angle), 0))
        b = bpy.context.object
        b.scale = (0.13, 0.02, 0.03)
        b.data.materials.append(m)

    if expr != "mort":
        blob(-0.24, -0.1, 0.06, 0.035, pink)
        blob(0.24, -0.1, 0.06, 0.035, pink)
    for x in (-0.14, 0.14):
        if expr == "normal":
            blob(x, 0.08, 0.045, 0.075, black)
            blob(x + 0.015, 0.12, 0.015, 0.02, white, 0.03)
        elif expr == "joie":
            arc(x, 0.06, 0.05, True, black)
        elif expr == "peur":
            blob(x, 0.08, 0.075, 0.085, white)
            blob(x, 0.08, 0.025, 0.03, black, 0.03)
        elif expr == "vertige":
            arc(x, 0.08, 0.06, True, black, 0.012, full=True)
            arc(x, 0.08, 0.03, True, black, 0.012, full=True)
        else:
            bar(x, 0.08, 45, black)
            bar(x, 0.08, -45, black)
    if expr == "normal":
        arc(0, -0.08, 0.07, False, black)
    elif expr == "joie":
        blob(0, -0.12, 0.08, 0.05, black)
    elif expr == "peur":
        arc(0, -0.13, 0.035, True, black, 0.015, full=True)
    elif expr == "vertige":
        arc(-0.04, -0.12, 0.04, True, black, 0.014)
        arc(0.04, -0.12, 0.04, False, black, 0.014)
    else:
        bar(0, -0.1, 0, black)
        blob(0.03, -0.15, 0.03, 0.04, pink)
    s.render.filepath = os.path.join(FACES, "boulie_" + expr + ".png")
    bpy.ops.render.render(write_still=True)


for n in range(1, 16):
    billiard(n)
bowling()
tennis()
snow()
eye()
lava()
gold()
cosmic8()
for e in ("normal", "joie", "peur", "vertige", "mort"):
    face(e)
print("SKINS_DONE")
