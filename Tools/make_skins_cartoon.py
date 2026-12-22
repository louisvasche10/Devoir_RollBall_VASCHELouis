# Skins de Boulie en style cartoon : couleurs franches, motifs nets, contour brun (#3B1E0C, celui de l'UI).
# Le contour est une coque retournée (sphère un peu plus grande, normales vers l'intérieur) jointe au maillage :
# Unity l'affiche sans shader spécial ; son matériau « Contour » est remplacé par un Unlit (menu Boulie > Contour skins).
# Lancer dans Blender (MCP ou console) : ONLY = None ou ["boule03", ...] ; exec(open(".../Tools/make_skins_cartoon.py").read())
# Écrit : Assets/Resources/Skins/<skin>.fbx et Assets/Image/Skins/<skin>.png (aperçu boutique 256 px).
import bpy, bmesh, math, os, random
from mathutils import Matrix, Vector, noise

ROOT = r"C:/Github/Devoir/Devoir_RollBall/Assets"
SKINS = os.path.join(ROOT, "Resources", "Skins")
PREVIEWS = os.path.join(ROOT, "Image", "Skins")
FONT = os.path.join(ROOT, "TextMesh Pro", "Resources", "Fonts & Materials", "DynaPuff", "static", "DynaPuff-Bold.ttf")
R = 0.5  # rayon du collider de Boulie
INK = (0.044, 0.013, 0.004)  # #3B1E0C en linéaire
WHITE = (1.0, 0.96, 0.88)


def reset():
    bpy.ops.wm.read_homefile(use_empty=True)
    s = bpy.context.scene
    try:
        s.render.engine = "BLENDER_EEVEE_NEXT"
    except TypeError:
        s.render.engine = "BLENDER_EEVEE"
    s.render.resolution_x = s.render.resolution_y = 256
    s.render.film_transparent = True
    s.view_settings.view_transform = "Standard"
    w = bpy.data.worlds.new("W")
    w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (1, 0.97, 0.92, 1)
    w.node_tree.nodes["Background"].inputs[1].default_value = 0.28
    s.world = w
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy = 3.4
    sun.rotation_euler = (math.radians(55), math.radians(-10), math.radians(-30))
    s.collection.objects.link(sun)
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
    cam.data.lens = 70
    cam.location = (0, -3.4, 0.35)
    cam.rotation_euler = (math.radians(84), 0, 0)
    s.collection.objects.link(cam)
    s.camera = cam


def mat(name, color, rough=0.3, metal=0.0, emit=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*color, 1)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal
    if emit:
        b.inputs["Emission Color"].default_value = (*color, 1)
        b.inputs["Emission Strength"].default_value = emit
    m.diffuse_color = (*color, 1)
    m.use_backface_culling = True
    return m


def link(name, me):
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return o


# Sphère dont chaque face prend le matériau pick(direction). cuts = plans (normale, d) : le bord d'un rond
# ou d'une bande tombe exactement sur une arête, sans escalier.
def ball(name, mats, pick, cuts=(), seg=192, rings=96, ico=False):
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    if ico:
        bmesh.ops.create_icosphere(bm, subdivisions=3, radius=R)
    else:
        bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=rings, radius=R)
    for n, d in cuts:
        n = Vector(n).normalized()
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=n * d * R, plane_no=n)
    for f in bm.faces:
        f.material_index = pick(f.calc_center_median().normalized())
        f.smooth = not ico
    bm.to_mesh(me)
    bm.free()
    for m in mats:
        me.materials.append(m)
    return link(name, me)


# Rond sur la sphère : direction d, rayon angulaire a (radians). Renvoie (test, plan de découpe).
def spot(d, a):
    d = Vector(d).normalized()
    c = math.cos(a)
    return (lambda v: v.dot(d) > c), (d, c)


# Chiffre DynaPuff collé sur la sphère, face à la direction d.
def label(text, d, size, m):
    d = Vector(d).normalized()
    cu = bpy.data.curves.new("t", "FONT")
    cu.body = text
    cu.font = bpy.data.fonts.load(FONT, check_existing=True)
    cu.align_x = "CENTER"
    cu.align_y = "CENTER"
    cu.size = size
    tmp = link("tmp", cu)
    me = bpy.data.meshes.new_from_object(tmp.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(tmp)
    rot = d.to_track_quat("Z", "Y").to_matrix()
    bm = bmesh.new()
    bm.from_mesh(me)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=2, use_grid_fill=True)
    for v in bm.verts:
        v.co = ((rot @ v.co) + d * R).normalized() * (R * 1.01)
    bm.to_mesh(me)
    bm.free()
    me.materials.append(m)
    return link("t", me)


def flip(bm):
    for f in bm.faces:
        f.smooth = True
    bmesh.ops.reverse_faces(bm, faces=bm.faces[:])


def hull():
    me = bpy.data.meshes.new("contour")
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=64, v_segments=32, radius=R * 1.06)
    flip(bm)
    bm.to_mesh(me)
    bm.free()
    me.materials.append(mat("Contour", INK, rough=1.0))
    return link("contour", me)


def torus(major, minor, m, tilt, inverted=False):
    me = bpy.data.meshes.new("anneau")
    bm = bmesh.new()
    seg, ring = 96, 16
    verts = [[bm.verts.new(Vector(((major + minor * math.cos(b)) * math.cos(a), (major + minor * math.cos(b)) * math.sin(a), minor * math.sin(b))))
              for b in [j * 2 * math.pi / ring for j in range(ring)]] for a in [i * 2 * math.pi / seg for i in range(seg)]]
    for i in range(seg):
        for j in range(ring):
            bm.faces.new((verts[i][j], verts[(i + 1) % seg][j], verts[(i + 1) % seg][(j + 1) % ring], verts[i][(j + 1) % ring]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    for f in bm.faces:
        f.smooth = True
    if inverted:
        bmesh.ops.reverse_faces(bm, faces=bm.faces[:])
    bmesh.ops.rotate(bm, verts=bm.verts[:], cent=(0, 0, 0), matrix=Matrix.Rotation(math.radians(tilt), 3, "X"))
    bm.to_mesh(me)
    bm.free()
    me.materials.append(m)
    return link("anneau", me)


# Aperçu : contours à part et sans ombre ; puis tout est joint en un seul maillage pour Unity.
def finish(o, parts, outlines, name):
    for h in outlines:
        h.visible_shadow = False
    s = bpy.context.scene
    s.render.filepath = os.path.join(PREVIEWS, name + ".png")
    bpy.ops.render.render(write_still=True)
    objs = [o] + parts + outlines
    with bpy.context.temp_override(active_object=o, selected_editable_objects=objs, selected_objects=objs, object=o):
        bpy.ops.object.join()
    o.name = name
    # Seul maillage de la scène : pas besoin de sélection (le contexte du MCP n'a pas selected_objects).
    bpy.ops.export_scene.fbx(filepath=os.path.join(SKINS, name + ".fbx"), object_types={"MESH"},
                             apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
    print(name, len(o.data.polygons), "faces", [m.name for m in o.data.materials])


BILLARD = {1: (1.0, 0.72, 0.02), 2: (0.03, 0.2, 0.85), 3: (0.86, 0.04, 0.03), 4: (0.38, 0.08, 0.7),
           5: (1.0, 0.38, 0.02), 6: (0.02, 0.5, 0.15), 7: (0.5, 0.06, 0.04), 8: (0.03, 0.025, 0.035)}


def billiard(n):
    name = "boule%02d" % n
    reset()
    color, white, ink = mat("Boule%d" % n, BILLARD[n if n <= 8 else n - 8], 0.22), mat("Blanc", WHITE, 0.25), mat("Encre", INK, 0.6)
    d1, d2 = 0.84, 0.865
    cuts = [((0, s, 0), v) for s in (1, -1) for v in (d1, d2)]
    if n > 8:
        cuts += [((0, 0, s), v) for s in (1, -1) for v in (0.40, 0.425)]

    def pick(c):
        if abs(c.y) > d2:
            return 1
        if abs(c.y) > d1:
            return 2
        if n > 8:
            return 0 if abs(c.z) < 0.40 else 2 if abs(c.z) < 0.425 else 1
        return 0
    o = ball(name, [color, white, ink], pick, cuts)
    size = 0.34 if n < 10 else 0.27
    finish(o, [label(str(n), (0, -1, 0), size, ink), label(str(n), (0, 1, 0), size, ink)], [hull()], name)


def bowling():
    reset()
    holes = [spot(Vector((x, -math.sqrt(1 - x * x - z * z), z)), 0.13) for x, z in [(-0.2, 0.62), (0.2, 0.62), (0, 0.25)]]
    o = ball("bowling", [mat("BowlingBleu", (0.04, 0.12, 0.65), 0.15), mat("BowlingViolet", (0.42, 0.08, 0.75), 0.15), mat("Trou", INK, 0.9)],
             lambda c: 2 if any(t(c) for t, _ in holes) else 1 if noise.noise(c * 2.5) > 0.15 else 0,
             [p for _, p in holes], seg=256, rings=128)
    finish(o, [], [hull()], "bowling")


def tennis():
    reset()
    o = ball("tennis", [mat("TennisJaune", (0.8, 0.98, 0.08), 0.8), mat("TennisCouture", (1, 1, 0.97), 0.7)],
             lambda c: 1 if abs(c.z - 0.62 * math.sin(2 * math.atan2(c.y, c.x))) < 0.07 else 0, seg=256, rings=128)
    finish(o, [], [hull()], "tennis")


def snow():
    reset()
    o = ball("neige", [mat("Neige", (0.95, 0.97, 1.0), 0.8), mat("NeigeBleu", (0.62, 0.82, 1.0), 0.8)],
             lambda c: 1 if noise.noise(c * 3.0) > 0.25 else 0, seg=256, rings=128)
    finish(o, [], [hull()], "neige")


def eye():
    reset()
    iris, iris_cut = spot((0, -1, 0), math.acos(0.80))
    ring, ring_cut = spot((0, -1, 0), math.acos(0.78))
    pupil, pupil_cut = spot((0, -1, 0), math.acos(0.94))
    shine, shine_cut = spot((0.22, -1, 0.22), 0.07)
    mats = [mat("BlancOeil", WHITE, 0.2), mat("Veine", (0.85, 0.08, 0.06), 0.4), mat("Iris", (0.1, 0.55, 1.0), 0.2), mat("Encre", INK, 0.3)]

    def pick(c):
        if shine(c):
            return 0
        if pupil(c):
            return 3
        if iris(c):
            return 2
        if ring(c):
            return 3
        return 1 if c.y > -0.3 and abs(noise.noise(c * 9)) < 0.035 else 0
    o = ball("oeil", mats, pick, [iris_cut, ring_cut, pupil_cut, shine_cut], seg=256, rings=128)
    finish(o, [], [hull()], "oeil")


def lava():
    reset()
    o = ball("lave", [mat("Roche", (0.16, 0.07, 0.09), 0.9), mat("Lave", (1.0, 0.45, 0.04), emit=4)],
             lambda c: 1 if abs(noise.noise(c * 3.5)) < 0.09 else 0, seg=256, rings=128)
    finish(o, [], [hull()], "lave")


def gold():
    reset()
    shine, cut = spot((-0.35, -1, 0.45), 0.12)
    o = ball("or", [mat("Or", (1.0, 0.62, 0.05), 0.2, metal=0.3), mat("Reflet", (1, 0.97, 0.85), 0.1, emit=1.5)],
             lambda c: 1 if shine(c) else 0, [cut])
    finish(o, [], [hull()], "or")


def cosmic8():
    reset()
    violet = mat("Huit", (0.3, 0.03, 0.7), 0.4)
    mats = [mat("Cosmos", (0.04, 0.01, 0.1), 0.15), mat("Nebuleuse", (0.38, 0.06, 0.65), emit=1.0),
            mat("Etoile", (0.9, 0.97, 1.0), emit=6), mat("Blanc", WHITE, 0.25), mat("Encre", INK, 0.6)]

    def pick(c):
        if c.y < -0.865:
            return 3
        if c.y < -0.84:
            return 4
        if noise.noise(c * 40) > 0.62:
            return 2
        return 1 if noise.noise(c * 2.2 + Vector((5, 5, 5))) > 0.35 else 0
    o = ball("cosmique8", mats, pick, [((0, -1, 0), 0.84), ((0, -1, 0), 0.865)], seg=256, rings=128)
    finish(o, [label("8", (0, -1, 0), 0.34, violet)], [hull()], "cosmique8")


def watermelon():
    reset()
    o = ball("pasteque", [mat("PastClair", (0.42, 0.82, 0.18), 0.3), mat("PastFonce", (0.03, 0.36, 0.09), 0.3)],
             lambda c: 1 if math.sin(math.atan2(c.y, c.x) * 8 + math.sin(c.z * 7) * 0.9) > 0.2 else 0, seg=256, rings=128)
    finish(o, [], [hull()], "pasteque")


def basket():
    reset()
    o = ball("basket", [mat("BasketOrange", (1.0, 0.42, 0.05), 0.75), mat("Encre", INK, 0.6)],
             lambda c: 1 if abs(c.x) < 0.04 or abs(c.z) < 0.04 or abs(abs(c.y) - (0.72 - 0.25 * c.x * c.x)) < 0.045 else 0,
             [((1, 0, 0), 0.04), ((1, 0, 0), -0.04), ((0, 0, 1), 0.04), ((0, 0, 1), -0.04)], seg=256, rings=128)
    finish(o, [], [hull()], "basket")


def ladybug():
    reset()

    def on(t, f):
        return Vector((math.sin(f) * math.cos(t), math.cos(f), math.sin(f) * math.sin(t)))
    dots = [spot(on(t, f), 0.26) for t, f in [(0.9, 2.3), (2.25, 2.3), (0.55, 1.75), (2.6, 1.75), (1.1, 1.3), (2.05, 1.3), (-1.0, 2.0), (-2.15, 2.0), (-1.57, 2.75)]]
    o = ball("coccinelle", [mat("CoccRouge", (0.93, 0.07, 0.04), 0.28), mat("CoccNoir", INK, 0.4)],
             lambda c: 1 if c.y > 0.55 or abs(c.x) < 0.035 or any(t(c) for t, _ in dots) else 0,
             [((0, 1, 0), 0.55), ((1, 0, 0), 0.035), ((1, 0, 0), -0.035)] + [p for _, p in dots])
    finish(o, [], [hull()], "coccinelle")


def planet():
    reset()
    o = ball("planete", [mat("PlaneteOcean", (0.05, 0.35, 0.95), 0.3), mat("PlaneteTerre", (0.15, 0.75, 0.2), 0.4)],
             lambda c: 1 if noise.noise(c * 2.5) > 0.1 else 0, seg=256, rings=128)
    gold_ring = mat("PlaneteAnneau", (1.0, 0.78, 0.35), 0.35)
    finish(o, [torus(0.78, 0.05, gold_ring, 20)], [hull(), torus(0.78, 0.068, mat("Contour", INK, 1.0), 20, inverted=True)], "planete")


def disco():
    reset()
    random.seed(7)
    mats = [mat("DiscoArgent", (0.92, 0.92, 0.97), 0.2, metal=0.6), mat("DiscoBleu", (0.35, 0.75, 1.0), 0.2, metal=0.5),
            mat("DiscoRose", (1.0, 0.4, 0.85), 0.2, metal=0.5)]
    o = ball("disco", mats, lambda c: random.choice([0, 0, 0, 1, 2]), ico=True)
    finish(o, [], [hull()], "disco")


BUILDERS = {"boule%02d" % n: (lambda n=n: billiard(n)) for n in range(1, 16)}
BUILDERS.update(bowling=bowling, tennis=tennis, neige=snow, oeil=eye, lave=lava, **{"or": gold}, cosmique8=cosmic8,
                pasteque=watermelon, basket=basket, coccinelle=ladybug, planete=planet, disco=disco)

for skin in (globals().get("ONLY") or BUILDERS):
    BUILDERS[skin]()
