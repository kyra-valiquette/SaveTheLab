# Save The Lab - Projet Final jeux vidéos
## 1. Informations générales

- **Nom de l'équipe :** SaveTheLab
- **Membres :** Kyra Valiquette
- **Titre provisoire du jeu :** SaveTheLab
- **Version de Unity :** 6000.4.5f1

## 2. Description du jeu

Ce projet consiste en la création d'un prototype de jeu vidéo en 3D. Le joueur contrôle un robot qui doit explorer un environnement, interagir avec certains éléments et éviter les dangers présents dans le niveau.

## 3. Commandes du personnage

| Action | Commande |
|---|---|
| Avancer | W |
| Reculer | S |
| Aller à gauche | A |
| Aller à droite | D |
| Regarder autour | Souris |
| Libérer le curseur | Échap |
| Verrouiller le curseur | Clic gauche |

## 4. Interactions présentes dans le prototype

Le prototype comprend les interactions suivantes :

- **Déplacement du personnage :** Le joueur peut se déplacer dans l'environnement 3D à l'aide du clavier et regarder autour de lui avec la souris.
- **Collecte de crystaux :** Le joueur peut ramasser des crystaux dispersées dans le niveau. Un compteur permet de suivre le nombre de crystaux collectées.
- **Porte de sortie :** Une porte reste fermée jusqu'à ce que le joueur ait collecté le nombre de crystaux requis. Une fois l'objectif atteint, la porte s'ouvre.
- **Zone dangereuse :** Si le joueur entre en contact avec une zone dangereuse, il est téléporté à son point de réapparition.
- **Ennemi :** Un robot ennemi patrouille entre plusieurs points de passage. Lorsqu'il détecte le joueur à proximité, il le poursuit. Si le joueur s'éloigne suffisamment, l'ennemi reprend sa patrouille. Si l'ennemi rattrape le joueur, celui-ci réapparaît à son point de départ.
- **Interface de mission :** Un écran d'introduction permet de démarrer la partie. À la fin de la mission, un écran de réussite s'affiche et permet de recommencer.

## 5. Répartition du travail

| Membre | Responsabilités |
|---|---|
| Kyra Valiquette | Tout |

## 6. Ressources externes utilisées

Les ressources externes utilisées dans le projet comprennent les modèles 3D, les textures, les effets sonores, les musiques et les autres éléments provenant de sources externes.

| Ressource | Source / Lien | Utilisation |
|---|---|---|
| Minimal Scifi Pack | https://assetstore.unity.com/publishers/114715 | Textures, détails, décorations |
| Translucent Crystals | https://assetstore.unity.com/packages/3d/environments/fantasy/translucent-crystals-106274 | Les crystaux qu'il faut collecter |
| Ennemi | https://assetstore.unity.com/packages/3d/characters/robots/3d-character-sci-fi-robots-bundle-227142 | L'ennemi qui te court après |
| Animation ennemi | https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271 | L'animation du robot ennemi |


## 7. Problèmes connus

- L'écran first person quand tu maximize l'écran bug / lag.