J'aimerais faire un jeu vidéo de building, mais sous format clicker
Le jeu doit être en format desktop
Le but du jeu, c'est qu'on commence à l'ère préhistorique par exemple, et qu'on doit faire évoluer notre tribut,puis village, puis etc jusqu'à évoluer dans les ères, renseigne toi les différentes ères de l'Homme
Je veux que le jeu ait un style très propre, pas trop web flash, ou jeu mobile, je veux que le jeu soit dans un design 2.5D voire 3D si tu le peux
Je veux un vrai système d'évolution, pas un clicker basique, je veux que ce soit complet, Population, Pollution, Argent, Technologie, Energie etc, comme un Sim city, un Anno, ou un Cities skyline

---

# Verdélia — dossier de référence et historique du travail

Dernière mise à jour documentaire : **19 octobre 2026**, fuseau Europe/Paris.

**Actualisation du 19 octobre 2026, après les optimisations GPU** : la section 22 consigne les travaux postérieurs à la première consolidation (vie du village, optimisation GDI+, accélération matérielle et validations). Elle fait référence pour leur état actuel et remplace les constats techniques devenus historiques des sections précédentes, notamment l'absence d'animation ambiante, de parcours et de rendu GPU. Cette actualisation est autorisée par la demande du propriétaire : « tu peux sauvegarder tout ça dans projet ? ».

Les paragraphes ci-dessus sont le texte initial du propriétaire du projet, conservé sans correction ni reformulation. Le présent dossier a été ajouté à sa demande explicite : enregistrer dans `PROJECT.md` le travail réalisé au cours de cette conversation, au complet.

## 1. Statut et lecture de ce document

- **Vision et exigences du propriétaire** : le texte d'origine ci-dessus et les demandes complémentaires consignées en section 2.
- **État réalisé** : les fonctionnalités et fichiers effectivement présents à la date de cette mise à jour.
- **Choix provisoires du prototype** : notamment les montants, seuils, formules, dates indicatives et choix techniques décrits plus bas. Ils documentent le code actuel ; ils ne deviennent pas des exigences immuables par le seul fait d'être consignés ici.
- **Limites et éléments absents** : des constats, sans engagement de réalisation ni extension automatique du périmètre.
- **Historique ancien** : conservé pour la traçabilité ; il ne décrit pas les règles de la version actuelle.

`PROJECT.md` reste la source de vérité sur la vision, le périmètre et les exigences. `AGENTS.md` demande de le respecter, de vérifier l'alignement avant toute modification fonctionnelle, de ne pas inventer de règles produit manquantes et de demander clarification en cas de conflit. Toute modification future de ce document nécessite l'autorisation explicite du propriétaire ; la présente autorisation porte sur cette consolidation documentaire.

Le résultat actuel est **un prototype desktop jouable**, pas un jeu terminé de la profondeur de SimCity, Anno ou Cities: Skylines. Les demandes de qualité graphique et de profondeur de gestion restent des objectifs à apprécier avec le propriétaire.

## 2. Demandes et préférences exprimées

1. Créer un jeu de construction combiné à une mécanique de clicker.
2. Le livrer sous forme d'application desktop.
3. Commencer à la Préhistoire et faire évoluer la communauté : tribu, village, puis formes urbaines plus avancées.
4. Se renseigner sur les différentes périodes de l'histoire humaine.
5. Rechercher une présentation propre en 2,5D, voire en 3D si possible, sans aspect de jeu Flash ou de jeu mobile.
6. Proposer de véritables systèmes liés : population, pollution, argent, technologie, énergie, dans l'esprit des jeux de gestion cités.
7. Refaire les bâtiments jugés insuffisants, avec pour références visuelles **Age of Empires I, II, III, IV et les jeux de stratégie historiques comparables**. Une capture de l'ancien rendu a été fournie : petits bâtiments très schématiques, tentes anguleuses et volumes peu détaillés.
8. Ajouter une icône à l'application, représentant un bâtiment avec un effet d'évolution.
9. Embellir et moderniser l'interface, encore jugée trop proche d'un jeu Flash ou mobile après les premiers travaux graphiques.
10. Conserver ici une trace complète du travail et de l'état obtenu.

Les références à des jeux existants indiquent une direction de conception et de qualité. Aucun moteur ni fichier graphique provenant de ces jeux n'a été intégré. Les inspections de dossier demandées entre ces étapes étaient des lectures, sans modification des fichiers.

## 3. Historique de la session

### 3.1. Premier état du dossier, avant les nouveaux développements

La première inspection montrait **neuf fichiers** :

`AGENTS.md`, `PROJECT.md`, `LISEZ-MOI.txt`, `Jouer.cmd`, `Verdelia.cs`, `Verdelia.exe`, `Verdelia-v2.exe`, `Verdelia-v3.exe`, `compilation.log`.

Une première réponse annonçait huit fichiers : c'était une erreur de comptage, corrigée lors de l'inspection suivante. `PROJECT.md` et `compilation.log` étaient initialement vides. Le guide, le lanceur et une partie du code de l'ancien jeu ont été lus ; le jeu n'a pas été lancé à cette étape.

L'ancien guide décrivait une V3 Windows Forms isométrique hors ligne, à cinq époques : Préhistoire, Rome antique, Moyen Âge, ère industrielle et époque moderne. Il évoquait sept familles de constructions, les pièces, les habitants, le bonheur, la pollution, le savoir, des objectifs récompensés, une carte limitée à 72 constructions représentatives et des revenus d'absence plafonnés à une heure. Sa sauvegarde utilisait `%LOCALAPPDATA%\Verdelia\partie.xml`, avec une copie `.bak`. Son lanceur compilait `Verdelia-v3.exe` si nécessaire.

Ces éléments sont **des observations sur l'ancien prototype**, pas les règles actuelles. Les anciens sources et exécutables V1/V2/V3 ne sont plus présents dans le dossier actuel ; ils n'ont pas été archivés ou reconstruits dans cette session. Entre deux inspections, ils ont cessé d'apparaître : la cause de leur disparition n'a pas été établie et aucune suppression de ces anciens fichiers n'a été effectuée par l'assistant.

### 3.2. Rédaction de la vision puis redémarrage du prototype

`PROJECT.md` a ensuite été renseigné par le propriétaire : d'abord l'idée du clicker desktop à progression historique, puis les exigences graphiques et les systèmes de gestion plus complets.

Au début de la demande « commencer à lire le fichier project et travailler dessus », une nouvelle inspection n'a trouvé que `AGENTS.md` et `PROJECT.md`. Le développement est donc reparti de ces deux fichiers, sans réutiliser un ancien code source encore disponible.

Travail réalisé :

- Recherche de repères historiques auprès de l'Inrap et du ministère de la Culture.
- Choix d'une application C# Windows Forms et d'un rendu GDI+ isométrique en 2,5D.
- Création du modèle de données et de la simulation économique.
- Construction libre sur une carte, ressources liées, recherches et huit étapes historiques.
- Sauvegardes XML avec validation, copie précédente et récupération.
- Lanceurs et compilation locale sans téléchargement de dépendances.
- Première interface, bâtiments procéduraux simples et aperçus hors écran.
- Tests du moteur, puis tests d'interface simulant les clics et le rendu.

Les résultats de validation ont progressé de **31 contrôles du moteur** à **39 contrôles au total** avec les huit premiers contrôles d'interface.

### 3.3. Refonte des bâtiments après le retour du propriétaire

Le propriétaire a signalé que les bâtiments étaient mal faits et a demandé une direction proche des jeux Age of Empires. La refonte a remplacé les volumes initiaux par une architecture originale plus détaillée pour les huit époques et sept familles :

- Huttes arrondies en peaux, coutures, armatures et pierres de lestage.
- Maisons de terre à toiture conique de chaume, poteries et clôtures.
- Ateliers, forges, cours de travail, fourneaux, enclumes et réserves.
- Halles de marché avec poteaux, étals, denrées et auvents.
- Bâtiments antiques avec enduits, tuiles et colonnades.
- Maisons médiévales à colombages, toits de tuiles ou d'ardoise, cheminées et fenêtres à croisillons.
- Bâtiments de savoir avec tour ou éléments monumentaux.
- Moulins à vent et roues hydrauliques.
- Usines et centrales en briques, cheminées et toitures industrielles.
- Immeubles contemporains, vitrages, balcons, équipements de toiture et panneaux solaires.
- Jardins avec arbres feuillus, chemin, bancs ou fontaine selon l'époque.

Ajouts techniques : matériaux avec dégradés et grain déterministe, sprites transparents mis en cache, variantes de certains bâtiments, ombres au sol, détails animés, sélection sur les pixels visibles du bâtiment et non uniquement sur sa parcelle.

La caméra initiale a été rapprochée et le zoom maximal porté à `3,2`. Des planches d'architecture et un catalogue des 56 combinaisons époque/famille ont été générés. Trois contrôles d'interface supplémentaires ont porté le total à **42**.

### 3.4. Création et intégration de l'icône

À la demande d'une icône « un bâtiment avec un effet d'évolution » :

- Composition à partir des bâtiments originaux du jeu : hutte, maison à colombages et immeuble contemporain.
- Fond vert sombre, contour doré, ombre et flèche ascendante dorée.
- Image PNG transparente de 256 × 256 pixels.
- Fichier ICO à sept résolutions : 16, 24, 32, 48, 64, 128 et 256 pixels.
- Intégration comme icône native de `Verdelia.exe` et ressource embarquée de la fenêtre.
- Affichage également dans l'en-tête de l'interface actuelle.

L'icône a été dessinée localement en code en réutilisant les bâtiments ; aucun service de génération d'images, téléchargement graphique ou convertisseur externe n'a été utilisé. Un exécutable temporaire `IconBuilder.exe` a servi à amorcer la génération, puis a été supprimé après usage ; `ApplicationIcon.cs` et la commande de régénération sont conservés.

### 3.5. Refonte de l'interface desktop

À la suite du retour « trop jeu Flash / trop jeu mobile » :

- Extraction de l'interface dans `DesktopUI.cs`.
- Remplacement des six gros blocs de statistiques par une barre continue et compacte.
- Pictogrammes fins dessinés localement et détails économiques au survol.
- Carte agrandie, avec moins de cadres et de surfaces masquantes.
- Panneau latéral plus étroit, avec miniatures des bâtiments, prix et effets.
- Onglets Construction / Recherche à soulignement discret.
- Présentation numérotée des technologies, coûts et bonus.
- Conditions de passage d'époque visibles et boutons désactivés lorsque nécessaire.
- Bandeau contextuel pour construire ou inspecter, avec commande Fermer.
- Couleurs sombres neutres, accent bronze désaturé, typographie Segoe UI et titres Georgia.
- Boutons fins avec états de survol, au lieu de grands aplats dorés.
- Frise des huit époques, jour, état de sauvegarde, boussole et commandes de caméra.
- Terrain moins contrasté et rivière moins quadrillée ; grille explicite uniquement en mode placement.
- Correction des contours du décor pour le nouveau cadrage.
- Curseur adapté aux actions ; nettoyage du survol lorsque la souris quitte la fenêtre.

Trois nouveaux contrôles ont vérifié le placement en petite fenêtre, l'absence de construction au clic sur les ressources et la fermeture du mode placement. Le dernier total validé est **45 : 31 moteur + 14 interface**.

### 3.6. Présente consolidation documentaire

Le texte initial de vision est conservé. Les sources, scripts, visuels et tests ont été relus pour documenter l'état réel. Cette étape modifie uniquement `PROJECT.md` : elle ne change ni le jeu, ni son équilibrage, ni ses sauvegardes. Les résultats de tests rapportés sont ceux de la dernière validation du code ; une nouvelle campagne de tests du jeu n'est pas nécessaire pour cette seule mise à jour documentaire.

## 4. Plateforme et architecture technique actuelles

| Élément | Réalisation actuelle |
| --- | --- |
| Nom affiché | Verdélia — À travers les âges |
| Plateforme cible | Windows 10 / Windows 11 |
| Langage | C# compatible avec le compilateur .NET Framework présent sur Windows |
| Interface | Windows Forms ; fenêtre dessinée principalement avec GDI+ |
| Rendu | Isométrique en 2,5D, sans moteur 3D |
| Bibliothèques référencées | `System`, `System.Core`, `System.Drawing`, `System.Windows.Forms`, `System.Xml` |
| Dépendances externes | Aucune à télécharger pour compiler ou jouer dans l'environnement utilisé |
| Connexion / compte | Aucun besoin réseau ou compte pour jouer |
| Compilation | `csc.exe` de .NET Framework 4.x, cible `winexe`, `AnyCPU`, optimisation activée |
| Projet de développement | Sources `.cs` et scripts `.cmd`, sans `.csproj` ni `.sln` à cette date |
| Stockage | XML local, sérialisation `XmlSerializer` |
| Thread principal | Entrée `[STAThread]`, simulation et dessin sur la boucle Windows Forms |
| Instances | Mutex nommé `VerdeliaCivilisationDesktopV1`, empêchant deux instances normales simultanées |
| Fenêtre | Client initial 1500 × 940 ; taille minimale de fenêtre 1120 × 740 |
| Redimensionnement | Canevas logique 1500 × 940, mise à l'échelle uniforme et centrage avec marges si le ratio diffère |
| DPI | Manifeste `dpiAware=true` ; `AutoScaleMode.None`, adaptation manuelle du canevas |
| Privilèges | Manifeste `asInvoker`, sans demande de droits administrateur |
| Rafraîchissement | Timer Windows Forms de 100 ms ; double tampon et redessin au redimensionnement |

Le SDK `dotnet` 7.0.404 a été détecté pendant l'inspection de l'environnement, mais le jeu et ses scripts utilisent le compilateur **.NET Framework**, pas ce SDK. Le compilateur Framework64 a été trouvé et utilisé avec succès.

## 5. État initial et boucle de jeu

Une nouvelle partie démarre avec :

- Version de sauvegarde : `1`.
- Époque : index `0`, Paléolithique.
- Argent : `160` pièces.
- Savoir : `0`.
- Population : `8` habitants ; stockage interne en nombre réel, affichage principal arrondi vers le bas.
- Temps simulé : `0` seconde.
- Seize indicateurs de recherche, initialement tous faux.
- Un habitat de type `0` à la coordonnée interne `(11, 11)`.
- Une construction d'énergie de type `5` à `(12, 11)`.

Ces coordonnées commencent à zéro. La capacité de logement initiale est donc de 12 habitants. Le foyer fournit 18 unités d'énergie de base pour un besoin initial de 1. Les deux bâtiments de départ comptent dans les prix progressifs de leurs familles.

Boucle jouable : mobiliser des pièces → choisir et placer des bâtiments → développer les logements, emplois et revenus → équilibrer énergie et pollution → produire du savoir → acquérir deux technologies → réunir la population et l'argent requis → passer à l'époque suivante.

L'action de clic reste disponible à toutes les époques. Les commerces et ateliers apportent ensuite des revenus automatiques. Aucun bâtiment n'est payé au simple choix dans la liste : le débit intervient au placement réussi.

## 6. Carte, placement et caméra

- Carte fixe de **24 × 24 cases**, soit 576 cases géométriques, dont une partie est de l'eau.
- Une construction occupe une case ; il n'existe pas de bâtiment à empreinte de plusieurs cases dans cette version.
- Rivière déterministe : pour une ligne `y < 7`, l'eau occupe `x = 20, 21, 22` ; sinon `x = 19, 20, 21`.
- Pas de construction sur l'eau, hors carte, sur une case occupée, avec des fonds insuffisants ou avant le déblocage de la famille.
- Un échec de placement ne retire pas de pièces et n'ajoute pas de bâtiment.
- Après un placement réussi, le mode construction reste actif pour répéter l'achat ; Échap ou Fermer revient à l'exploration.
- La case survolée est mise en évidence ; le bâtiment et son prix sont prévisualisés si le placement est valide.
- Les chemins sont générés visuellement au voisinage des constructions, sans obligation de raccordement ni simulation de circulation.
- Les arbres naturels sont disposés de façon déterministe ; ils ne constituent pas une ressource récoltable ou un obstacle de construction.
- Les petits personnages visibles sont décoratifs ; ils ne correspondent pas à des habitants simulés individuellement.
- La grille de repérage apparaît en mode construction ; hors placement, le terrain reste plus discret.
- Caméra initiale / recentrage : zoom `1,65`, déplacement horizontal `0`, vertical `-165` dans le canevas logique.
- Zoom minimal `0,55`, maximal `3,2`. Pas de rotation de caméra.
- Molette : variation de `0,1` par événement ; boutons + / − : variation de `0,15`.
- Déplacement au clic droit glissé, borné à `[-900 ; 900]` horizontalement et `[-600 ; 600]` verticalement.
- La molette agit uniquement lorsque le pointeur est dans la carte.

Projection actuelle, pour une unité `u = 24 × zoom` :

```text
écranX = carte.X + carte.Largeur / 2 + (x - y) × u + panX
écranY = carte.Y + 75 + (x + y) × u × 0,48 - z × u + panY
```

L'inverse de cette projection détermine la parcelle de placement. Le dessin est ordonné par profondeur `x + y`, puis par `x`. L'inspection teste les bâtiments dans l'ordre inverse et utilise l'opacité du sprite : un clic sur une toiture visible peut donc sélectionner son bâtiment ; les pixels transparents ne le sélectionnent pas.

## 7. Époques et progression historique

Les huit étapes sont des **repères de jeu**. Les dates sont indicatives et se recouvrent selon les régions ; elles ne constituent pas une chronologie universelle. Le découpage conserve une étape industrielle distincte au sein de la période contemporaine au sens historique habituel.

Les seuils ci-dessous sont les valeurs actuelles du prototype pour **quitter** la ligne considérée et atteindre l'époque suivante. L'argent indiqué est dépensé lors du changement d'époque, la population est seulement requise.

| Index | Époque | Repère affiché | Forme de communauté | Population requise | Pièces dépensées | Base de coût en savoir `S` |
| --- | --- | --- | --- | ---: | ---: | ---: |
| 0 | Paléolithique | Avant 10 000 av. J.-C. | Tribu | 20 | 260 | 18 |
| 1 | Néolithique | Vers 10 000–3 300 av. J.-C. | Village | 40 | 900 | 65 |
| 2 | Âges des métaux | Vers 3 300–50 av. J.-C. | Bourg | 75 | 2 400 | 150 |
| 3 | Antiquité | Vers 3 300 av. J.-C.–476 | Cité | 120 | 5 800 | 330 |
| 4 | Moyen Âge | 476–vers 1500 | Ville | 180 | 13 000 | 650 |
| 5 | Époque moderne | Vers 1500–1800 | Ville marchande | 260 | 26 000 | 1 100 |
| 6 | Ère industrielle | Vers 1800–1950 | Métropole | 380 | 52 000 | 1 900 |
| 7 | Époque contemporaine | Depuis le milieu du XXe siècle | Métropole durable | Aucune étape suivante | — | 0 |

Pour avancer, il faut les deux recherches de l'époque, la population requise et le montant disponible. Les bâtiments, habitants et découvertes restent présents. Les noms et l'apparence des constructions suivent l'époque actuelle, et les multiplicateurs sont recalculés. Il n'y a pas de remise à zéro ou de prestige au changement d'époque.

À l'époque finale, le développement de la ville continue mais un huitième changement d'époque est refusé proprement.

### Sources historiques consultées pendant le développement

- [Inrap — Préhistoire](https://multimedia.inrap.fr/atlas/Nimes/Syntheses/periodes-chronologiques/p-20805-La-Prehistoire.htm).
- [Inrap — Néolithique](https://multimedia.inrap.fr/archeologie-preventive/periode/7/Neolithique).
- [Inrap — Protohistoire et métallurgie](https://multimedia.inrap.fr/atlas/Nimes/Syntheses/periodes-chronologiques/p-20806-La-Protohistoire.htm).
- [Inrap — Âge du Bronze et âge du Fer](https://multimedia.inrap.fr/archeologie-preventive/periode/8/Age-du-Bronze-et-age-du-Fer).
- [Inrap — Époques moderne et contemporaine](https://multimedia.inrap.fr/atlas/Rennes/syntheses/periodes-chronologiques/p-21135-Les-periodes-moderne-et-contemporaine.htm).
- [Ministère de la Culture — Périodes](https://archeologie.culture.gouv.fr/fr/grands-sites-archeologiques-chrono).

La documentation a explicitement signalé que le Néolithique atteint les régions à des dates différentes, que protohistoire et Antiquité se recouvrent géographiquement et que la maîtrise du feu est bien antérieure à la fin du Paléolithique. Les recherches sont des thèmes ludiques, pas des datations précises d'inventions.

## 8. Technologies

Deux recherches par époque, soit seize indicateurs persistants. Une recherche consomme des pièces et du savoir, ne peut pas être facturée deux fois et reste acquise après un changement d'époque.

| Époque | Recherche 0 : production | Recherche 1 : énergie |
| --- | --- | --- |
| Paléolithique | Outils taillés | Maîtrise du feu |
| Néolithique | Agriculture | Roue et traction |
| Âges des métaux | Métallurgie | Forge et alliages |
| Antiquité | Écriture et échanges | Hydraulique |
| Moyen Âge | Corporations | Moulins et engrenages |
| Époque moderne | Méthode scientifique | Mécanisation |
| Ère industrielle | Production en série | Électrification |
| Époque contemporaine | Informatique | Transition énergétique |

Pour l'époque courante, avec `M` le coût de passage en pièces et `S` la base de savoir du tableau des époques :

```text
Recherche 0 : pièces = plafond(M × 0,25 + 60) ; savoir = S × 0,65 + 5
Recherche 1 : pièces = plafond(M × 0,35 + 60) ; savoir = S × 0,85 + 5
```

Exemple au Paléolithique : 125 pièces et 16,7 savoir pour Outils taillés ; 151 pièces et 20,3 savoir pour Maîtrise du feu. Le savoir dépensé en recherche n'est pas redemandé séparément au passage d'époque.

Les étiquettes d'interface indiquent +8 % de production ou +12 % d'énergie. Le calcul exact accumule des coefficients **additifs** : `1 + 0,08 × nombre de recherches de production` et, pour l'énergie, `1 + 0,2 × époque + 0,12 × nombre de recherches d'énergie`. Ce ne sont pas des bonus composés multiplicativement recherche après recherche.

Les deux recherches de l'époque contemporaine restent réalisables, chacune pour 60 pièces et 5 savoir, bien qu'elles n'ouvrent pas de nouvelle époque.

## 9. Familles de bâtiments et valeurs de base

Les sept familles sont conservées à toutes les époques. Leurs noms et leur architecture changent, tandis que leurs caractéristiques de base restent celles de la famille. Seule la famille Quartier dense est verrouillée jusqu'à l'index d'époque 2.

| ID | Famille | Prix de base | Places | Emplois | Pièces/s de base | Savoir/s de base | Énergie produite | Besoin d'énergie | Pollution brute | Bien-être brut |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | Habitat | 55 | 12 | 0 | 0 | 0 | 0 | 1 | +1 | 0 |
| 1 | Commerce | 85 | 0 | 4 | 3,2 | 0 | 0 | 2 | +2 | +2 |
| 2 | Atelier | 150 | 0 | 8 | 8 | 0 | 0 | 4 | +9 | −2 |
| 3 | Nature | 65 | 0 | 0 | 0 | 0 | 0 | 0 | −10 | +5 |
| 4 | Savoir | 140 | 0 | 3 | 0 | 0,8 | 0 | 2 | 0 | +2 |
| 5 | Énergie | 95 | 0 | 2 | 0 | 0 | 18 | 0 | +4 | 0 |
| 6 | Quartier dense | 350 | 36 | 0 | 0 | 0 | 0 | 4 | +4 | −1 |

Ces valeurs sont ensuite modifiées par l'époque, les recherches, la main-d'œuvre, l'énergie et le bien-être selon les formules de la section 10. Les fiches de construction affichent des effets de base ; elles ne promettent pas le revenu réel final du bâtiment isolé.

### Les 56 noms de constructions

| Époque | Habitat | Commerce | Atelier | Nature | Savoir | Énergie | Quartier dense |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Paléolithique | Abri de peaux | Lieu de troc | Atelier de silex | Bosquet préservé | Cercle des anciens | Foyer collectif | Campement |
| Néolithique | Maison de terre | Marché du village | Atelier de poterie | Verger | Maison des savoirs | Traction animale | Hameau |
| Âges des métaux | Maison de torchis | Comptoir | Forge de bronze | Bois sacré | École des artisans | Foyer de forge | Enclos habité |
| Antiquité | Domus | Marché couvert | Atelier d'artisan | Jardin public | Bibliothèque | Roue hydraulique | Insula |
| Moyen Âge | Chaumière | Halle marchande | Forge | Jardin du cloître | Scriptorium | Moulin à vent | Maison à colombages |
| Époque moderne | Maison de ville | Maison de commerce | Manufacture | Jardin botanique | Académie | Moulin hydraulique | Immeuble marchand |
| Ère industrielle | Maison ouvrière | Grand magasin | Usine | Parc urbain | Université | Centrale thermique | Immeuble de briques |
| Époque contemporaine | Maison contemporaine | Pôle commercial | Atelier technologique | Parc paysager | Centre de recherche | Parc solaire | Résidence |

Campement et Hameau apparaissent dans le catalogue de rendu, mais la famille correspondante reste verrouillée pendant les deux premières époques.

## 10. Simulation et formules exactes du prototype

Notation : `a` est l'index de l'époque, de 0 à 7 ; `P` la population réelle ; `C` la capacité ; `J` le nombre total d'emplois ; `B` le nombre de bâtiments ; `rP` et `rE` les nombres de recherches de production et d'énergie acquises. Les sommes portent sur tous les bâtiments.

### 10.1. Prix et mobilisation

```text
Prix(famille) = plafond(prixDeBase × 1,14^nombreDéjàPossédé × (1 + 0,3 × a))
GainParClic = (3 + plancher(P / 25)) × (1 + 0,65 × a)
```

La croissance des prix est propre à chaque famille. L'habitat et le foyer initiaux comptent déjà chacun pour un exemplaire : au départ, le prochain habitat coûte 63 pièces et le prochain foyer 109 pièces. Le premier commerce coûte 85 pièces. Le clic initial rapporte 3 pièces ; il peut rapporter des fractions aux époques suivantes.

### 10.2. Main-d'œuvre

```text
TauxEmplois = 1 si J = 0, sinon min(1 ; P × 0,65 / J)
```

65 % de la population est considérée comme disponible pour les emplois. Il s'agit d'un coefficient global, pas d'une affectation individuelle des habitants aux bâtiments. Un déficit de main-d'œuvre réduit les revenus et la contribution scientifique des bâtiments de savoir.

### 10.3. Énergie

```text
ProductionÉnergie = somme(énergieDeBase) × (1 + 0,2 × a + 0,12 × rE)
BesoinÉnergie = somme(besoinDeBase)
Couverture = 1 si besoin nul, sinon min(1 ; production / besoin)
```

L'énergie n'est pas un stock accumulé. Il n'y a pas de réseau à raccorder. La production énergétique n'est volontairement pas réduite par le sous-emploi, afin d'éviter un blocage circulaire énergie → emplois → énergie ; les emplois énergétiques comptent néanmoins dans `J`.

### 10.4. Pollution et bien-être

Facteur de pollution selon l'époque :

- Index 0, 1, 2 : `0,35`.
- Index 3, 4, 5 : `0,65`.
- Index 6 : `1`.
- Index 7 : `0,45`.

```text
Pollution = max(0 ; somme(pollutionBrute) × facteurÉpoque)
BienÊtre = borner(72 + somme(bonusBienÊtre) - Pollution × 0,65
                 - (1 - Couverture) × 35 ; minimum 10 ; maximum 100)
```

La pollution est recalculée à partir des constructions, pas accumulée avec le temps ni diffusée spatialement. Les jardins compensent les sources de pollution et apportent leur propre bonus de bien-être.

### 10.5. Revenus et entretien

```text
MultiplicateurProduction = (1 + 0,45 × a) × (1 + 0,08 × rP)
RevenuBrut/s = somme(revenusDeBase) × TauxEmplois
              × (0,25 + 0,75 × Couverture)
              × (0,5 + BienÊtre / 100)
              × MultiplicateurProduction
Entretien/s = max(0 ; (B - 2) × 0,07 × (1 + 0,15 × a))
RevenuNet/s = RevenuBrut/s - Entretien/s
```

Les deux bâtiments initiaux correspondent à la franchise d'entretien. Un revenu net négatif est possible ; l'argent est borné à zéro lors de la simulation. Il n'y a pas de dette, d'emprunt, de fiscalité réglable ou de fermeture automatique d'activité.

### 10.6. Savoir et croissance

```text
Savoir/s = (0,06 + P × 0,003 + somme(savoirDeBase) × TauxEmplois)
           × (0,3 + 0,7 × Couverture) × (1 + 0,15 × a)

Croissance/s = (0,09 + C × 0,001) × BienÊtre / 100 × Couverture
               seulement si P < C et BienÊtre > 35 ; sinon 0
```

Il existe une production scientifique minimale même sans lieu de savoir. La croissance n'est jamais négative dans cette version : une mauvaise situation stoppe les arrivées mais ne fait pas partir les habitants. La population reste plafonnée à la capacité.

### 10.7. Temps de simulation

- À chaque tick, une durée non finie, nulle ou négative est ignorée.
- La durée simulée d'un tick est plafonnée à 2 secondes.
- Argent : `max(0 ; argent + revenuNet × durée)`.
- Savoir : ajout de `savoirParSeconde × durée`.
- Population : `min(capacité ; population + croissance × durée)`.
- Le temps simulé augmente de cette même durée plafonnée.
- Jour affiché : `1 + partieEntière(tempsSimulé / 120)`.
- Le jour est un indicateur de progression ; pas de cycle jour/nuit ou de saisons.
- Aucun calcul de revenu ou de savoir hors ligne / d'absence.
- Le timer d'interface continue tant que la boucle Windows Forms s'exécute ; aucune commande de pause ou de vitesse n'a été implémentée.

## 11. Sauvegardes, protection des données et nouvelle partie

### 11.1. Chemin et contenu

Sauvegarde active : `%LOCALAPPDATA%\Verdelia\civilisation.xml`.

Champs `SaveData` : `Version`, `Age`, `Money`, `Knowledge`, `Population`, `Seconds`, tableau `Research[16]` et liste `Buildings`. Chaque bâtiment contient `Kind`, `X`, `Y`.

La caméra, le survol, le bâtiment inspecté et l'onglet ouvert ne sont pas sauvegardés. Le programme ne reprend pas une durée d'absence à partir d'un horodatage enregistré.

### 11.2. Déclenchements et écriture

- Sauvegarde automatique environ toutes les 15 secondes de temps mesuré par la boucle d'interface.
- Après un placement réussi.
- Après une action de recherche ou de passage d'époque effectuée par son bouton.
- Par Sauvegarder ou Ctrl+S.
- À la fermeture.
- À la création confirmée d'une nouvelle partie.

Écriture dans `civilisation.xml.tmp`, puis `File.Replace` si le fichier principal existe, avec conservation de sa version précédente dans `civilisation.xml.bak`. Pour la première sauvegarde : `File.Move` du temporaire. Le répertoire est créé si nécessaire.

### 11.3. Validation des données

Le chargement et l'enregistrement vérifient notamment :

- Objet non nul et version égale à 1.
- Époque comprise entre 0 et 7.
- Argent, savoir, population et temps finis, non négatifs.
- Tableau de recherches présent et de longueur 16.
- Liste de bâtiments présente, au plus 576 éléments.
- Bâtiments non nuls, famille entre 0 et 6, coordonnées dans la carte.
- Absence de bâtiment dans la rivière ou de deux bâtiments sur la même case.
- Famille de construction déverrouillée pour l'époque enregistrée.
- Population inférieure ou égale à la capacité totale.
- Aucune recherche d'une époque future.
- Les deux recherches de chaque époque antérieure déjà acquises.

### 11.4. Récupération et erreurs

Si aucun fichier principal n'existe, une nouvelle partie est créée. Si le fichier principal est illisible ou invalide, le programme tente de lire `.bak`. Si cette lecture réussit, le fichier endommagé est copié sous un nom `civilisation.xml.illisible-<ticks UTC>`, puis la copie précédente est chargée et un message informe le joueur.

Si cette récupération échoue, le programme affiche l'erreur et l'emplacement des fichiers, puis n'ouvre pas une nouvelle partie qui écraserait les données. Les erreurs de sauvegarde sont affichées dans l'interface. À la fermeture, un échec d'enregistrement déclenche une confirmation avant de quitter malgré la perte potentielle des progrès récents.

Une **Nouvelle partie** demande confirmation. Si l'enregistrement du nouvel état échoue, l'ancien monde en mémoire est rétabli. La copie `.bak` correspond à la précédente sauvegarde sur disque, pas nécessairement aux toutes dernières secondes non encore enregistrées.

Les anciens `partie.xml` et `partie.xml.bak` ne sont pas importés ou écrasés. Il n'existe pas de migration de l'ancien prototype, de sauvegarde cloud, de sélecteur de plusieurs parties ou de restauration manuelle intégrée à l'interface.

## 12. Graphismes et architecture des bâtiments

### 12.1. Fabrication des visuels

Les graphismes sont dessinés en C# avec des polygones, segments, ellipses, cylindres, prismes et faces texturées, puis rasterisés sur des bitmaps transparents. Aucun modèle 3D, fichier de texture distant ou sprite extrait d'un jeu existant n'est nécessaire.

- Sprite interne : 256 × 352 pixels, format `Format32bppPArgb`.
- Projection d'atelier : unité `84`, origine `(128, 230)`, écrasement vertical `0,48`.
- Cache indexé par `époque × 100 + famille × 10 + variante`.
- Variante sur la carte : `(x × 7 + y × 11) modulo 3` ; certaines familles réutilisent le même modèle pour plusieurs variantes.
- Les images sont générées à la demande, conservées en mémoire, puis libérées à la fermeture.
- Maçonnerie et briques : joints par rangées décalées.
- Toitures : volumes à pans inclinés, faîtage, bordures et lignes de tuiles ou brins de chaume.
- Faces : dégradés de lumière et grain pseudo-aléatoire déterministe, calculé à la fabrication du sprite et non à chaque image.
- Détails : portes parfois cintrées, planches, poignées, fenêtres, meneaux, poteaux, clôtures, cheminées et ouvertures sombres.
- Accessoires : caisses croisillonnées, tonneaux cerclés, poteries, réserves et mobilier.
- Ancrage visuel : sol de terre, fondations, socles, pierres et ombres de contact / ombres portées.

Les fonctions principales de `BuildingArt.cs` regroupent `MaterialFace`, `Prism`, `Disk`, `Cylinder`, `Stonework`, `PitchedRoof`, `Door`, `WindowArt`, `Crate`, `Barrel`, `Pot`, `Chimney`, `Fence`, `Canopy`, `DomeHut`, `RoundHouse`, `Hearth`, `EarlyBuilding`, `MarketHall`, `Smithy`, `Cottage`, `ClassicalBuilding`, `Mill`, `IndustrialBuilding`, `Garden`, `ArtTree`, `Solar`, `GetBuildingSprite`, `DrawBuilding`, `PickBuilding` et `RenderArchitecture`.

### 12.2. Animation et sélection

Les pales des moulins médiévaux sont dessinées dynamiquement au-dessus du sprite statique. Des fumées légères dérivent sur les foyers, certains ateliers et centrales. La roue hydraulique dessinée dans le sprite est fixe dans cette version ; l'animation des pales ne doit pas être généralisée à toutes les installations.

Les habitants décoratifs et arbres naturels restent simples. Les arbres feuillus plus détaillés sont principalement ceux des constructions de nature. Le jeu reste stylisé et ne prétend pas atteindre le niveau de détail ou le moteur graphique d'Age of Empires IV.

L'inspection se fait avec une liste triée à l'inverse du dessin et un seuil d'opacité du sprite supérieur à 100. La miniature de panneau utilise la variante 0 et recadre la zone non transparente ; les limites de recadrage sont elles aussi mises en cache.

## 13. Interface actuelle : organisation et choix visuels

### 13.1. Direction retenue

Interface de gestion PC sobre, avec faible saturation, cadres fins, données lisibles et priorité à la carte. Les références historiques sont rappelées par les titres serif et l'accent bronze, sans reproduire l'interface d'un jeu existant.

Palette principale RGB :

| Usage | Valeur |
| --- | --- |
| Fond | `(18, 22, 25)` |
| Panneau | `(25, 30, 33)` |
| Séparateurs | `(50, 56, 57)` |
| Texte principal | `(226, 228, 220)` |
| Texte secondaire | `(148, 158, 158)` |
| Accent bronze | `(191, 166, 121)` |
| Indicateurs favorables | `(133, 169, 146)` |

Segoe UI sert aux données et commandes ; Georgia aux titres de cité, d'époque et de panneau. Les pictogrammes de pièce, population, livre, énergie, feuille et bien-être sont dessinés en traits, sans police d'icônes externe.

### 13.2. Disposition logique, pour 1500 × 940

- En-tête : de `y = 0` à `55`, avec icône, nom, époque, forme de communauté, dates, frise, jour, Sauvegarder et Nouvelle partie.
- Ressources : de `y = 55` à `128`, six colonnes de 250 pixels, sans six cartes séparées.
- Carte : `(0, 128)`, largeur `1172`, hauteur `718` ; dans l'ancienne interface, elle mesurait 1060 × 625 à partir de `(24, 190)`.
- Panneau Aménagement : `x = 1172`, largeur `328`, de `y = 128` à `914`.
- Bandeau contextuel sous la carte : de `y = 846` à `914`.
- Barre d'état : de `y = 914` à `940`.

### 13.3. Informations et interactions

- Trésor : solde et revenu net par seconde ; infobulle avec revenu brut, entretien et net.
- Population : habitants / capacité, croissance par minute ; infobulle avec emplois et taux d'occupation.
- Savoir : stock et production par seconde.
- Énergie : production / besoin et pourcentage de couverture.
- Pollution : indice et indication d'environnement.
- Bien-être : pourcentage et rappel du taux d'emplois pourvus.
- Frise : huit points, avec nom et dates au survol ; elle ne permet pas de sauter une époque.
- Carte : titre de cité, type de communauté, total des bâtiments, habitants, boussole décorative et boutons de zoom / recentrage.
- Construction : sept lignes avec miniature, nom, prix, effets de base, survol et sélection. Les familles verrouillées sont signalées ; une famille déverrouillée peut être choisie même si les fonds manquent, mais le placement est alors refusé sans dépense.
- Recherche : deux étapes numérotées, bonus permanent, coût en argent et savoir, bouton d'acquisition, état acquis, prochaine époque et trois critères.
- Mobiliser : commande persistante en bas du panneau, avec rappel de la touche Espace.
- Bandeau contextuel : miniature et nom du bâtiment à placer ou inspecté ; coût et aide de placement, ou description du bâtiment ; bouton Fermer.
- Bandeau normal : dernier message de la vie de la cité.
- Barre d'état : état de sauvegarde et raccourcis principaux.

Les zones d'interface capturent leurs clics : cliquer une ressource ne construit pas sur la carte. Le curseur devient une main sur une action disponible et une croix pour le placement. La sortie de la fenêtre efface le survol. Les miniatures, étiquettes et boutons restent dessinés dans le canevas ; il ne s'agit pas d'une interface web ou d'un navigateur embarqué.

## 14. Icône de l'application

- Fichiers : `Verdelia.ico` et `icone-verdelia.png`.
- Image source : 256 × 256, alpha transparent aux angles.
- Badge : rectangle arrondi, dégradé vert sombre, contour doré.
- Composition : immeuble contemporain à droite, hutte à gauche, maison à colombages au premier plan.
- Effet d'évolution : arc montant en courbe de Bézier et tête de flèche dorée.
- Construction de l'ICO : sept trames DIB 32 bits, pixels BGRA rangés du bas vers le haut, masque AND d'une profondeur de 1 bit avec lignes alignées sur 32 bits.
- Tailles vérifiées dans la structure binaire : 16, 24, 32, 48, 64, 128, 256.
- Le compilateur reçoit `/win32icon:Verdelia.ico` et `/resource:Verdelia.ico,Verdelia.ApplicationIcon`.
- La fenêtre lit la ressource `Verdelia.ApplicationIcon`, charge une icône 32 × 32, la clone pour son cycle de vie, l'assigne à `Form.Icon` puis la libère à la fermeture.
- L'icône est aussi dessinée à 30 × 30 dans l'en-tête de la nouvelle interface.

L'extraction de l'icône associée à l'exécutable a retourné une icône 32 × 32. Lors de la vérification avec `System.Drawing.Icon`, demander 256 a sélectionné la trame 128, tandis que l'inspection binaire a confirmé la présence d'une véritable trame 256 : les observations de cette API et le contenu du fichier sont donc consignés séparément.

L'icône native concerne `Verdelia.exe`. Aucun raccourci de Bureau, installateur ou remplacement d'icône propre à `Jouer.cmd` n'a été créé.

## 15. Commandes du joueur

| Action | Commande |
| --- | --- |
| Gagner manuellement des pièces | Bouton Mobiliser ou Espace |
| Choisir une construction | Clic sur une ligne de l'onglet Construction |
| Construire | Clic gauche sur une case libre et valide |
| Inspecter | Clic gauche sur la silhouette visible d'un bâtiment, hors placement |
| Quitter construction / inspection | Échap ou Fermer dans le bandeau contextuel |
| Rechercher / avancer | Boutons de l'onglet Recherche, lorsque leurs conditions sont réunies |
| Zoom | Molette sur la carte ou boutons + / − |
| Déplacer la carte | Clic droit maintenu et glissé |
| Recentrer | Bouton Centrer ou touche Début / Home |
| Enregistrer | Sauvegarder ou Ctrl+S |
| Recommencer | Nouvelle partie, puis confirmation |
| Quitter | Fermeture de la fenêtre ; sauvegarde tentée avant la sortie |

Il n'y a pas de raccourci B, de rotation, de commande de vitesse ou de menu de pause dans l'état actuel.

## 16. Fichiers du dossier et rôle de chacun

Inventaire relevé avant cette consolidation : **28 fichiers, aucun sous-dossier visible**. Les tailles ne sont pas figées ici, car les sources, exécutables et aperçus peuvent être régénérés. Les chemins ci-dessous sont relatifs à la racine du projet.

| Fichier | Rôle |
| --- | --- |
| `AGENTS.md` | Consignes de travail et autorité de `PROJECT.md` |
| `PROJECT.md` | Vision originale, exigences et présent dossier de suivi |
| `LISEZ-MOI.md` | Guide de lancement, utilisation, sauvegarde et développement |
| `GameModel.cs` | Règles, époques, familles, données, simulation, recherches et sauvegardes |
| `Verdelia.cs` | Fenêtre, boucle temporelle, entrées, caméra, terrain, programme et commandes de rendu |
| `BuildingArt.cs` | Architecture des bâtiments, matériaux, sprites, animation, sélection et catalogue |
| `DesktopUI.cs` | Interface desktop, ressources, onglets, miniatures, recherche et bandeau contextuel |
| `ApplicationIcon.cs` | Composition graphique de l'icône et encodeur ICO |
| `app.manifest` | Identité `Verdelia.Desktop` version 1.0.0.0, DPI et privilèges `asInvoker` |
| `Compiler.cmd` | Compilation de l'exécutable avec manifeste et icônes |
| `Jouer.cmd` | Compilation puis lancement du jeu |
| `Verifier.cmd` | Compilation et exécution des deux suites de contrôles |
| `Verdelia.exe` | Exécutable jouable compilé |
| `ModelTests.cs` | Suite de contrôles du modèle |
| `ModelTests.exe` | Exécutable de contrôle du modèle |
| `UITests.cs` | Suite de contrôles d'interface hors écran |
| `UITests.exe` | Exécutable de contrôle de l'interface |
| `compilation.log` | Sortie de la dernière compilation du jeu ; vide à la dernière inspection |
| `Verdelia.ico` | Icône Windows multirésolution |
| `icone-verdelia.png` | Aperçu 256 × 256 de l'icône |
| `apercu.png` | Scène de démonstration préhistorique de la dernière suite UI |
| `apercu-medieval.png` | Scène médiévale avec la dernière interface |
| `apercu-contemporain.png` | Scène contemporaine avec la dernière interface |
| `apercu-recherche.png` | Panneau de recherche, après progression de la scène de test au Néolithique |
| `apercu-petite-fenetre.png` | Rendu en client 1120 × 740, avec mise à l'échelle et marges |
| `apercu-placement.png` | Construction sélectionnée et grille de placement, en petite fenêtre |
| `apercu-architecture.png` | Planche des sept familles au Paléolithique et au Moyen Âge, 1540 × 690 |
| `catalogue-batiments.png` | Planche des huit époques et sept familles, 1540 × 2360 |

Les aperçus sont **des scènes de test financées et préparées**, pas des captures de la sauvegarde du propriétaire. Leur génération ne prouve pas un équilibrage complet de la progression. Les fichiers portant le même nom sont remplacés lors d'une nouvelle génération ; les toutes premières captures ne constituent donc pas une archive permanente avant/après.

## 17. Organisation du code pour reprendre le travail

### Modèle

- `Building` : `Kind`, `X`, `Y`.
- `SaveData` : état persistant de la partie.
- `BuildingType` : nom de famille, description, prix, capacité, emplois, revenus, savoir, énergie, demande, pollution, bien-être et époque de déblocage.
- `AgeInfo` : nom, dates, type de communauté, deux thèmes de recherche et seuils.
- `Rules` : taille de carte, tableau des huit époques, sept familles et matrice des noms.
- `Economy` : résultat dérivé du calcul courant ; capacité, emplois, besoin et production énergétique, couverture, emploi, bien-être, pollution, brut, entretien, net, science et croissance.
- `World` : création, validation, eau, recherche d'un bâtiment, décompte, prix, autorisation de construction, construction, calcul économique, tick, clic, recherches et avancement.
- `SaveStore` : chemin par défaut, écriture avec copie précédente, lecture, récupération et validation du monde chargé.

### Fenêtre et présentation

`GameWindow` est une classe partielle répartie entre `Verdelia.cs`, `BuildingArt.cs`, `DesktopUI.cs` et `ApplicationIcon.cs`. `Hit` associe un rectangle logique, une action éventuelle et une infobulle. `Program` gère le démarrage normal et les modes de génération hors écran. `ApplicationIconFile` écrit la structure ICO.

Les surfaces graphiques et images en cache sont libérées à la fermeture : timer, infobulles, sprites, limites de miniatures et icône possédée par la fenêtre. Les styles de police et pinceaux temporaires sont créés dans des blocs `using`.

Le code contient encore quelques anciens auxiliaires de dessin (`Box`, `Roof`, certains éléments de palette) conservés après les refontes. Leur présence ne signifie pas que les bâtiments actuels utilisent toujours le premier rendu schématique.

## 18. Compilation, lancement et régénération

### 18.1. Lancer / compiler

Depuis le dossier du jeu :

```powershell
.\Jouer.cmd
```

`Jouer.cmd` se place dans son propre répertoire, appelle `Compiler.cmd` à chaque lancement, puis démarre `Verdelia.exe` en cas de succès. Il affiche les erreurs et marque une pause en cas d'échec. Fermer une instance du jeu avant recompilation, car son exécutable peut être verrouillé.

Compilation seule :

```powershell
.\Compiler.cmd
```

Recherche du compilateur : d'abord `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`, puis la version `Framework\v4.0.30319\csc.exe`. En son absence, le script signale le problème et échoue.

Commande de compilation effective, avec `%VERDELIA_CSC%` défini par le script :

```bat
"%VERDELIA_CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /win32manifest:app.manifest /win32icon:Verdelia.ico /resource:Verdelia.ico,Verdelia.ApplicationIcon /out:Verdelia.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll GameModel.cs Verdelia.cs BuildingArt.cs ApplicationIcon.cs DesktopUI.cs > compilation.log 2>&1
```

Il faut conserver les cinq sources du jeu, le manifeste et l'ICO pour recompiler. L'exécutable déjà compilé embarque ses icônes et peut être lancé directement sans relancer la compilation.

### 18.2. Vérifications

```powershell
.\Verifier.cmd
```

Le script compile d'abord `ModelTests.exe` avec le modèle, puis `UITests.exe` avec le jeu et l'entrée `/main:UITests`. L'ICO est également embarqué dans la suite UI. Le code de sortie est non nul en cas d'échec. Les exécutables de tests ne sont pas des versions jouables alternatives.

### 18.3. Génération des aperçus et de l'icône

```powershell
.\Verdelia.exe --render-preview apercu.png
.\Verdelia.exe --render-architecture apercu-architecture.png
.\Verdelia.exe --render-catalogue catalogue-batiments.png
.\Verdelia.exe --build-icon .
.\Compiler.cmd
```

Chaque mode attend exactement une option et un argument. Les modes de rendu n'ouvrent pas de partie normale et utilisent une fenêtre de prévisualisation sans timer de simulation ni sauvegarde utilisateur. Les modes sont traités avant le mutex de partie normale.

`--render-preview` produit un PNG de 1500 × 940 avec une scène préparée : 860 pièces, 46 savoir, 22 habitants, l'habitat et l'énergie de départ plus un habitat, un commerce, un atelier, un jardin et un lieu de savoir. La scène générée par les tests UI n'est pas la même et peut remplacer ce même fichier.

`--render-architecture` montre les époques 0 et 4 ; `--render-catalogue` montre les huit époques. `--build-icon` crée le dossier cible au besoin, puis y écrit `Verdelia.ico` et `icone-verdelia.png`. Après régénération de l'ICO, recompiler pour actualiser l'icône embarquée.

Les tests UI produisent aussi les aperçus de recherche, de petite fenêtre, de placement, de Préhistoire, du Moyen Âge et de l'époque contemporaine. Les autres époques sont rendues pendant les contrôles sans que chaque image soit conservée séparément.

## 19. Vérifications réalisées et portée des résultats

Dernière validation du code, avant cette rédaction : **compilation réussie, 31 contrôles du modèle et 14 contrôles de l'interface réussis, soit 45 contrôles**. `compilation.log` était vide. Ces résultats ont été obtenus dans l'environnement Windows de ce dossier.

### 19.1. Les 31 contrôles du modèle

1. État initial jouable et valide : deux bâtiments, huit habitants.
2. Gain d'argent par clic.
3. Refus d'un emplacement occupé, sans débit ni bâtiment supplémentaire.
4. Refus de l'eau et des coordonnées hors carte.
5. Verrouillage du quartier dense avant l'époque requise.
6. Débit exact lors d'une construction réussie.
7. Augmentation du prix après achat d'une même famille.
8. Refus d'achat sans fonds.
9. Refus d'un indice de recherche inconnu.
10. Blocage du changement d'époque sans recherches.
11. Recherche déjà acquise non refacturée.
12. Population requise avant changement d'époque.
13. Construction d'un habitat supplémentaire valide.
14. Passage à l'époque suivante en conservant les bâtiments.
15. Amélioration de la couverture énergétique et des revenus après ajout d'énergie en situation déficitaire.
16. Réduction de pollution et amélioration du bien-être par la nature.
17. Croissance positive dans un logement disponible, sans dépasser la capacité.
18. Capacité de logement respectée après une simulation prolongée.
19. Durée `NaN` ignorée sans invalider la partie.
20. Progression valide vers l'époque 1.
21. Progression valide vers l'époque 2.
22. Progression valide vers l'époque 3.
23. Progression valide vers l'époque 4.
24. Progression valide vers l'époque 5.
25. Progression valide vers l'époque 6.
26. Progression valide vers l'époque 7.
27. Refus de dépasser la dernière époque.
28. Sauvegarde et rechargement de la progression, des bâtiments et des recherches.
29. Récupération de la copie précédente et conservation d'une copie du fichier illisible.
30. Protection des fichiers lorsque principal et copie sont tous deux corrompus.
31. Rejet d'une sauvegarde contenant une valeur invalide.

Les fichiers de tests de sauvegarde sont créés dans un dossier unique `Verdelia-test-<GUID>`, puis supprimés après vérification. Ils ne sont pas la sauvegarde utilisateur.

### 19.2. Les 14 contrôles d'interface

1. Bouton Mobiliser créditant l'argent.
2. Choix d'un habitat puis placement par clic sur la carte, avec débit.
3. Deuxième clic sur la même case sans double construction ni double débit.
4. Première recherche par son panneau.
5. Deuxième recherche par son panneau.
6. Passage d'époque par son bouton lorsque les conditions sont réunies.
7. Rendu du panneau de recherche et de la petite fenêtre.
8. Choix d'une construction en petite fenêtre après conversion des coordonnées.
9. Clic sur la barre de ressources ne plaçant pas de bâtiment et ne dépensant pas d'argent.
10. Fermeture du mode placement depuis le bandeau contextuel.
11. Rendu des huit époques et sept familles.
12. Sélection d'un bâtiment par sa toiture visible.
13. Absence de sélection sur un pixel transparent hors bâtiment.
14. Cohérence entre projection et parcelle au zoom maximal.

Les entrées de souris sont simulées dans la fenêtre de test. Le dessin se fait dans des bitmaps hors écran. Le mode `Preview` désactive le timer et les écritures de sauvegarde, y compris lors des clics de construction / recherche testés.

### 19.3. Contrôles visuels et icône

Les PNG ont été ouverts et inspectés pendant le travail : interface initiale, recherche, petite fenêtre, bâtiments contemporains, architecture des huit époques, planches préhistoriques et médiévales, nouvelle interface, mode placement et icône.

Les sept trames ICO ont été vérifiées par lecture de leur structure binaire ; le chargement avec `System.Drawing.Icon`, l'extraction de l'icône de l'exécutable et la compilation avec ressource intégrée ont aussi été vérifiés.

### 19.4. Ce que ces contrôles ne prouvent pas

La progression complète du test est financée artificiellement. Elle prouve l'accès cohérent aux étapes et la validité des données, pas la durée ou l'intérêt d'une campagne sans argent de test. Les contrôles UI hors écran ne remplacent pas une session prolongée avec une personne utilisant réellement la fenêtre. Aucune validation exhaustive de performances, de toutes les configurations Windows, de tous les DPI ou de toutes les erreurs de disque n'a été effectuée.

## 20. Limites actuelles et sujets restant à apprécier

Ces points décrivent l'écart entre le prototype et l'ambition ; **ils ne constituent pas une liste de nouvelles fonctionnalités approuvées**.

- Jeu encore en prototype ; équilibrage, rythmes, coûts et intérêt à long terme non finalisés.
- Rendu 2,5D GDI+, pas de moteur 3D, de caméra orbitale ou de terrain à relief simulé.
- Architecture stylisée originale, sans prétention d'équivalence graphique avec les références commerciales.
- Familles visuelles parfois partagées ou proches ; une combinaison époque/famille n'implique pas un modèle entièrement indépendant de tous les autres.
- Carte fixe, non procédurale, sans extension, sans sauvegarde de caméra.
- Pas de démolition, vente, déplacement ou amélioration individuelle d'un bâtiment déjà placé.
- Pas de chaîne de production de matériaux, de nourriture, de réseau d'eau ou de réseau électrique spatial.
- Emplois, énergie, pollution et bien-être gérés globalement, sans quartiers économiques autonomes ni habitants agents.
- Routes décoratives ; pas de circulation, de pathfinding ou de raccordement obligatoire.
- Pas de déclin démographique ; les conditions défavorables stoppent seulement la croissance.
- Pas de dette, réglage de taxes, commerce extérieur ou faillite élaborée.
- Recherches limitées à deux thèmes par époque, sans arbre ramifié.
- Tous les bâtiments prennent l'apparence de l'époque actuelle ; pas de conservation de styles historiques par bâtiment.
- Pas de mode pause, de vitesse réglable, de véritable calendrier jour/nuit ou de revenus d'absence.
- Pas de combat, multijoueur, audio, scénario narratif, campagne, événements ou catastrophes implémentés.
- Guide de démarrage disponible, mais pas de tutoriel interactif complet.
- Une sauvegarde principale et sa copie précédente ; pas de multi-parties, import de l'ancien jeu, cloud ou synchronisation.
- UI dessinée sur un canevas fixe mis à l'échelle : ce n'est pas une mise en page fluide native indépendante pour chaque résolution. Les petites fenêtres réduisent aussi la taille des textes.
- Pas d'installateur, signature d'exécutable, paquet de distribution, publication ou raccourci de Bureau créé pendant la session.
- Pas de dépôt Git, branche, commit ou pull request créé pendant ce travail ; le dossier inspecté ne montrait pas de répertoire `.git`.

## 21. Repères pour une prochaine intervention

1. Relire ce document et les consignes `AGENTS.md` avant une modification.
2. Distinguer les souhaits du propriétaire, le code existant et les paramètres provisoires décrits ici.
3. Pour une demande graphique, examiner `BuildingArt.cs` et les planches ; pour l'interface, `DesktopUI.cs` ; pour les mécaniques et sauvegardes, `GameModel.cs`.
4. Préserver `civilisation.xml`, sa copie et les éventuels fichiers illisibles ; le dossier utilisateur est distinct du dossier de sources.
5. Après modification de code, compiler et effectuer les vérifications adaptées à la modification ; les scripts disponibles sont indiqués en section 18.
6. Vérifier visuellement les nouveaux aperçus lorsque le rendu ou la disposition change, en particulier à 1500 × 940 et en petite fenêtre.
7. Ne pas annoncer une nouvelle validation manuelle en jeu à partir de seuls tests hors écran.
8. Ne pas traiter les limites ci-dessus comme un accord implicite pour élargir le jeu.
9. Ne modifier à nouveau `PROJECT.md` qu'avec l'autorisation explicite du propriétaire et conserver la distinction entre vision, historique et état du prototype.

Cette consolidation enregistre le travail réalisé jusqu'à la refonte de l'interface et la présente demande de traçabilité, sans ajouter de mécanique au jeu.

## 22. Vie du village et optimisations : complément à la consolidation initiale

### 22.1. Demandes complémentaires du propriétaire

- Donner vie au village avec des habitants qui se déplacent, des animaux et de petits événements.
- Corriger les ralentissements apparus après cet enrichissement.
- Exploiter davantage les capacités des PC : RAM, CPU et GPU.
- Enregistrer ces travaux dans le présent document. Cette autorisation couvre la présente mise à jour documentaire ; les modifications futures restent soumises aux consignes d'`AGENTS.md`.

Ces travaux préservent les systèmes de gestion, les huit époques, les constructions, les recherches et les sauvegardes. Les scènes ambiantes ne créent pas de nouvelle ressource, récompense ou règle économique.

### 22.2. Vie du village réalisée

`AmbientLife.cs` gère les acteurs, les trajets et les scènes ; `AmbientRendering.cs` dessine habitants, animaux, oiseaux et notifications. `LifePreview.cs` produit une démonstration hors écran.

- Les habitants marchent entre les constructions, s'arrêtent et échangent ; leur tenue évolue avec l'époque et certains portent un panier.
- Les parcours terrestres contournent bâtiments, arbres et rivière. Ils sont actualisés après une construction ou un changement d'époque ; une construction éloignée ne téléporte pas les acteurs.
- Le nombre de personnages visibles dépend de la population, avec un plafond de 32 promeneurs. Ils représentent l'ambiance de la communauté et ne sont pas la simulation individuelle de chaque habitant du compteur.
- Quatre animaux terrestres au maximum et deux canards complètent la scène. Cerfs et lapins accompagnent les débuts ; chèvres et chiens apparaissent ensuite ; chiens et lapins caractérisent la ville contemporaine. Les canards restent sur la rivière. Des oiseaux traversent la vallée.
- Une première scène intervient après environ trois secondes, puis les rencontres, pauses entre voisins, scènes de marché lorsqu'il existe et vols d'oiseaux alternent. Les notifications durent treize secondes ; l'intervalle entre événements est d'environ 32 à 45 secondes.
- Les animaux alternent marche et pauses. L'animation est distincte de `SaveData`, redémarre au chargement et ne change pas le format de sauvegarde ni les revenus.

Commande de démonstration : `Verdelia.exe --render-life tmp/ambiance-preview` ; elle produit 40 images PNG et un aperçu fixe. `apercu-village-vivant.png` et `village-vivant.gif` montrent une scène préparée sans utiliser la partie du joueur.

### 22.3. Première optimisation du rendu logiciel

Les ralentissements provenaient notamment du dessin et du redimensionnement répétés avec GDI+. `RenderResources.cs` réutilise les images à leur résolution d'affichage, les limites visibles des sprites et les polices. La lecture directe des pixels remplace les nombreux appels `GetPixel` pour les recadrages.

`MapCache.cs` met en cache terrain et chemins, réutilise les arbres et les index de carte, et regroupe les acteurs par case pour préserver l'ordre isométrique. Les objets hors champ sont ignorés. Les caches sont invalidés lorsque la carte, la caméra, la taille de fenêtre ou les données de placement le nécessitent.

Lors de cette première étape, le cache des images redimensionnées était limité à 96 images et 32 Mio ; **la version actuelle porte ces plafonds à 256 images et 96 Mio**. Ces plafonds excluent les images sources, le terrain, les arbres et les autres données du programme : ils ne sont pas une limite de mémoire totale du processus.

Le rendu logiciel vise 30 images/s avec un timer de 33 ms. L'économie conserve ses pas de 100 ms et l'ambiance ses pas de 1/60 s. Lorsque la fenêtre est réduite, le dessin s'arrête et le timer passe à 250 ms ; simulation et sauvegardes continuent.

Mesures historiques hors écran à 1500 × 940, sur 60 images après échauffement :

| Bâtiments | Avant optimisation GDI+ | Après optimisation GDI+ |
| --- | ---: | ---: |
| 2 | 36,94 ms/image | 19,55 ms/image |
| 80 | 220,77 ms/image | 32,68 ms/image |
| 200 | 528,40 ms/image | 53,48 ms/image |

`PerformanceBench.cs` et `Mesurer.cmd` permettent de refaire les mesures logicielles. Les rapports historiques sont `performances-avant.txt` et `performances-apres.txt` ; `Mesurer.cmd` écrit `performances-mesure.txt`.

### 22.4. Accélération matérielle actuellement livrée

Le jeu utilise maintenant **un rendu OpenGL matériel** dans une surface Windows Forms. Il reste un jeu isométrique en 2,5D : l'accélération GPU n'ajoute ni caméra orbitale ni terrain 3D. Le dessin procédural original des bâtiments est conservé.

- `NativeGpu.cs` crée et libère le contexte OpenGL Windows, vérifie le pilote matériel, gère les textures, la composition, les transparences prémultipliées, le découpage du champ et les captures du framebuffer. Les images sont converties du format mémoire GDI+ vers le format de texture attendu.
- `GpuSurface.cs` héberge la surface graphique et la présentation des images.
- `GpuGameRenderer.cs` compose terrain, bâtiments, arbres, habitants, animaux, oiseaux, ombres, fumées, moulin animé, placement et interface. L'ordre de profondeur et les interactions de construction restent cohérents avec le rendu logiciel.
- Au démarrage normal, le jeu essaie automatiquement le pilote matériel. Le timer vise environ 60 images/s (16 ms). C'est une cible, dépendante du pilote, de la scène et de Windows.
- Les textures sont réutilisées et mises à jour lorsque leur révision change. Le cache GPU a un budget de 256 Mio, alimenté à la demande et évincé au besoin. Les textures des poses d'acteurs sont également réutilisées, avec un cache CPU plafonné à 768 images.
- La préparation des grandes images peut utiliser jusqu'à huit tâches CPU parallèles, selon les processeurs logiques disponibles. Le rendu OpenGL reste exécuté sur le fil de l'interface ; toute la simulation n'a pas été parallélisée.
- L'interface est dessinée dans une image transparente mise en cache, puis composée par le GPU. Son contenu est recalculé lorsque ses données changent, environ dix fois par seconde pendant la simulation ; la carte et les animations peuvent être rendues à chaque image.
- Les mouvements de souris, clics, molette et déplacements de caméra sont relayés par la surface GPU. Les ressources graphiques sont libérées à la fermeture ou lors d'un retour au rendu logiciel.
- Si le pilote matériel est indisponible ou si le rendu échoue, le jeu conserve ou retrouve le rendu GDI+ à 30 images/s. `Verdelia.exe --software` permet de forcer ce mode.
- `graphics.log`, écrit dans le dossier de l'application lorsque cela est possible, indique le pilote utilisé ou la raison du retour au logiciel. Les tests en mode `Preview` n'écrivent pas ce journal.

Le PC de validation utilise **NVIDIA GeForce RTX 4070 Ti SUPER/PCIe/SSE2**, avec **OpenGL 4.6.0 NVIDIA 617.14**. Le diagnostic confirme un pilote matériel et huit tâches CPU disponibles pour la préparation. Aucune modification des réglages globaux Windows, de priorité ou d'affinité du processus n'est appliquée. Les budgets RAM/GPU sont des plafonds de caches et ne réservent pas toute cette mémoire au lancement ; ils n'imposent pas non plus une utilisation maximale du matériel.

### 22.5. Mesures GPU finales et portée des résultats

`GpuBench.cs` et `MesurerGPU.cmd` mesurent trois scènes à 1500 × 940, avec 60 images par série après préparation. Une synchronisation `glFinish` inclut la fin du travail GPU dans la mesure. Le rapport est `performances-gpu.txt` et la capture est `apercu-gpu.png`.

Deux séries sont distinguées : un pas simulé de 0,1 s par image force les changements de l'interface à chaque image ; un pas de 1/60 s correspond à sa cadence normale de réutilisation. Les valeurs suivantes sont celles du dernier passage de validation :

| Bâtiments | Interface modifiée à chaque image : moyenne / médiane / p95 | Cadence normale : moyenne / médiane / p95 | Première image à froid | Textures à cadence normale |
| --- | --- | --- | ---: | ---: |
| 2 | 9,80 / 9,78 / 10,82 ms | 1,84 / 0,26 / 9,65 ms | 251,72 ms | 19,6 Mio |
| 80 | 10,63 / 10,71 / 11,87 ms | 2,38 / 0,75 / 10,48 ms | 171,26 ms | 31,5 Mio |
| 200 | 11,23 / 11,26 / 12,58 ms | 3,02 / 1,39 / 10,93 ms | 174,34 ms | 31,1 Mio |

Pour 200 bâtiments, la comparaison avec les 53,48 ms du rendu logiciel optimisé donne environ 11 ms en sollicitant toute l'interface à chaque image. Les quelque 3 ms de la seconde série incluent en plus le bénéfice de la réutilisation normale de l'interface. Il ne faut pas présenter ces deux conditions comme identiques. La préparation à froid reste plus coûteuse que les images suivantes.

Ces mesures hors écran ne sont pas une mesure du nombre d'images effectivement présentées à l'écran et ne garantissent pas les mêmes performances sur tous les PC, résolutions ou pilotes. Elles ne remplacent pas une session prolongée en jeu.

### 22.6. Vérifications finales effectuées

`Compiler.cmd` a recompilé `Verdelia.exe` avec succès. `Compiler.cmd`, `Verifier.cmd` et `Mesurer.cmd` incluent désormais les trois sources du rendu GPU. `LISEZ-MOI.md` décrit les modes graphiques, les caches, les commandes et les limites des mesures.

**79 vérifications automatisées ont réussi** lors du passage final :

- 31 contrôles de simulation et sauvegarde, déjà décrits en section 19.1.
- 17 contrôles d'interface, contre 14 dans la consolidation initiale : ajout de la réutilisation du terrain, de l'actualisation des index après construction et de la limite du cache CPU à 96 Mio.
- 17 contrôles d'ambiance dans `AmbientTests.cs` : présence et mouvement des acteurs ; première scène et disparition des notifications ; validité prolongée des trajets et canards ; séparation de l'économie ; absence de téléportation après construction éloignée ; contournement des obstacles ; refus des bâtiments et de l'eau pour les trajets terrestres ; alternance des scènes ; indépendance du découpage temporel ; recalcul après construction ; adaptation de la faune aux époques ; plafond d'acteurs ; carte pleine ; durées invalides.
- 14 contrôles GPU dans `GpuTests.cs`, lancés par `VerifierGPU.cmd` sur le pilote NVIDIA matériel : contexte et lecture du framebuffer ; couleurs et transparences ; absence de mutation des données de partie ; réutilisation de l'interface ; Mobiliser ; placement ; recherche ; redimensionnement et marges ; sélection en petite fenêtre ; huit époques et animaux ; budget textures après zoom et changements d'époque ; activation automatique du matériel ; retour au logiciel sur erreur injectée ; rendu GDI+ utilisable après ce retour.

Les tests utilisent des parties temporaires et ne modifient pas la sauvegarde du joueur. `apercu-gpu.png` et `apercu-gpu-petite-fenetre.png` ont été ouverts et inspectés visuellement. Les contrôles de clic utilisent des entrées simulées ; ils ne constituent pas une validation manuelle prolongée.

`GpuProbe.cs` et son exécutable de diagnostic, ainsi que `sonde-gpu.png`, ont servi à vérifier le pilote et une première capture matérielle. `GpuBench.exe` et `GpuTests.exe` sont les exécutables auxiliaires produits par leurs scripts. Les captures et rapports servent de traces techniques ; ils ne sont pas des sauvegardes de progression.

### 22.7. Repères actualisés pour la suite

Pour jouer avec cette version, fermer l'ancienne instance puis lancer `Jouer.cmd`, ou lancer le nouvel exécutable compilé. Pour vérifier une modification, utiliser `Verifier.cmd` puis `VerifierGPU.cmd` lorsqu'elle concerne le rendu matériel. Les scripts GPU nécessitent un pilote matériel utilisable pour reproduire les résultats de cette machine. `Mesurer.cmd` et `MesurerGPU.cmd` permettent de distinguer les performances des deux modes.

Les mentions anciennes « pas de circulation, de pathfinding » et « pas d'événements » restent valables pour les systèmes de gestion et les événements économiques, mais ne décrivent plus l'ambiance visuelle : les acteurs décoratifs disposent maintenant de parcours et de petites scènes. Le jeu n'a toujours pas de simulation individuelle économique des habitants, de réseau routier fonctionnel ou de catastrophe. Les autres limites produit de la section 20 restent applicables sauf changement explicitement décrit dans ce complément.

Cette mise à jour consigne les fonctionnalités déjà réalisées et les résultats réellement obtenus ; elle n'ajoute pas de nouvelle fonctionnalité au jeu ni d'engagement sur une utilisation maximale du PC.

