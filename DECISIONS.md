## Decisions

* Deuxieme plateforme d'export: web

# Liste d'interaction sur la scene

* le joueur frappe la balle
* le joueur deplace les pierres et definit les buts.
* 


## ADR-003 — Priorisation du volet Unity (ANI-PJ-4087) tout en gardant la parité S3
- **Date :** 2026-12
- **Contexte :** Échange avec l'enseignant demandant de prioriser Unity, tout en maintenant les jalons du dépôt commun (`ANI-PJ-4077` / `ANI-PJ-4087`).
- **Options :** (a) Abandonner le moteur C++ ; (b) Maintenir `moteur/rhi/gl/` minimal et étanche avec mesures partagées ; (c) Dupliquer des actifs distincts par moteur.
- **Décision :** Option (b) — réutiliser `assets/` et `chemin_camera.txt`, garder l'étanchéité vérifiée par `outils/check_etancheite.py`.
- **Conséquence :** Le binôme A sécurise shader/GC/builds Unity et la passe ombre + culling C++ ; le binôme B gère scène/caméra/interactions.

## ADR-004 — Shadow Map 2D et Frustum Culling AABB (S3)
- **Date :** 2026-12-20
- **Contexte :** Ajouter lumière directionnelle, ombre portée et mesure du gain d'élimination sans exposer `GL/*` hors de `moteur/rhi/gl/`.
- **Décision :** FBO profondeur `1024x1024` (`DEPTH_COMPONENT24`, biais adaptatif dans `moteur/rhi/gl/`) et test AABB contre les 6 plans du frustum dans `moteur/scene/`.
- **Conséquence :** Contrôle `check_etancheite.py` au vert ; gain consigné dans `MESURES.md`.