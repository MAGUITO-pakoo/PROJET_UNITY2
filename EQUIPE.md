# Équipe et répartition des modules

## Membres
- **Membre 1 :** `KAMDEM Kevin` — Matricule : `23P006`
- **Membre 2 :** `MAGUITO PAKOO SUZI` — Matricule : `23P025`

## Volet Moteur — ANI-PJ-4077 (C++ / Jenga / NKWindow / NKEvent / NKMath / OpenGL 3.3)
- **`KAMDEM Kevin` :**
  - Abstraction `moteur/rhi/` et implémentation `moteur/rhi/gl/` (contexte OpenGL 3.3, chargement des fonctions, nuanceurs, ombre portée par lumière directionnelle).
  - Mesure et affichage du budget d'une image (temps CPU et GPU).
- **`MAGUITO PAKOO SUZI` :**
  - Caméra libre, lecture de `chemin_camera.txt`, chargement des maillages/matériaux/textures, arbre de scène et élimination hors volume de vue (*frustum culling*) avec mesure du gain.
  - Désignation par rayon (*raycasting*), ramassage d'objets et script de vérification d'étanchéité (`outils/`).

## Volet Unity — ANI-PJ-4087 (Unity 6000.3 / C#)
- **`KAMDEM Kevin` :**
  - Nuanceur écrit par l'équipe, optimisation du rendu et suppression des allocations par image pendant le jeu (traces profileur avant/après).
  - Builds Windows et deuxième plateforme (`[Web / Android]`).
- **`MAGUITO PAKOO SUZI` :**
  - Scène originale (découpage et chargement additif de scène), entrées par actions (*Input System*), rejeu de `chemin_camera.txt` et interaction désigner/ramasser.
  - Organisation des tests à l'aveugle (3 testeurs) et relevés comparatifs.

## Livrables communs
- Conception de la scène (croquis, liste d'objets, interaction), `README.md`, `DECISIONS.md`, `MESURES.md`, `COMPARAISON.md`, `CREDITS.md`, `RAPPORT.md`, `chemin_camera.txt`, release `v1.0` et vidéo de 3 à 5 minutes.
- Journaux individuels : `journal/[MATRICULE_1].md` et `journal/[MATRICULE_2].md`.