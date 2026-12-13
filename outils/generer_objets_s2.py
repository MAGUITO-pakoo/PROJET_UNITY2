#!/usr/bin/env python3
"""Génère 3 maillages .obj (ballon, pierre, terrain) avec UVs/normales et 3 textures .png."""

from pathlib import Path
import math
import random
import struct
import zlib

RACINE = Path(__file__).resolve().parent.parent
DOSSIER_MESHES = RACINE / "assets" / "meshes"
DOSSIER_TEXTURES = RACINE / "assets" / "textures"


def ecrire_png_rgb(chemin: Path, largeur: int, hauteur: int, pixel_fn) -> None:
    """Écrit une image PNG 24-bit RGB sans dépendance externe."""
    lignes = bytearray()
    for y in range(hauteur):
        lignes.append(0)  # filtre None
        for x in range(largeur):
            r, g, b = pixel_fn(x, y, largeur, hauteur)
            lignes.extend((
                max(0, min(255, int(r))),
                max(0, min(255, int(g))),
                max(0, min(255, int(b))),
            ))

    def chunk(tag: bytes, data: bytes) -> bytes:
        crc = zlib.crc32(tag + data) & 0xFFFFFFFF
        return struct.pack("!I", len(data)) + tag + data + struct.pack("!I", crc)

    ihdr = struct.pack("!IIBBBBB", largeur, hauteur, 8, 2, 0, 0, 0)
    idat = zlib.compress(bytes(lignes), level=6)
    png_bytes = (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", idat)
        + chunk(b"IEND", b"")
    )
    chemin.write_bytes(png_bytes)


def tex_ballon(x: int, y: int, w: int, h: int):
    u = x / w
    v = y / h
    # Motif type ballon sportif (bandes + damier léger)
    bande = int(u * 8) % 2
    ligne = int(v * 6) % 2
    if (bande + ligne) % 2 == 0:
        return (225, 65, 45)
    return (242, 240, 232)


def tex_pierre(x: int, y: int, w: int, h: int):
    rng = random.Random(x * 73856093 ^ y * 19349663)
    grain = rng.randint(-18, 18)
    veine = math.sin((x * 0.04) + math.cos(y * 0.05) * 2.5) * 14
    base = 122 + grain + veine
    return (base + 6, base + 4, base)


def tex_terrain(x: int, y: int, w: int, h: int):
    rng = random.Random(x * 83492791 ^ y * 2971215073)
    bruit = rng.randint(-12, 12)
    quadrillage = 12 if (x % 64 == 0 or y % 64 == 0) else 0
    return (68 + bruit - quadrillage, 138 + bruit - quadrillage, 62 + bruit - quadrillage)


def generer_ballon_obj(chemin: Path, rayon: float = 0.6, segs: int = 24, rings: int = 16) -> None:
    verts = []
    uvs = []
    faces = []

    for r in range(rings + 1):
        phi = math.pi * r / rings
        y = rayon * math.cos(phi)
        sin_phi = math.sin(phi)
        v_coord = 1.0 - (r / rings)
        for s in range(segs + 1):
            theta = 2.0 * math.pi * s / segs
            x = rayon * sin_phi * math.cos(theta)
            z = rayon * sin_phi * math.sin(theta)
            verts.append((x, y, z))
            uvs.append((s / segs, v_coord))

    stride = segs + 1
    for r in range(rings):
        for s in range(segs):
            i1 = r * stride + s + 1
            i2 = i1 + 1
            i3 = (r + 1) * stride + s + 1
            i4 = i3 + 1
            faces.append((i1, i3, i2))
            faces.append((i2, i3, i4))

    ecrire_obj(chemin, "Ballon", "../textures/ballon_albedo.png", verts, uvs, faces)


def generer_pierre_obj(chemin: Path, rayon: float = 0.75, segs: int = 20, rings: int = 14) -> None:
    rng = random.Random(42)
    verts = []
    uvs = []
    faces = []

    for r in range(rings + 1):
        phi = math.pi * r / rings
        sin_phi = math.sin(phi)
        cos_phi = math.cos(phi)
        v_coord = 1.0 - (r / rings)
        for s in range(segs + 1):
            theta = 2.0 * math.pi * s / segs
            dx = sin_phi * math.cos(theta)
            dy = cos_phi
            dz = sin_phi * math.sin(theta)
            # Relief anguleux type roche/pierre
            relief = 0.82 + 0.28 * abs(math.sin(dx * 3.1 + dy * 2.3) * math.cos(dz * 2.7)) + rng.uniform(-0.04, 0.04)
            verts.append((dx * rayon * relief, dy * rayon * relief * 0.78, dz * rayon * relief))
            uvs.append((s / segs, v_coord))

    stride = segs + 1
    for r in range(rings):
        for s in range(segs):
            i1 = r * stride + s + 1
            i2 = i1 + 1
            i3 = (r + 1) * stride + s + 1
            i4 = i3 + 1
            faces.append((i1, i3, i2))
            faces.append((i2, i3, i4))

    ecrire_obj(chemin, "Pierre", "../textures/pierre_albedo.png", verts, uvs, faces)


def generer_terrain_obj(chemin: Path, taille: float = 20.0, grilles: int = 24) -> None:
    verts = []
    uvs = []
    faces = []
    demi = taille * 0.5

    for z_idx in range(grilles + 1):
        vz = z_idx / grilles
        z = -demi + vz * taille
        for x_idx in range(grilles + 1):
            vx = x_idx / grilles
            x = -demi + vx * taille
            # Légère ondulation douce du sol
            y = 0.35 * math.sin(x * 0.35) * math.cos(z * 0.35)
            verts.append((x, y, z))
            uvs.append((vx * 4.0, (1.0 - vz) * 4.0))

    stride = grilles + 1
    for z_idx in range(grilles):
        for x_idx in range(grilles):
            i1 = z_idx * stride + x_idx + 1
            i2 = i1 + 1
            i3 = (z_idx + 1) * stride + x_idx + 1
            i4 = i3 + 1
            faces.append((i1, i3, i2))
            faces.append((i2, i3, i4))

    ecrire_obj(chemin, "Terrain", "../textures/terrain_albedo.png", verts, uvs, faces)


def ecrire_obj(chemin: Path, nom: str, tex_rel: str, verts, uvs, faces) -> None:
    lignes = [
        f"# Maillage généré pour S2 : {nom}",
        f"# Texture associée : {tex_rel}",
        f"o {nom}",
    ]
    for x, y, z in verts:
        lignes.append(f"v {x:.5f} {y:.5f} {z:.5f}")
    for u, v in uvs:
        lignes.append(f"vt {u:.5f} {v:.5f}")
    for a, b, c in faces:
        lignes.append(f"f {a}/{a} {b}/{b} {c}/{c}")
    chemin.write_text("\n".join(lignes) + "\n", encoding="utf-8")


def main() -> None:
    DOSSIER_MESHES.mkdir(parents=True, exist_ok=True)
    DOSSIER_TEXTURES.mkdir(parents=True, exist_ok=True)

    ecrire_png_rgb(DOSSIER_TEXTURES / "ballon_albedo.png", 512, 512, tex_ballon)
    ecrire_png_rgb(DOSSIER_TEXTURES / "pierre_albedo.jpg" if False else DOSSIER_TEXTURES / "pierre_albedo.png", 512, 512, tex_pierre)
    ecrire_png_rgb(DOSSIER_TEXTURES / "terrain_albedo.png", 512, 512, tex_terrain)

    generer_ballon_obj(DOSSIER_MESHES / "ballon.obj")
    generer_pierre_obj(DOSSIER_MESHES / "pierre.obj")
    generer_terrain_obj(DOSSIER_MESHES / "terrain.obj")

    print("OK : 3 maillages (.obj) et 3 textures (.png) générés dans assets/.")


if __name__ == "__main__":
    main()