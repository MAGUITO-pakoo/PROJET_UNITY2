# Relevés et mesures comparatives (`MESURES.md`)

## Environnement de référence (S3 — 2026-12-20)
- **Dépôt / Branche :** `PROJET_UNITY2` (`main`)
- **Machine :** `Dell Latitude 5580 / Portable Windows 10 version 1803` — CPU `Intel(R) core(TM) i5 2.50GHz` — GPU `Nvidia MV90 128Mo` — RAM `16 Go`
- **Scène & actifs partagés :** `ballon.obj`, `pierre.obj`, `terrain.obj` (`assets/`) + `chemin_camera.txt`
- **Vérification étanchéité :** `python outils/check_etancheite.py` -> `SUCCÈS`

## Jalon S3 — Lumière, ombre, élimination (Moteur) & allocations (Unity)

| Métrique | Moteur C++ (OpenGL 3.3) | Unity 6000.4.6f1 | Notes / Méthode |
| :--- | :---: | :---: | :--- |
| **Build 2e plateforme** | — | `Web` | État du paquet généré |

## Jalon S3 — preuves Unity

1. Ouvrir `unity/` avec Unity 6000.4.6f1.
2. Ouvrir `Assets/Scenes/SampleScene.unity`.
3. Entrer en Play Mode avec le Profileur ouvert.
4. Attendre 30 secondes avec le chemin de caméra lancé sans interaction.
5. Relever `GC Reserved`, `GC Used` et `System Memory Used`.
6. Appliquer les corrections d'allocation, puis répéter exactement la même durée.
7. Exporter les traces dans `unity/mesures/`.

`ZeroAllocationMonitor` affiche l'allocation totale, son écart depuis le démarrage et son pic.
Il ne remplace pas la trace officielle Unity; aucun chiffre n'est inscrit ici sans cette trace.

## Résultat automatique attendu

- Mesure avant correction : trace `.data` ou `.raw` Unity.
- Mesure après correction : aucune allocation par image pendant le jeu.
- Build WebGL : dossier `unity/Builds/Web/` après exécution du menu `Projet/Jalon 3/Build WebGL`.

## État réel de cette machine

- Unity exact du projet : `6000.4.6f1`.
- La configuration WebGL est déclarée dans l'éditeur et dans les scripts de build.
- Aucun build et aucune mesure Profileur ne sont inscrits comme réussis tant que les fichiers bruts
  correspondants n'existent pas. Cette règle évite toute mesure inventée.