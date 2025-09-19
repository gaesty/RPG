# Sujet de Projet — RPG Textuel en C# type Link like (avec Design Patterns)


## 🔧 Contraintes techniques

* **Langage** : C# (version récente, .NET 7+ recommandé).
* **Interface** : **100% textuelle** (Console). Pas d’UI graphique.
* **Architecture** : séparation minimale des couches :
* **Qualité** : SOLID, exceptions gérées, commentaires parcimonieux mais utiles.

---

## 📋 Cahier des charges fonctionnel (à implémenter)

1. **Choix du personnage** au démarrage (classe/archétype, ex. Guerrier, Voleur, Mage) avec **Builder**.
2. **Choix de la difficulté** (*Facile/Normal/Difficile*) impactant la génération des ennemis, les dégâts, le loot.
3 **Choix du nombre d’étages** du donjon avant la partie (ex. 3–20), avec progression **étage par étage**.
4. **Au moins un combat par étage** (rencontres garanties ; possibilité de mini-événements non-combat en bonus).
5. **Génération aléatoire** des ennemis **et** de leurs attaques.
6. **Système de modules optionnels** activables/désactivables à chaud :

   * **Couleur console** (mise en forme ANSI, thèmes clair/sombre)
   * **God mode** (module *debug* : invincibilité, reveal map, skip étage)

> Tous ces points sont **obligatoires** dans la version finale. Le README doit préciser **où** chaque exigence est traitée dans le code et **quels patterns** y sont liés.

---


## 🗓️ Planning conseillé (8 itérations)

1. Boot & Boucle de jeu
2. **Configuration de partie** (choix perso, difficulté, étages)
3. Personnages & Combat simple
4. Ennemis & Génération
5. Système d’effets/états
6. Inventaire & Objets
---

### 1) Démarrage & configuration de partie

```
> help
Commands: help, newgame, config show, start, stats, move <dir>, fight, inv, use <item>, equip <item>, save <slot>, load <slot>, module <cmd>, quit

> newgame
Création d’une nouvelle partie.
Choisissez une classe: [1] Guerrier  [2] Voleur  [3] Mage
> 2
Classe choisie: Voleur (ATK+ critique, DEF-)
Choisissez une difficulté: [1] Facile  [2] Normal  [3] Difficile
> 3
Difficulté: Difficile (ennemis +30% HP/ATK, loot -20%)
Nombre d’étages du donjon ? (3-20)
> 7
Partie configurée. Tapez `start` pour entrer dans le donjon.

> config show
Classe: Voleur | Difficulté: Difficile | Étages: 7 | Seed: (sera générée au start)

> start
Vous entrez à l’étage 1/7 (Catacombes).
Un **Squelette Agile** apparaît !
```

### 2) Combat au tour par tour, attaques aléatoires, effets

```
> fight
[Tour 1]
Vous attaquez (Style: Aggressif) : 12 dmg.
Squelette Agile utilise **Entaille Rapide** (aléatoire) : 6 dmg.
Effet appliqué: **Saignement(2t)**.

[Tour 2]
Effet Saignement: -2 HP.
Vous utilisez *Poudre Aveuglante*: l’ennemi est **Aveuglé(1t)**.
Squelette Agile rate son attaque.

[Tour 3]
Vous portez un coup critique ! 20 dmg. L’ennemi est vaincu.
Loot: 12 or, *Dague Ébréchée*.
```


Bon courage vous avez jusqu'a vendredi  13h !
