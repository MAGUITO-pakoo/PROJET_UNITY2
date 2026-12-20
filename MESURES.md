# Relevés et mesures comparatives (`MESURES.md`)

## Environnement de référence (S3 — 2026-12-20)
- **Dépôt / Branche :** `PROJET_UNITY2` (`main`)
- **Machine :** `Dell Latitude 5580 / Portable Windows 10 version 1803` — CPU `Intel(R) core(TM) i5 2.50GHz` — GPU `Nvidia MV90 128Mo` — RAM `16 Go`
- **Scène & actifs partagés :** `ballon.obj`, `pierre.obj`, `terrain.obj` (`assets/`) + `chemin_camera.txt`
- **Vérification étanchéité :** `python outils/check_etancheite.py` -> `SUCCÈS`

## Jalon S3 — Lumière, ombre, élimination (Moteur) & allocations (Unity)

| Métrique | Moteur C++ (OpenGL 3.3) | Unity 6000.3 | Notes / Méthode |
| :--- | :---: | :---: | :--- |
| **Build 2e plateforme** | — | `Web` | État du paquet généré |