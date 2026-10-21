# Verdélia — Prototype alpha 2D / 2,5D

Prototype alpha desktop Windows de construction et de gestion en vue isométrique.
Développez une communauté de la Préhistoire à l'époque contemporaine :
population, argent, savoir, énergie, pollution et bien-être.

## Continuer vers Verdélia 3D

Ce dépôt conserve le **prototype alpha 2D / 2,5D**, première étape du projet.
La suite en vraie 3D se trouve dans un dépôt séparé :

**[Découvrir Verdélia 3D →](https://github.com/Aloxx08/Verdelia-3D)**

[Télécharger la version 3D](https://github.com/Aloxx08/Verdelia-3D/releases).
Les deux dépôts sont privés : leur accès nécessite les droits correspondants.
Les jeux et leurs sauvegardes restent indépendants.

## Jouer

Télécharger l'archive Windows de la [prototype alpha 0.2.0](https://github.com/Aloxx08/Verdelia-2D/releases/tag/v0.2.0),
l'extraire entièrement et lancer `Verdelia.exe`. `Jouer.cmd` permet aussi de
compiler les sources fournies puis de démarrer le jeu.

Windows 10/11 64 bits et .NET Framework 4.x sont nécessaires. Le rendu utilise
OpenGL matériel lorsque le pilote le permet, avec secours logiciel GDI+.
`Verdelia.exe --software` force le rendu logiciel. Aucun compte ni connexion
n'est nécessaire pour jouer.

## Documentation et versions

- [Guide complet et commandes](LISEZ-MOI.md).
- [Historique des mises à jour](CHANGELOG.md).
- [Notes du prototype alpha 0.2.0](RELEASE_0.2.0.md).
- [Vision et historique détaillé du projet](PROJECT.md), conservés à l'identique.

La version actuelle comprend huit époques, sept familles de bâtiments, les
recherches, une carte de 24 × 24 cases et la vie animée du village.
Le jeu reste un prototype stylisé, sans chaînes de matériaux ni commerce
fluvial de la version 3D.

Sauvegarde locale : `%LOCALAPPDATA%\Verdelia\civilisation.xml`, avec copie `.bak`.
Les sauvegardes personnelles ne sont jamais incluses dans ce dépôt ou l'archive.

![Village isométrique](apercu-gpu.png)

