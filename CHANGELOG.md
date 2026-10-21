# Historique du prototype alpha Verdélia 2D / 2,5D

Numérotation introduite le 21 octobre 2026 pour la publication GitHub.
Cette branche du projet est présentée comme un prototype alpha ;
[la suite en vraie 3D est disponible ici](https://github.com/Aloxx08/Verdelia-3D).
Le tag technique v0.2.0 est conservé pour préserver l'archive déjà publiée.
Les étapes antérieures sont reconstituées à partir de `PROJECT.md` et du guide.
Elles ne sont pas d'anciennes publications GitHub. Les anciens états du code
n'étant pas conservés, seuls l'état actuel et son exécutable sont archivés.
Les versions anciennes V1/V2/V3 mentionnées dans PROJECT.md ne correspondent
pas aux nouveaux numéros ci-dessous.

## Alpha 0.2.0 — Village vivant et rendu accéléré (état actuel)

Étapes réalisées après la refonte de l'interface :

1. Habitants animés, tenues selon les époques, animaux, oiseaux, rencontres
   et petites scènes de village. Les acteurs restent décoratifs.
2. Parcours contournant les obstacles, actualisés après construction.
3. Optimisation du rendu logiciel : cache du terrain, des sprites et des
   ressources ; limitation du travail hors champ et des allocations.
4. Rendu OpenGL matériel, textures et interface réutilisées, avec retour
   automatique au rendu logiciel et option `--software`.
5. Mesures et vérifications documentées dans PROJECT.md ; consolidation de
   la vision, des règles, des limites et des résultats obtenus.
6. Mise en place du dépôt privé, de la numérotation et de l'archive Windows.

Dernière validation documentée : 79 contrôles automatisés (31 simulation,
17 interface, 17 ambiance et 14 GPU). Des travaux plus récents sont décrits
dans le guide courant et les sources, notamment les tenues et mesures de
cadence ; aucune nouvelle validation n'est revendiquée pour la publication.

## 0.1.2 — Interface desktop (étape historique)

- Barre de statistiques compacte, onglets Construction / Recherche,
  miniatures, inspection et bandeau contextuel.
- Typographie, palette et disposition remaniées pour un jeu de gestion PC.
- Contrôles de petite fenêtre et d'interaction.

## 0.1.1 — Architecture et icône (étape historique)

- Bâtiments originaux plus détaillés pour huit époques et sept familles.
- Matières, accessoires, toitures, ombres et sélection des parties visibles.
- Icône représentant l'évolution de l'habitat, intégrée à l'application.

## 0.1.0 — Prototype isométrique (étape historique)

- Application Windows Forms, construction et simulation économique.
- Population, argent, savoir, énergie, pollution, bien-être et recherches.
- Huit époques, carte de 24 × 24 et sauvegardes XML avec récupération.

Les étapes 0.1.0, 0.1.1 et 0.1.2 n'ont pas de tag ni de téléchargement
reconstruit. Leur contenu est conservé dans l'historique documentaire.

## Versions suivantes

Une correction autorisée pourra donner 0.2.1 ; un ensemble de fonctionnalités
pourra donner 0.3.0. Chaque livraison devra avoir ses propres notes, un tag
sur le code réellement livré et une archive correspondante. Aucun ajout au
jeu n'est autorisé par ces simples exemples de numérotation.

