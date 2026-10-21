# Verdélia — À travers les âges

Premier prototype jouable de construction et de gestion en 2,5D pour Windows,
réalisé à partir de `PROJECT.md`. Le document de vision reste inchangé.
Ce prototype pose les systèmes de base ; il ne constitue pas encore un jeu
ayant la profondeur ou le contenu d'Anno ou de Cities: Skylines.

## Jouer

Double-cliquer sur **Jouer.cmd**. Il compile les sources avec le compilateur
Microsoft .NET Framework 4.x de Windows, puis ouvre **Verdelia.exe**.
Après compilation, l'exécutable peut aussi être lancé directement.
Fermer le jeu avant de recompiler. Aucun téléchargement ni compte nécessaire.
Le lanceur n'a pas besoin des droits administrateur.

En cas d'échec, consulter `compilation.log`. Windows 10/11 64 bits et .NET Framework
4.x sont nécessaires. L'application utilise Windows Forms et un rendu
isométrique accéléré par OpenGL lorsque le pilote graphique le permet,
avec un secours GDI+. Les ressources sont dessinées localement.

## Premiers pas

1. La tribu commence avec huit habitants, un abri, un foyer et 160 pièces.
2. Cliquer sur **Mobiliser**, ou appuyer sur **Espace**, pour obtenir des pièces.
3. Choisir un bâtiment à droite, puis cliquer une parcelle libre pour le placer.
   Le prix est débité au placement. Échap quitte le mode construction.
4. Un commerce ou un atelier génère des revenus automatiques. Les travailleurs
   et l'énergie déterminent la production effective.
5. Construire des habitats pour accueillir de nouveaux habitants. La croissance
   demande des places, de l'énergie et un bien-être supérieur à 35 %.
6. Les lieux de savoir accélèrent la recherche. Ouvrir **Recherche**, acquérir
   les deux découvertes puis réunir habitants et argent pour changer d'époque.
   Les conditions exactes apparaissent dans ce panneau.

Les bonus des découvertes sont permanents. Les bâtiments et habitants restent
présents au changement d'époque ; leur architecture et leur nom évoluent.
Les constructions de nature réduisent la pollution et augmentent le bien-être.
Les quartiers denses se débloquent aux âges des métaux.

Molette : zoom. Glisser avec le clic droit : déplacer la caméra. Touche Début :
recentrer. Cliquer sur un bâtiment : inspecter. Ctrl+S : sauvegarder.
Le nombre affiché pour l'énergie indique **production / besoin**.

## Vie du village

Des habitants animés circulent entre les constructions, s'arrêtent et échangent.
Chaque époque possède désormais une silhouette propre : peaux et cuir au
Paléolithique, tenues tissées au Néolithique, tuniques et attaches aux âges des
métaux, drapés dans l'Antiquité, capuchons et tabliers médiévaux, manteaux et
coiffes à l'époque moderne, casquettes et vêtements ouvriers à l'ère
industrielle, puis vestes, jeans, chaussures claires et sacs contemporains.
Ce sont des interprétations artistiques stylisées. Couleurs de peau, vêtements,
coiffures et accessoires varient entre personnages. Marche articulée, vue de
face ou de dos et miroir latéral suivent le déplacement. Certains portent un
panier ou une sacoche. `habitants-par-epoque.png` présente trois variantes
de chacune des huit périodes. Les déplacements
contournent les bâtiments, les arbres et la rivière, et les parcours sont
recalculés après une construction ou un changement d'époque.

La faune varie : cerfs et lapins aux débuts du jeu, chèvres et chiens dans
les villages des époques suivantes, puis chiens et lapins dans la ville
contemporaine. Des canards nagent sur la rivière et des oiseaux traversent
la vallée. Les animaux terrestres alternent marche et pauses.

Après environ trois secondes, une première scène de vie apparaît : rencontre
autour du foyer ou pause entre voisins. D'autres moments alternent ensuite,
comme l'animation du marché lorsqu'il existe et les vols d'oiseaux. Chaque
notification dure treize secondes, avec un nouvel événement toutes les
32 à 45 secondes environ. Ces scènes sont visuelles : aucun bonus, malus,
paiement, ressource animale ou choix obligatoire n'a été ajouté.

Les personnages visibles représentent l'ambiance de la communauté, pas chaque
habitant du compteur. Leur nombre suit la population avec un maximum de
32 promeneurs, quatre animaux terrestres et deux canards. Cette animation
reste distincte de la simulation économique et ne modifie pas le format de
sauvegarde. Elle redémarre au chargement d'une partie.

## Précisions de gestion

Les prix augmentent à chaque achat d'une même famille.
Les revenus indiqués sur les fiches sont des bases, avant les multiplicateurs.
Les routes apparaissent autour des bâtiments ; elles sont visuelles et ne
conditionnent pas leur fonctionnement dans cette version.

## Sauvegarde

Enregistrement toutes les quinze secondes, après une construction, une
recherche, un changement d'époque et à la fermeture dans :

`%LOCALAPPDATA%\Verdelia\civilisation.xml`

La version précédente est conservée dans `civilisation.xml.bak`. Si le fichier
principal est illisible, le jeu tente de récupérer cette copie et conserve
le fichier endommagé dans un fichier `.illisible-...`. Si les deux
fichiers sont illisibles, il refuse de les écraser et indique leur emplacement.
**Repartir** demande confirmation avant de remplacer la partie actuelle.
Les anciens fichiers `partie.xml` des prototypes précédents restent distincts ;
cette version ne les importe pas. La simulation avance pendant que le jeu
est ouvert ; aucun revenu d'absence n'est calculé.

## Repères historiques

Huit étapes de jeu : Paléolithique, Néolithique, âges des métaux, Antiquité,
Moyen Âge, époque moderne, ère industrielle, époque contemporaine.

Ce sont des repères de conception, pas une chronologie universelle. Les
périodes se recouvrent selon les régions : l'Antiquité commence avec l'écriture
au Proche-Orient, tandis que la protohistoire se poursuit ailleurs. Le
Néolithique apparaît vers 10 000 av. J.-C. au Proche-Orient et atteint la France
beaucoup plus tard. Les bornes affichées sont volontairement approximatives.
L'époque contemporaine commence traditionnellement à la fin du XVIIIe siècle ;
le jeu en sépare une étape industrielle et une étape depuis le milieu du XXe.
Les technologies sont des thèmes de progression, pas les dates exactes de leur
invention. Le feu, en particulier, existait bien avant la fin du Paléolithique.

Sources consultées :

- [Inrap — Préhistoire](https://multimedia.inrap.fr/atlas/Nimes/Syntheses/periodes-chronologiques/p-20805-La-Prehistoire.htm)
- [Inrap — Néolithique](https://multimedia.inrap.fr/archeologie-preventive/periode/7/Neolithique)
- [Inrap — Protohistoire et métallurgie](https://multimedia.inrap.fr/atlas/Nimes/Syntheses/periodes-chronologiques/p-20806-La-Protohistoire.htm)
- [Inrap — Époques moderne et contemporaine](https://multimedia.inrap.fr/atlas/Rennes/syntheses/periodes-chronologiques/p-21135-Les-periodes-moderne-et-contemporaine.htm)
- [Ministère de la Culture — Périodes](https://archeologie.culture.gouv.fr/fr/grands-sites-archeologiques-chrono)

## Développement et validation

### Matières et éclairage

Les modèles restent des volumes isométriques procéduraux originaux. Les faces
ont un éclairage directionnel cohérent : les murs exposés reçoivent davantage
de lumière, les pieds des murs et les raccords sont plus sombres. La pierre
et la brique ont des blocs de teintes irrégulières, des joints et des arêtes
éclairées ; les matériaux conservent un grain déterministe. Les toits ont une
épaisseur visible, des faîtages et une ombre sous leur débord. Les fenêtres
présentent des embrasures sombres, des appuis et des reflets pour les vitres.
Les pins naturels ont huit niveaux de branches, une face éclairée et des aiguilles.

Les ombres portées des bâtiments sont obtenues en projetant leurs faces et
poteaux sur le sol suivant une direction solaire commune. Leur longueur suit
la hauteur réelle des volumes. Les silhouettes sont réunies avant d'être
adoucies pour éviter que les faces d'un même bâtiment s'assombrissent entre
elles. Les pins utilisent une silhouette de branches projetée de la même façon.
Les ombres sont séparées des sprites sélectionnables et dessinées avant tous
les bâtiments et personnages. Elles sont calculées une seule fois par modèle
ou variante, puis réutilisées par les rendus GPU et logiciel.

Le soleil est fixe. Les ombres portées sont reçues par le sol ; ce système
2,5D ne calcule pas les ombres d'un bâtiment sur la façade d'un autre ni un
éclairage global 3D. Les ombres sous les toits et dans les creux sont intégrées
aux modèles. Le foyer conserve son aspect lumineux sans ajouter de cycle jour/nuit.
`apercu-eclairage.png` et `apercu-eclairage-logiciel.png`, produits par
`VerifierGPU.cmd`, montrent une scène préparée avec quatre bâtiments médiévaux.

### Optimisation du rendu

Le jeu active automatiquement le rendu OpenGL matériel et vise environ
60 images par seconde, selon la scène et les performances du
PC. Le terrain, les bâtiments, les personnages et l'interface sont composés
par le GPU. Une horloge monotone commune au timer et au rendu fait avancer
les habitants même pendant un déplacement continu de la caméra, lorsque les
messages de souris retardent le timer Windows. Un même intervalle n'est pas
compté deux fois. L'économie est mise à jour
séparément par pas de 100 ms ; l'ambiance utilise des pas de 1/60 s. Lorsque
la fenêtre est réduite, le dessin s'arrête et le timer passe à 250 ms, tandis
que la simulation et les sauvegardes continuent.

`FramePump`, dans `GpuSurface.cs`, ordonnance les images avec des échéances
absolues et un seul rappel UI en attente, sans boucle d'attente active. Le
timer Windows de simulation est séparé du dessin et fonctionne toutes les
100 ms. L'ordonnanceur dispose d'une précision temporelle de 1 ms pendant son
activité ; cette demande est libérée à la minimisation ou à la fermeture.
Le rendu reste sur le fil UI propriétaire du contexte OpenGL. Lorsque le
pilote accepte ce réglage, sa synchronisation verticale implicite est désactivée
pour éviter un second limiteur en plus de l'ordonnanceur. Le pilote et le
compositeur Windows peuvent toutefois imposer leur propre comportement.

Les bâtiments et les miniatures sont redimensionnés une fois à la résolution
réelle de la fenêtre, puis recopiés directement. Ce cache peut conserver jusqu'à
4 Gio et 16 384 images (hors images sources, terrain et arbres). La compilation
du jeu cible explicitement les processus 64 bits. Les 4 Gio sont un budget de
cache, sans réservation au lancement ni obligation de les remplir ; la mémoire
totale du processus comprend aussi les autres ressources du programme.
En mode logiciel, terrain et chemins sont recalculés si la carte, la caméra,
la taille de fenêtre ou le mode de placement change. En mode GPU, leur géométrie
est conservée dans une liste OpenGL : déplacer la caméra applique une translation,
sans redessiner ni renvoyer une grande image de terrain. Construction, zoom,
changement d'échelle ou activation de la grille actualisent cette géométrie.
Les arbres et polices sont réutilisés. Les
éléments hors du champ sont ignorés, et les acteurs sont regroupés par case.
Le recadrage des miniatures lit directement les pixels en mémoire au lieu
d'effectuer des centaines de milliers d'appels `GetPixel`.

`RenderResources.cs` gère les images redimensionnées et polices ; `MapCache.cs`
gère le terrain, les arbres, l'index de carte et les cases des acteurs.
Les détails graphiques, habitants et animaux sont conservés.

`NativeGpu.cs`, `GpuSurface.cs` et `GpuGameRenderer.cs` assurent le rendu
matériel. Les textures sont conservées dans un cache GPU de 256 Mio maximum,
alimenté à la demande : ce budget n'est pas une réservation de mémoire.
Sur un pilote compatible, les images GDI+ sont transférées directement au
format BGRA prémultiplié, sans copie ni permutation de leurs canaux par le CPU.
Les textures utilisent leurs dimensions exactes et sont actualisées avec
`glTexSubImage2D` ; leur allocation n'est pas répétée à chaque changement.
La conversion de secours peut encore utiliser jusqu'à huit tâches CPU parallèles
selon les processeurs logiques disponibles. Le dessin OpenGL reste sur le fil
de l'interface. Le cache des poses est partagé par les rendus GPU et logiciel,
avec un maximum de 2 048 images. Les buffers de recherche de trajet et la liste
de destinations proches sont réutilisés ; une grille d'occupation remplace
les recherches répétées dans tous les bâtiments lors du recalcul des parcours.

Les compteurs et l'événement ambiant sont actualisés dans leurs seules régions,
environ dix fois par seconde. Les panneaux fixes restent en cache. Seuls les
rectangles modifiés sont renvoyés au GPU, y compris en 4K, sans réduire la
résolution de l'interface. Un changement de disposition, d'époque, de sélection,
d'accessibilité des achats ou de survol des commandes actualise le panneau
complet. Le survol de la carte et le déplacement de l'étiquette de placement
n'obligent plus à redessiner toute l'interface.

Si le pilote matériel manque ou si le rendu échoue, le jeu revient au rendu
GDI+ visant 30 images par seconde. Pour le forcer manuellement, lancer
`Verdelia.exe --software`. `graphics.log` indique le pilote réellement utilisé
ou la raison du retour au rendu logiciel. Aucun réglage global de Windows,
priorité de processus ou allocation forcée de toute la mémoire du PC n'est appliqué.

`PerformanceBench.cs` et `Mesurer.cmd` permettent de reproduire des mesures
hors écran sur trois scènes à 1500 × 940, avec 60 images après échauffement.
Les mesures initiales et optimisées sont conservées dans
`performances-avant.txt` et `performances-apres.txt`. `Mesurer.cmd` écrit une
nouvelle mesure dans `performances-mesure.txt`. Ces durées mesurent le calcul
du rendu, pas le nombre exact d'images affichées par seconde sur tous les PC.

`MesurerGPU.cmd` compile et lance `GpuBench.cs`, écrit `performances-gpu.txt`
et produit `apercu-gpu.png`. Les mesures attendent la fin du travail GPU.
Sur la RTX 4070 Ti SUPER testée à 1500 × 940 avec 200 bâtiments, le rendu
prend environ 3,15 ms par image avec des compteurs actualisés à chaque image,
contre environ 11 ms avant les mises à jour partielles et 53 ms pour le précédent
rendu logiciel optimisé. Avec la cadence normale
de l'interface, la moyenne GPU est d'environ 1,38 ms. Ces mesures hors écran ne
garantissent pas la même cadence en jeu sur toutes les configurations.
Avant l'ajout des ombres détaillées, le cache GPU de cette scène utilisait environ
23 Mio. Avec les ombres et avant le transfert natif, il utilisait environ 71 Mio.
Avec les dimensions exactes et les nouveaux habitants, il utilise environ
36,5 Mio, toujours dans le budget de 256 Mio. Le terrain n'est plus stocké dans une texture.
Une série supplémentaire mesure 60 images
avec déplacement de caméra. Pour 200 bâtiments, elle passe de 16,42 ms avant
le correctif du 20 octobre 2026 à environ 3,31 ms par image sur cette machine.
`performances-gpu-avant-camera.txt` conserve le relevé précédent ; les nouvelles
mesures sont dans `performances-gpu.txt`. Le passage avec les seuls matériaux
et ombres détaillés mesurait environ 2,75 ms en déplacement pour 200 bâtiments ;
le dernier passage avec les mises à jour partielles mesure environ 1,54 ms.
La première génération des modèles et ombres est plus coûteuse : environ
0,39 s pour cette scène, puis les images sont réutilisées.

`FrameBench.cs` et `MesurerCadence.cmd` ajoutent un test avec une véritable
boucle de messages Windows, le dessin et `SwapBuffers`, sur quatre secondes,
avec 200 bâtiments et caméra en mouvement. La surface reste masquée : il ne
mesure pas le rafraîchissement physique du moniteur ni une partie prolongée.
Les relevés sur la RTX 4070 Ti SUPER sont :

| Test de boucle Windows | Cadence mesurée |
| --- | ---: |
| Ancien timer, interface changée à chaque image, 1500 × 940 | 38,5 images/s |
| Nouvel ordonnanceur et interface partielle, même sollicitation | environ 60 images/s |
| Version finale, cadence normale, 1500 × 940 | 59,7 images/s |
| Nouvel ordonnanceur avant interface partielle, cadence normale, 4K | 23,7 images/s |
| Version finale, cadence normale, 4K | 56,6 images/s |

Les rapports correspondants sont `cadence-avant.txt`, `cadence-apres.txt`,
`cadence-normale.txt`, `cadence-4k.txt` et `cadence-4k-apres.txt`. La comparaison
avec l'ancien ordonnanceur peut être refaite sur le code actuel avec
`MesurerCadence.cmd cadence-timer-comparaison.txt legacy`. Pour le test normal :
`MesurerCadence.cmd cadence-normale.txt pump normal`. Pour la 4K :
`MesurerCadence.cmd cadence-4k-apres.txt pump normal 4k`.
Des pointes restent possibles, notamment lors du premier calcul ou d'une
reconstruction complète de l'interface ; le maximum observé en 4K sur le dernier
test est d'environ 51 ms. Une moyenne proche de 60 ne garantit pas chaque image
en moins de 16,7 ms.

En jeu, `performance.log` est actualisé environ toutes les cinq secondes quand
la fenêtre est active. Il indique la cadence des appels de présentation GPU
(ou celle de la boucle logicielle), le pilote, la mémoire résidente du processus,
les textures GPU et l'activation du transfert BGRA. Il ne compte pas les images
physiquement visibles sur le moniteur. `graphics.log` décrit l'initialisation.
`VerifierGPU.cmd` vérifie le rendu matériel, les couleurs et transparences,
la réutilisation des textures, les interactions, les huit époques, les limites
mémoire et le secours GDI+. Les tests couvrent aussi le déplacement des habitants
pendant le glissement sans tick Windows, l'absence de double simulation et la
réutilisation de la géométrie du terrain. Ils vérifient également les ombres des
56 combinaisons époque/famille, leurs marges transparentes, l'allongement avec
la hauteur, leur mise en cache et l'absence de sélection sur les ombres.
Les tests vérifient aussi les costumes distincts des huit époques, les vues de
dos, les transferts partiels, la cohérence de l'interface en 4K et l'arrêt,
la reprise et la libération de l'ordonnanceur. Le dernier passage complet a
réussi 101 contrôles : 31 de modèle, 17 d'interface, 17 d'ambiance et 36 GPU/affichage.
Le script utilise des parties temporaires et ne modifie
pas la sauvegarde du joueur.

`GameModel.cs` : simulation, équilibre, recherches et sauvegardes XML.
`Verdelia.cs` : fenêtre, interaction et dessin isométrique.
`DesktopUI.cs` : interface de gestion PC, barre compacte de ressources,
miniatures de construction, panneau de recherche et bandeau de sélection.
La grille de placement apparaît seulement pendant la construction.
Survoler les ressources affiche le détail des revenus, de l'entretien et des
facteurs qui influencent la production.
`AmbientLife.cs` : déplacements, parcours sur cases libres, faune et scènes
ambiantes, sans modification de `SaveData`.
`AmbientRendering.cs` : personnages, animaux, oiseaux et notification de vie.
`AmbientTests.cs` : contrôles de mouvement, obstacles, animaux, événements,
temps de simulation et séparation de l'économie.
`LifePreview.cs` : génération d'une séquence de démonstration hors écran.
Commande : `Verdelia.exe --render-life tmp/ambiance-preview` (40 images PNG et
un aperçu fixe). `apercu-village-vivant.png` et `village-vivant.gif` illustrent
une scène de démonstration préparée, sans utiliser la sauvegarde du joueur.
`BuildingArt.cs` : architecture originale des huit époques, matériaux, détails,
ombres, sprites mis en cache et sélection sur la silhouette visible.
Les bâtiments sont dessinés en haute résolution puis réduits à la taille
de la carte ; aucun fichier graphique d'Age of Empires n'est utilisé.
Le zoom permet désormais une vue plus rapprochée (jusqu'à x3,2).
`apercu-architecture.png` montre la Préhistoire et le Moyen Âge ;
`catalogue-batiments.png` réunit les sept familles des huit époques.
`ApplicationIcon.cs` : génération de l'icône Windows à partir des bâtiments du jeu.
`Verdelia.ico` contient sept tailles de 16 à 256 pixels, intégrées à l'exécutable
et à la fenêtre. `icone-verdelia.png` en donne un aperçu.
Pour la régénérer après une modification graphique : `Verdelia.exe --build-icon .`,
puis recompiler avec `Compiler.cmd`.
`Compiler.cmd` : compilation seule. `Verifier.cmd` : tests du moteur et de
l'interface hors écran. Les tests utilisent des données temporaires et ne
touchent pas à la sauvegarde utilisateur. Les images `apercu*.png` permettent
de consulter le rendu sans lancer une partie.

Les coûts, seuils, bonus et rythmes sont des **valeurs provisoires du prototype**,
regroupées dans `Rules` et dans les calculs de `World` ; ils ne remplacent pas
les exigences de `PROJECT.md`. La profondeur de gestion, la variété graphique
et l'équilibrage nécessiteront des itérations avec des essais en jeu.
