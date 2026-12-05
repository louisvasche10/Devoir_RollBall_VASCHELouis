# Modèle du canon (affût en bois, 4 roues, fût en fonte), exporté en FBX pour Unity.
# Lancement : blender -b --factory-startup -P Tools/make_canon.py -- <dossier du projet Unity>
# Le fût pointe vers +X ; l'origine est au sol, au centre de l'affût.
import bpy, math, os, sys

ROOT = sys.argv[sys.argv.index("--") + 1]
OUT_DIR = os.path.join(ROOT, "Assets", "Blender")
bpy.ops.wm.read_factory_settings(use_empty=True)


def material(name, color, metallic=0.0, roughness=0.6):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (*color, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return m


iron = material("Canon_Fonte", (0.08, 0.08, 0.1), 0.8, 0.35)
wood = material("Canon_Bois", (0.42, 0.23, 0.1))
dark_wood = material("Canon_BoisFonce", (0.22, 0.12, 0.05))
brass = material("Canon_Laiton", (0.85, 0.62, 0.2), 0.9, 0.3)
parts = []


def add(obj, mat):
    obj.data.materials.append(mat)
    bpy.ops.object.shade_smooth()
    parts.append(obj)
    return obj


# Affût : planche du dessous et deux flancs.
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.45))
base = bpy.context.object; base.scale = (1.6, 0.9, 0.2); add(base, wood)
for y in (-0.38, 0.38):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(-0.1, y, 0.8))
    side = bpy.context.object; side.scale = (1.3, 0.14, 0.55); add(side, wood)

# Roues avec moyeu en laiton.
for x in (-0.55, 0.55):
    for y in (-0.55, 0.55):
        bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.38, depth=0.16, location=(x, y, 0.38), rotation=(math.pi / 2, 0, 0))
        add(bpy.context.object, dark_wood)
        bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.1, depth=0.22, location=(x, y, 0.38), rotation=(math.pi / 2, 0, 0))
        add(bpy.context.object, brass)

# Fût : cône allongé couché sur l'axe X, avec bourrelet à la bouche et bouton à l'arrière.
bpy.ops.mesh.primitive_cone_add(vertices=32, radius1=0.42, radius2=0.3, depth=2.2, location=(0.45, 0, 1.15), rotation=(0, math.pi / 2, 0))
add(bpy.context.object, iron)
bpy.ops.mesh.primitive_torus_add(major_radius=0.32, minor_radius=0.07, location=(1.55, 0, 1.15), rotation=(0, math.pi / 2, 0))
add(bpy.context.object, iron)
bpy.ops.mesh.primitive_torus_add(major_radius=0.42, minor_radius=0.05, location=(-0.2, 0, 1.15), rotation=(0, math.pi / 2, 0))
add(bpy.context.object, brass)
bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=12, radius=0.22, location=(-0.72, 0, 1.15))
add(bpy.context.object, iron)
# Bouche noire (intérieur du fût).
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.22, depth=0.05, location=(1.6, 0, 1.15), rotation=(0, math.pi / 2, 0))
add(bpy.context.object, material("Canon_Bouche", (0.01, 0.01, 0.01), 0, 1))

bpy.ops.object.select_all(action="DESELECT")
for p in parts:
    p.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
canon = bpy.context.object
canon.name = "Canon"
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

os.makedirs(OUT_DIR, exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT_DIR, "Canon.blend"))
bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT, "Assets", "Models", "Canon.fbx"), use_selection=True,
                         apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True, mesh_smooth_type="FACE")

# Aperçu pour vérifier le modèle.
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
bpy.context.scene.collection.objects.link(cam)
cam.location = (3.2, -4.2, 2.6)
cam.rotation_euler = (math.radians(68), 0, math.radians(37))
bpy.context.scene.camera = cam
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
sun.data.energy = 4
sun.rotation_euler = (math.radians(45), 0, math.radians(30))
bpy.context.scene.collection.objects.link(sun)
world = bpy.data.worlds.new("W"); world.use_nodes = True
world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.6, 0.6, 0.7, 1)
bpy.context.scene.world = world
s = bpy.context.scene
s.render.engine = "BLENDER_EEVEE"
s.render.resolution_x = s.render.resolution_y = 384
s.render.filepath = os.path.join(os.environ.get("TEMP", "/tmp"), "canon_preview.png")
bpy.ops.render.render(write_still=True)
print("CANON_DONE", canon.dimensions)
