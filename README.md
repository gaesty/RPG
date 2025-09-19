# RPG Console (C#) — Text-based Dungeon RPG

Un petit RPG textuel en C# (.NET 9) avec choix de classe, difficultés, étages de donjon, combats au tour par tour avec effets, génération d’ennemis aléatoires et module GODMODE.

> Langue de l’UI: Anglais (commandes), README en français.

---

## 🔧 Prérequis

- .NET SDK 9.0 (ou version compatible indiquée dans `RPG.csproj` — `net9.0`)
- Windows/PowerShell (ou autre OS avec .NET installé)

## ▶️ Lancer le jeu

```powershell
# Depuis le dossier du projet
# (Optionnel) build
 dotnet build
# Run
 dotnet run
```

Au démarrage, une invite REPL apparaît; tape `help` pour voir les commandes.

---

## 🎮 Commandes disponibles

- `help` — Liste les commandes
- `newgame` — Assistant de configuration (classe, difficulté, étages)
- `configshow` — Affiche la configuration de la partie et du joueur
- `start` — Entre dans le donjon (étage 1)
- `fight` — Lance un combat contre un ennemi généré pour l’étage courant
- `module god on|off` — Active/Désactive l’invincibilité (GODMODE)
- `quit` — Quitte le jeu

Exemples (dans le REPL):

```
> newgame
> configshow
> start
> fight
> module god on
> fight
> quit
```

---

## 🧱 Fonctionnalités principales

- Choix de la classe (Guerrier, Voleur, Mage) avec un Builder simplifié
- Difficulté (Facile/Normal/Difficile) impactant les dégâts et la santé des ennemis
- Choix du nombre d’étages et progression automatique après une victoire
- Combat au tour par tour, effets d’état:
  - Saignement (dégâts sur plusieurs tours)
  - Aveuglement (saute le prochain tour)
- Génération d’ennemis et de leurs attaques de façon aléatoire selon l’étage
- Module GODMODE activable à chaud (invincibilité)

---

## 🗂️ Structure actuelle (mono-fichier pour rapidité)

- `Program.cs`
  - Types joueur et création (Builder + Factories d’affichage)
  - Configuration de partie en mémoire
  - Combat (`CombatEngine`) + effets (`EffetType`, `Attack`)
  - Génération ennemis (`EnemyFactory`)
  - Boucle REPL et commandes
- `RPG.md` — Sujet/projet (spécification)
- `README.md` — Ce fichier

Note: tout est centralisé dans `Program.cs` pour itérer vite. Facilement refactorable en plusieurs fichiers si besoin.

---

## 🧩 Design Patterns & Architecture

- Builder
  - `PlayerBuilder` (dans `Program.cs`) construit un `Joueur` selon la classe choisie (PV/ATK de base)
- Factory / Factory Method
  - `EnemyFactory` génère un `Enemy` adapté à l’étage et sélectionne 2–3 attaques aléatoires
  - `GuerrierFactory` / `VoleurFactory` / `MageFactory` créent des providers d’affichage (flavor text)
- Strategy (projeté)
  - Les multiplicateurs de difficulté sont pour l’instant implémentés dans `CombatEngine.Fight`.
  - Peut être extrait en `IDifficultyStrategy` si tu veux isoler la logique de difficulté.
- State / Effets
  - `EffetType` + logique d’application (Saignement, Aveuglement) dans `CombatEngine`
- Modules
  - `GODMODE` géré par un booléen global et commandé via `module god on|off`.
  - Un `ColorModule` est prévu mais non implémenté dans cette version.

---

## 📋 Couverture des exigences (du sujet `RPG.md`)

1) Choix du personnage (Builder)
   - OK — `PlayerBuilder` + sélection de classe dans `newgame`.

2) Choix de la difficulté et impact
   - OK — Saisie dans `newgame`. Multiplicateurs appliqués dans `CombatEngine.Fight`:
     - Facile: +20% dégâts joueur, -20% PV ennemis
     - Normal: base
     - Difficile: -20% dégâts joueur, +20% PV ennemis

3) Choix du nombre d’étages & progression
   - OK — Saisi dans `newgame`. `start` initialise l’étage 1; après une victoire, passage à l’étage suivant.

4) Au moins un combat par étage
   - OK — `fight` déclenche un combat; la progression d’étage ne se fait qu’après une victoire.

5) Génération aléatoire des ennemis et de leurs attaques
   - OK — `EnemyFactory.CreateForFloor` choisit le type d’ennemi et 2–3 attaques aléatoires.

6) Modules optionnels (activables/désactivables)
   - GODMODE — OK via `module god on|off` (invincibilité en combat)
   - Couleur console — À faire (prochain incrément)

---

## ⚔️ Combat: détails rapides

- `CombatEngine.Fight(Joueur, Enemy, difficulty, godMode)`
  - Applique les multiplicateurs difficulté
  - Boucle de tours :
    - Effets en début de tour (saignement)
    - Tour du joueur (attaque de base, modifiée par difficulté)
    - Tour de l’ennemi (attaque aléatoire; peut appliquer saignement/aveuglement)
  - Retourne `CombatResult` (victoire/défaite/égalité)
- Progression d’étage
  - Si victoire: `_currentFloor++` ; si dépassé le total d’étages → fin du donjon
  - Si défaite/égalité: fin de la progression

---

## 🧪 Conseils d’essai

1) `newgame` → Choisir classe, difficulté, étages (ex. 5)
2) `configshow` → Vérifier les paramètres
3) `start` → Entrer à l’étage 1
4) `fight` → Combattre; si victoire, passer à l’étage suivant
5) `module god on` → Activer l’invincibilité et retester `fight`

---

## 🚧 Limites connues / Idées de suite

- Pas de sauvegarde/chargement (non requis)
- Inventaire minimal (arme, armure, potions) non implémenté (prévu)
- Pas de critiques ni de styles d’attaque du joueur (optionnel)
- Color Module (thèmes clair/sombre) à implémenter
- Extraction de la difficulté en véritable Strategy (optionnelle)
- Refactor multi-fichiers pour séparation claire (Game, Combat, Enemies, Modules, etc.)

---

## 📜 Licence

Projet pédagogique — usage libre pour l’apprentissage.
