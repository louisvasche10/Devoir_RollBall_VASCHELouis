"""Génère les sprites 9-slice des boutons (Assets/Image/UI/Boutons) d'après le design Figma « Bouton roll ball ».
Sans dépendance (zlib + struct). Lancer depuis la racine du projet : python Tools/make_buttons.py
Taille 192x192 (2x), import Unity : 200 pixels/unité, bordure {x:64, y:82, z:64, w:76}.
"""
import math
import struct
import zlib

S = 192          # taille du sprite
R = 60           # rayon des coins
BODY_H = 174     # hauteur du corps (le reste = tranche bois)
LIP = 18         # décalage de la tranche bois sous le corps
WOOD = '#5A2E14'


def rgba(h, a=1.0):
    return (int(h[1:3], 16) / 255, int(h[3:5], 16) / 255, int(h[5:7], 16) / 255, a)


def coverage(px, py, x, y, w, h, r):
    """Couverture anti-aliasée d'un rectangle arrondi au pixel (px, py)."""
    cx, cy = x + w / 2, y + h / 2
    qx = abs(px + 0.5 - cx) - (w / 2 - r)
    qy = abs(py + 0.5 - cy) - (h / 2 - r)
    d = math.hypot(max(qx, 0), max(qy, 0)) + min(max(qx, qy), 0) - r
    return min(max(0.5 - d, 0.0), 1.0)


def over(dst, src, cov):
    sr, sg, sb, sa = src
    a = sa * cov
    if a <= 0:
        return dst
    dr, dg, db, da = dst
    oa = a + da * (1 - a)
    mix = lambda s, d: (s * a + d * da * (1 - a)) / oa
    return (mix(sr, dr), mix(sg, dg), mix(sb, db), oa)


def make(path, fill, fill_a=1.0, dy=0, lip=False, stroke=None):
    rows = []
    for py in range(S):
        row = bytearray([0])
        for px in range(S):
            c = (0.0, 0.0, 0.0, 0.0)
            if lip:
                c = over(c, rgba(WOOD), coverage(px, py, 0, LIP, S, BODY_H, R))
            body = coverage(px, py, 0, dy, S, BODY_H, R)
            c = over(c, rgba(fill, fill_a), body)
            if stroke:
                sw, sa = stroke
                inner = coverage(px, py, sw, dy + sw, S - 2 * sw, BODY_H - 2 * sw, R - sw)
                c = over(c, (1, 1, 1, sa), max(body - inner, 0))
            row += bytes(round(v * 255) for v in c)
        rows.append(bytes(row))
    png = b'\x89PNG\r\n\x1a\n'
    chunk = lambda t, d: struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
    png += chunk(b'IHDR', struct.pack('>IIBBBBB', S, S, 8, 6, 0, 0, 0))
    png += chunk(b'IDAT', zlib.compress(b''.join(rows), 9))
    png += chunk(b'IEND', b'')
    open(path, 'wb').write(png)


D = 'Assets/Image/UI/Boutons/'
make(D + 'bouton_principal.png', '#1F8A4C', lip=True)
make(D + 'bouton_principal_survol.png', '#27A35C', lip=True, stroke=(8, 1.0))
make(D + 'bouton_principal_appuye.png', '#176B3B', dy=12, lip=True)
make(D + 'bouton_secondaire.png', '#0A0519', 0.72, stroke=(6, 0.55))
make(D + 'bouton_secondaire_survol.png', '#1E1538', 0.85, stroke=(8, 1.0))
make(D + 'bouton_secondaire_appuye.png', '#000000', 0.85, stroke=(6, 1.0))
make(D + 'bouton_desactive.png', '#3B3A4A')
print('ok')
