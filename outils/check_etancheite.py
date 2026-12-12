#!/usr/bin/env python3
"""Vérifie l'étanchéité du rendu OpenGL : aucun en-tête ou appel GL hors de moteur/rhi/gl/."""

from pathlib import Path
import re
import sys

RACINE_PROJET = Path(__file__).resolve().parent.parent
DOSSIER_MOTEUR = RACINE_PROJET / "moteur"
DOSSIER_GL_AUTORISE = (DOSSIER_MOTEUR / "rhi" / "gl").resolve()

EXTENSIONS_CODE = {".h", ".hpp", ".hxx", ".hh", ".c", ".cpp", ".cxx", ".cc", ".inl"}

# Motifs ciblant les inclusions d'en-têtes GL et les appels de fonctions OpenGL (ex: glClear, glGenBuffers...)
MOTIF_INCLUDE_GL = re.compile(
    r'#\s*include\s*[<"](?:.*/)?(?:gl|glad|glfw|glext|wglext|glxext)\.h[>"]',
    re.IGNORECASE,
)
MOTIF_APPEL_GL = re.compile(r"\bgl[A-Z][A-Za-z0-9_]*\s*\(")


def est_dans_gl_autorise(fichier: Path) -> bool:
    fichier_resolu = fichier.resolve()
    return DOSSIER_GL_AUTORISE == fichier_resolu or DOSSIER_GL_AUTORISE in fichier_resolu.parents


def analyser_fichier(fichier: Path) -> list[str]:
    violations: list[str] = []
    try:
        lignes = fichier.read_text(encoding="utf-8", errors="replace").splitlines()
    except OSError as exc:
        return [f"{fichier}: impossible de lire le fichier ({exc})"]

    rel = fichier.relative_to(RACINE_PROJET)
    for num_ligne, ligne in enumerate(lignes, start=1):
        if MOTIF_INCLUDE_GL.search(ligne):
            violations.append(
                f"{rel}:{num_ligne} -> inclusion OpenGL interdite hors de moteur/rhi/gl/ : {ligne.strip()}"
            )
        if MOTIF_APPEL_GL.search(ligne):
            violations.append(
                f"{rel}:{num_ligne} -> appel fonction OpenGL interdit hors de moteur/rhi/gl/ : {ligne.strip()}"
            )

    return violations


def main() -> int:
    if not DOSSIER_MOTEUR.exists():
        print("OK : dossier 'moteur/' absent pour le moment (rien à contrôler).", flush=True)
        return 0

    toutes_violations: list[str] = []

    for fichier in DOSSIER_MOTEUR.rglob("*"):
        if not fichier.is_file():
            continue
        if fichier.suffix.lower() not in EXTENSIONS_CODE:
            continue
        if est_dans_gl_autorise(fichier):
            continue
        toutes_violations.extend(analyser_fichier(fichier))

    if toutes_violations:
        print("ÉCHEC : violation d'étanchéité OpenGL détectée hors de moteur/rhi/gl/ :", flush=True)
        for v in toutes_violations:
            print(f"  - {v}", flush=True)
        return 1

    print(
        "SUCCÈS : étanchéité OpenGL validée (aucun en-tête ou appel GL hors de moteur/rhi/gl/).",
        flush=True,
    )
    return 0


if __name__ == "__main__":
    sys.exit(main())