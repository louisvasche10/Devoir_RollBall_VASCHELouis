# Rend l'aperçu boutique de Boulie de base (boule de billard rouge n°3 du pack Eight-ball Rack).
# Lancement : blender -b --factory-startup -P Tools/render_billard.py -- <dossier du projet Unity>
import bpy, math, os, sys

ROOT = sys.argv[sys.argv.index("--") + 1]
PACK = os.path.join(ROOT, "Assets", "AssetUnity", "Eight-ball Rack")
OUT = os.path.join(ROOT, "Assets", "Image", "Skins", "billard.png")

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

# Modèle de la boule et sa texture (la même que le matériau ball03_albedo de Unity).
bpy.ops.import_scene.fbx(filepath=os.path.join(PACK, "Models", "ball.fbx"))
ball = next(o for o in scene.objects if o.type == "MESH")
mat = bpy.data.materials.new("Billard3")
mat.use_nodes = True
nodes = mat.node_tree.nodes
tex = nodes.new("ShaderNodeTexImage")
tex.image = bpy.data.images.load(os.path.join(PACK, "Textures", "ball03_albedo.psd"))
bsdf = nodes.get("Principled BSDF")
bsdf.inputs["Roughness"].default_value = 0.25
mat.node_tree.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
ball.data.materials.clear()
ball.data.materials.append(mat)
bpy.ops.object.select_all(action="DESELECT")
ball.select_set(True)
bpy.context.view_layer.objects.active = ball
bpy.ops.object.shade_smooth()

# Recentre et met la boule à 1 m de diamètre, comme les autres aperçus.
bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")
ball.location = (0, 0, 0)
scale = 1.0 / max(ball.dimensions)
ball.scale = [s * scale for s in ball.scale]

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
cam.location = (0, -4, 0)
cam.rotation_euler = (math.radians(90), 0, 0)
scene.collection.objects.link(cam)
scene.camera = cam
scene.render.engine = "BLENDER_EEVEE"
scene.render.film_transparent = True
scene.render.resolution_x = scene.render.resolution_y = 256
scene.render.image_settings.file_format = "PNG"
scene.render.image_settings.color_mode = "RGBA"


def white_in_center(path):
    """Quantité de blanc au centre de l'image : le rond du 3 doit être face à la caméra."""
    img = bpy.data.images.load(path)
    w, h = img.size
    px = img.pixels[:]
    total = 0
    for y in range(h // 3, 2 * h // 3, 4):
        for x in range(w // 3, 2 * w // 3, 4):
            i = (y * w + x) * 4
            if px[i] > 0.8 and px[i + 1] > 0.8 and px[i + 2] > 0.8:
                total += 1
    bpy.data.images.remove(img)
    return total


# Essaie plusieurs orientations et garde celle qui montre le mieux le 3.
best = (-1, None)
tmp = OUT.replace(".png", "_test.png")
for tilt in (-60, -30, 0, 30, 60):
    for turn in range(0, 360, 30):
        ball.rotation_euler = (math.radians(tilt), 0, math.radians(turn))
        scene.render.filepath = tmp
        bpy.ops.render.render(write_still=True)
        score = white_in_center(tmp)
        if score > best[0]:
            best = (score, (tilt, turn))
os.remove(tmp)

tilt, turn = best[1]
ball.rotation_euler = (math.radians(tilt), 0, math.radians(turn))
scene.render.filepath = OUT
bpy.ops.render.render(write_still=True)

# Le modèle importé est en miroir : on retourne l'image pour que le 3 soit à l'endroit.
img = bpy.data.images.load(OUT)
w, h = img.size
px = list(img.pixels)
flipped = []
for y in range(h):
    row = px[y * w * 4:(y + 1) * w * 4]
    for x in range(w - 1, -1, -1):
        flipped += row[x * 4:x * 4 + 4]
img.pixels = flipped
img.save()
print("BILLARD_DONE", best)
