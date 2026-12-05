# Génère les skins de Boulie dans Blender : modèles FBX + images d'aperçu + fichier .blend source.
# Lancement : blender -b -P make_skins.py -- <dossier du projet Unity>
import bpy, bmesh, math, random, sys, os
from mathutils import Vector, noise

ROOT = sys.argv[sys.argv.index("--") + 1]
FBX_DIR = os.path.join(ROOT, "Assets", "Resources", "Skins")
PNG_DIR = os.path.join(ROOT, "Assets", "Image", "Skins")
os.makedirs(FBX_DIR, exist_ok=True)
os.makedirs(PNG_DIR, exist_ok=True)
R = 0.5  # rayon du collider de Boulie dans Unity

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene


def material(name, color, metal=0.0, rough=0.5):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Metallic"].default_value = metal
    bsdf.inputs["Roughness"].default_value = rough
    m.diffuse_color = (*color, 1)
    m.metallic, m.roughness = metal, rough
    return m


def sphere(name, mats, pick, segments=64, rings=32, ico=False, smooth=True):
    """Crée une sphère et colore chaque face avec pick(centre) -> index de matériau."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    if ico:
        bmesh.ops.create_icosphere(bm, subdivisions=3, radius=R)
    else:
        bmesh.ops.create_uvsphere(bm, u_segments=segments, v_segments=rings, radius=R)
    for f in bm.faces:
        f.material_index = pick(f.calc_center_median().normalized() * R)
        f.smooth = smooth
    bm.to_mesh(me)
    bm.free()
    obj = bpy.data.objects.new(name, me)
    scene.collection.objects.link(obj)
    for m in mats:
        me.materials.append(m)
    return obj


def near(p, centers, radius):
    return any((p - c).length < radius for c in centers)


def on_sphere(theta, phi):
    return Vector((math.sin(phi) * math.cos(theta), math.sin(phi) * math.sin(theta), math.cos(phi))) * R


random.seed(7)
skins = []

# --- Pastèque : bandes vert foncé ondulées sur vert clair ---
light, dark = material("Pasteque_Clair", (0.45, 0.8, 0.25)), material("Pasteque_Fonce", (0.05, 0.3, 0.08))
skins.append(sphere("pasteque", [light, dark],
    lambda p: 1 if math.sin(math.atan2(p.y, p.x) * 8 + math.sin(p.z * 14) * 0.8) > 0.25 else 0))

# --- Basket : orange avec les lignes noires ---
orange, black = material("Basket_Orange", (0.95, 0.42, 0.08), rough=0.8), material("Basket_Ligne", (0.03, 0.03, 0.03))
def basket(p, w=0.022):
    curve = abs(abs(p.y) - (0.36 - 0.5 * p.x * p.x)) < w
    return 1 if abs(p.x) < w or abs(p.z) < w or curve else 0
skins.append(sphere("basket", [orange, black], basket, segments=96, rings=48))

# --- Coccinelle : rouge, tête noire, points noirs et raie centrale ---
red, black2 = material("Coccinelle_Rouge", (0.85, 0.05, 0.05), rough=0.3), material("Coccinelle_Noir", (0.02, 0.02, 0.02))
dots = [on_sphere(t, f) for t, f in [(0.6, 1.0), (2.5, 1.0), (0.9, 1.9), (2.2, 1.9), (-0.6, 1.0), (-2.5, 1.0), (-0.9, 1.9), (-2.2, 1.9), (math.pi / 2, 2.5)]]
skins.append(sphere("coccinelle", [red, black2],
    lambda p: 1 if p.y > 0.3 or abs(p.x) < 0.02 or near(p, dots, 0.11) else 0, segments=96, rings=48))

# --- Planète : océan bleu, continents verts et anneau ---
ocean, land, ring_mat = material("Planete_Ocean", (0.1, 0.35, 0.85), rough=0.3), material("Planete_Terre", (0.2, 0.7, 0.3)), material("Planete_Anneau", (0.95, 0.8, 0.55), rough=0.4)
planet = sphere("planete", [ocean, land, ring_mat], lambda p: 1 if noise.noise(p * 5.0) > 0.1 else 0, segments=96, rings=48)
bpy.ops.mesh.primitive_torus_add(major_radius=0.78, minor_radius=0.05, major_segments=64, minor_segments=12, rotation=(math.radians(20), 0, 0))
ring = bpy.context.active_object
ring.data.materials.append(ring_mat)
bpy.ops.object.shade_smooth()
bpy.ops.object.select_all(action="DESELECT")
ring.select_set(True)
planet.select_set(True)
bpy.context.view_layer.objects.active = planet
bpy.ops.object.join()
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
skins.append(planet)

# --- Boule disco : facettes métalliques argent, bleu et rose ---
disco_mats = [material("Disco_Argent", (0.92, 0.92, 0.97), 0.5, 0.2), material("Disco_Bleu", (0.45, 0.75, 1.0), 0.5, 0.2), material("Disco_Rose", (1.0, 0.5, 0.85), 0.5, 0.2)]
skins.append(sphere("disco", disco_mats, lambda p: random.choice([0, 0, 0, 1, 2]), ico=True, smooth=False))

# --- Éclairage et caméra pour les aperçus ---
world = bpy.data.worlds.new("Monde")
world.use_nodes = True
world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.8
scene.world = world
sun = bpy.data.objects.new("Soleil", bpy.data.lights.new("Soleil", "SUN"))
sun.data.energy = 4
sun.rotation_euler = (math.radians(50), math.radians(10), math.radians(30))
scene.collection.objects.link(sun)
cam = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
cam.data.type = "ORTHO"
cam.data.ortho_scale = 1.9
cam.location = (0, -4, 1.2)
cam.rotation_euler = (math.radians(73), 0, 0)
scene.collection.objects.link(cam)
scene.camera = cam
for engine in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT", "BLENDER_WORKBENCH"):
    try:
        scene.render.engine = engine
        break
    except TypeError:
        pass
scene.render.film_transparent = True
scene.render.resolution_x = scene.render.resolution_y = 256
scene.render.image_settings.file_format = "PNG"
scene.render.image_settings.color_mode = "RGBA"

# --- Export : un FBX par skin + son aperçu ---
for obj in skins:
    for other in skins:
        other.hide_render = other is not obj
    scene.render.filepath = os.path.join(PNG_DIR, obj.name + ".png")
    bpy.ops.render.render(write_still=True)

    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(FBX_DIR, obj.name + ".fbx"),
        use_selection=True, object_types={"MESH"},
        apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True,
        axis_forward="-Z", axis_up="Y", mesh_smooth_type="FACE")
    dims = obj.dimensions
    print(f"SKIN {obj.name}: {len(obj.data.polygons)} faces, taille {dims.x:.2f} x {dims.y:.2f} x {dims.z:.2f}")

for obj in skins:
    obj.hide_render = False
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT, "Assets", "Blender", "SkinsBoulie.blend"))
print("SKINS_DONE")
