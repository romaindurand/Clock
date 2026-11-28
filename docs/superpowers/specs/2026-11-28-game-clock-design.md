# Horloge de jeu sous la minimap

## Intention

Afficher l'heure de la journée Valheim sous la minimap afin que le joueur puisse lire immédiatement la phase jour ou nuit.

## Objectif

- Ajouter un texte UI enfant de la petite minimap.
- Afficher `00:00` à `21:00` pendant les 21 minutes de jour, puis `21:01` à `29:59` pendant les 9 minutes de nuit.
- Préfixer l'heure par un soleil le jour et un croissant de lune la nuit.

## Hors périmètre

- Aucun réglage, sauvegarde, dépendance externe ou changement du cycle de jeu.
- Aucune modification de la grande carte.

## Approches

1. Texte Unity ancré sous la minimap — retenue : suit l'interface du jeu et reste lisible aux résolutions courantes.
2. Surimpression `OnGUI` — écartée : le placement serait découplé de la minimap et plus fragile.

## Implémentation prévue

- Référencer les assemblies Valheim/UI déjà fournies par l'installation du jeu.
- Attendre que `Minimap.instance` et son conteneur de petite carte soient disponibles, puis y créer un `Text` Unity.
- Calculer la minute affichée avec la fraction de journée de Valheim, mettre à jour le texte, et choisir l'icône selon que la minute est avant ou après 21:00.
