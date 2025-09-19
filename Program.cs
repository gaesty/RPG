// TODO RPG Textuel en C#

public interface ICreationProvider
{
    void CreationPerson(string type);
}

public enum ClasseJoueur
{
    Guerrier = 1,
    Voleur = 2,
    Mage = 3
}

public class Joueur
{
    public int pv { get; set; }
    public int attaque { get; set; }
    public int loot { get; set; }

    public void Creation(int pv, int attaque, int loot)
    {
        this.pv = pv;
        this.attaque = attaque;
        this.loot = loot;
    }
}

public class GuerrierProvider : Joueur, ICreationProvider
{
    public void CreationPerson(string type)
    {
        Console.WriteLine($"Création d'un {type} : Dégats important au corps à corps");

    }
}

public class VoleurProvider : Joueur, ICreationProvider
{
    public void CreationPerson(string type)
    {
        Console.WriteLine($"Création d'un {type} : Failble dégat physique possibilité d'infiltration");
    }
}

public class MageProvider : Joueur, ICreationProvider
{
    public void CreationPerson(string type)
    {
        Console.WriteLine($"Création d'un {type} : Dégats magique à distance");
    }
}

public interface ICreationProviderFactory
{
    ICreationProvider CreatePersonProvider();
}

public class GuerrierFactory : ICreationProviderFactory
{
    public ICreationProvider CreatePersonProvider()
    {
        return new GuerrierProvider();
    }
}

public class VoleurFactory : ICreationProviderFactory
{
    public ICreationProvider CreatePersonProvider()
    {
        return new VoleurProvider();
    }
}

public class MageFactory : ICreationProviderFactory
{
    public ICreationProvider CreatePersonProvider()
    {
        return new MageProvider();
    }
}

class StartGame
{
    public static Dictionary<string, int> config(int difficulty = 2, int nombreEtage = 1)
    {
        var config = new Dictionary<string, int>
        {
            ["difficulty"] = difficulty,
            ["nombreEtage"] = nombreEtage
        };
        return config;
    }
}

// ! Builder pour créer un joueur avec des stats de base selon la classe choisie
class PlayerBuilder
{
    private ClasseJoueur _classe = ClasseJoueur.Guerrier;

    public PlayerBuilder WithClass(ClasseJoueur classe)
    {
        _classe = classe;
        return this;
    }

    // ? Construit le joueur avec les stats de base selon la classe
    public Joueur Build()
    {
        var j = new Joueur();
        switch (_classe)
        {
            case ClasseJoueur.Guerrier:
                j.Creation(pv: 100, attaque: 12, loot: 0);
                break;
            case ClasseJoueur.Voleur:
                j.Creation(pv: 80, attaque: 10, loot: 0);
                break;
            case ClasseJoueur.Mage:
                j.Creation(pv: 70, attaque: 14, loot: 0);
                break;
        }
        return j;
    }
}

// Effets d'état pour le combat
enum EffetType
{
    Aucun,
    Saignement,
    Aveuglement // Perd son prochain tour
}

// ! Attaque d'un ennemi, avec dégâts et effets optionnels
class Attack
{
    public string Nom { get; }
    public int Degats { get; }
    public EffetType Effet { get; }
    public int DureeTours { get; }

    // ? Constructeur avec paramètres
    public Attack(string nom, int degats, EffetType effet = EffetType.Aucun, int dureeTours = 0)
    {
        Nom = nom;
        Degats = degats;
        Effet = effet;
        DureeTours = dureeTours;
    }
}

// ? Ennemi avec PV, ATK et liste d'attaques
class Enemy
{
    public string Nom { get; set; } = "Ennemi";
    public int PV { get; set; }
    public int Attaque { get; set; }
    public List<Attack> Attaques { get; } = new();
}

// Factory de génération d'ennemis et de leurs attaques (aléatoires)
static class EnemyFactory
{
    private static readonly Random _rng = new();

    // Crée un ennemi adapté à l'étage en cours, avec des attaques tirées aléatoirement
    public static Enemy CreateForFloor(int floor, int difficulty)
    {
        // Détermine un "tier" grossier selon l'étage
        string[] poolNames = floor switch
        {
            <= 3 => new[] { "Squelette Agile", "Gobelin Pilleur" },
            <= 7 => new[] { "Bandit", "Zombie Titubant" },
            _ => new[] { "Garde Corrompu", "Spectre" }
        };

        string name = poolNames[_rng.Next(poolNames.Length)];

        // Base PV/ATK selon l'étage (scaling léger)
        int baseHP = 25 + Math.Max(0, floor - 1) * 3; // +3 PV par étage
        int baseATK = 5 + (floor / 3); // +1 ATK tous les 3 étages

        var enemy = new Enemy
        {
            Nom = name,
            PV = baseHP,
            Attaque = baseATK
        };

        // Pool d'attaques par archétype (simples et avec effets)
        var common = new List<Attack>
        {
            new Attack("Coup", enemy.Attaque),
            new Attack("Coup Puissant", enemy.Attaque + 2),
            new Attack("Entaille", enemy.Attaque, EffetType.Saignement, 2),
            new Attack("Sable Aveuglant", 0, EffetType.Aveuglement, 1)
        };

        // * Ajoute des attaques spécifiques selon le type d'ennemi
        switch (name)
        {
            case "Squelette Agile":
                common.Add(new Attack("Entaille Rapide", enemy.Attaque, EffetType.Saignement, 2));
                common.Add(new Attack("Coup d'Os", enemy.Attaque - 1));
                break;
            case "Gobelin Pilleur":
                common.Add(new Attack("Lancer de Caillou", enemy.Attaque - 1));
                common.Add(new Attack("Coup de Dague", enemy.Attaque + 1));
                break;
            case "Bandit":
                common.Add(new Attack("Estoc", enemy.Attaque + 1));
                common.Add(new Attack("Poudre aux Yeux", 0, EffetType.Aveuglement, 1));
                break;
            case "Zombie Titubant":
                common.Add(new Attack("Prise Malsaine", enemy.Attaque, EffetType.Saignement, 2));
                common.Add(new Attack("Écrasement", enemy.Attaque + 2));
                break;
            case "Garde Corrompu":
                common.Add(new Attack("Taillade", enemy.Attaque + 2, EffetType.Saignement, 2));
                common.Add(new Attack("Assaut", enemy.Attaque + 3));
                break;
            case "Spectre":
                common.Add(new Attack("Froid Surnaturel", enemy.Attaque));
                common.Add(new Attack("Voile Obscur", 0, EffetType.Aveuglement, 1));
                break;
        }

        // Sélectionne 2-3 attaques aléatoires du pool
        int count = 2 + _rng.Next(2); // 2 ou 3 attaques
        var chosen = common.OrderBy(_ => _rng.Next()).Take(count);
        foreach (var a in chosen)
        {
            enemy.Attaques.Add(a);
        }

        return enemy;
    }
}

// Résultat d'un combat pour piloter la progression d'étage
enum CombatResult
{
    PlayerVictory,
    PlayerDefeat,
    Draw
}

static class CombatEngine
{
    // ? Renvoie le résultat du combat pour permettre de progresser (ou non) dans le donjon
    public static CombatResult Fight(Joueur joueur, Enemy ennemi, int difficulty, bool godMode = false)
    {
        // * Multiplicateurs selon difficulté (1=Facile, 2=Normal, 3=Difficile)
        double dmgMultJoueur = difficulty switch { 1 => 1.2, 2 => 1.0, 3 => 0.8, _ => 1.0 };
        double hpMultEnnemi = difficulty switch { 1 => 0.8, 2 => 1.0, 3 => 1.2, _ => 1.0 };

        ennemi.PV = (int)Math.Ceiling(ennemi.PV * hpMultEnnemi);

        var rng = new Random();
        int tour = 1;

        int saignementJoueur = 0; // dégâts plats, ex: 2 par tour
        int toursSaignementJoueur = 0;
        int toursAveuglementJoueur = 0;

        int saignementEnnemi = 0;
        int toursSaignementEnnemi = 0;
        int toursAveuglementEnnemi = 0;

        Console.WriteLine($"Un {ennemi.Nom} apparaît !");

        while (joueur.pv > 0 && ennemi.PV > 0)
        {
            Console.WriteLine($"[Tour {tour}]");

            // Effets début de tour sur le joueur
            if (toursSaignementJoueur > 0)
            {
                joueur.pv -= saignementJoueur;
                Console.WriteLine($"Effet Saignement sur le joueur: -{saignementJoueur} PV (reste {toursSaignementJoueur - 1} tour(s)).");
                toursSaignementJoueur--;
            }

            // Tour du joueur
            if (toursAveuglementJoueur > 0)
            {
                Console.WriteLine("Vous êtes aveuglé et perdez ce tour.");
                toursAveuglementJoueur--;
            }
            else
            {
                int degatsBruts = joueur.attaque;
                int degats = (int)Math.Round(degatsBruts * dmgMultJoueur);
                ennemi.PV -= degats;
                Console.WriteLine($"Vous attaquez: {degats} dmg. (PV ennemi: {Math.Max(ennemi.PV, 0)})");
            }

            if (ennemi.PV <= 0) break;

            // Effets début de tour sur l'ennemi
            if (toursSaignementEnnemi > 0)
            {
                ennemi.PV -= saignementEnnemi;
                Console.WriteLine($"Effet Saignement sur l'ennemi: -{saignementEnnemi} PV (reste {toursSaignementEnnemi - 1} tour(s)).");
                toursSaignementEnnemi--;
            }

            // Tour de l'ennemi
            if (toursAveuglementEnnemi > 0)
            {
                Console.WriteLine($"{ennemi.Nom} est aveuglé et perd son tour.");
                toursAveuglementEnnemi--;
            }
            else
            {
            // ! Choisit une attaque aléatoire
                var atk = ennemi.Attaques[rng.Next(ennemi.Attaques.Count)];
                int dmgEnnemi = atk.Degats;
                int dmgFinal = godMode ? 0 : dmgEnnemi; // GODMODE: pas de dégâts reçus
                joueur.pv -= dmgFinal;
                Console.WriteLine($"{ennemi.Nom} utilise {atk.Nom}: {dmgFinal} dmg. (Vos PV: {Math.Max(joueur.pv, 0)})");

                if (atk.Effet == EffetType.Saignement)
                {
                    // Applique un saignement léger (ex: 2 PV/tour)
                    int dot = 2;
                    if (rng.NextDouble() < 0.8) // 80% d'appliquer si l'attaque a l'effet
                    {
                        saignementJoueur = dot;
                        toursSaignementJoueur = atk.DureeTours;
                        Console.WriteLine($"Effet appliqué au joueur: Saignement({atk.DureeTours}t)");
                    }
                }
                else if (atk.Effet == EffetType.Aveuglement)
                {
                    toursAveuglementJoueur = Math.Max(toursAveuglementJoueur, atk.DureeTours);
                    Console.WriteLine($"Effet appliqué au joueur: Aveuglement({atk.DureeTours}t)");
                }
            }

            tour++;
        }

        if (joueur.pv <= 0 && ennemi.PV <= 0)
        {
            Console.WriteLine("Match nul: vous tombez ensemble.");
            return CombatResult.Draw;
        }
        else if (joueur.pv <= 0)
        {
            Console.WriteLine("Vous êtes vaincu...");
            return CombatResult.PlayerDefeat;
        }
        else
        {
            Console.WriteLine($"L'ennemi {ennemi.Nom} est vaincu !");
            return CombatResult.PlayerVictory;
        }
    }
}

class Program
{
    // Holds the current player and game configuration
    static Joueur? _player;
    static Dictionary<string, int> _config = StartGame.config();
    static ClasseJoueur? _playerClass;
    // Module GODMODE (invincibilité) : false par défaut
    static bool _godMode = false;
    // État du donjon: en cours et étage courant
    static bool _inDungeon = false;
    static int _currentFloor = 0;

    static void Main(string[] args)
    {
        Console.WriteLine("""
                                                                                                            .         .                          
            8 888888888o.   8 888888888o       ,o888888o.        ,o888888o.          .8.                   ,8.       ,8.          8 8888888888   
            8 8888    `88.  8 8888    `88.    8888     `88.     8888     `88.       .888.                 ,888.     ,888.         8 8888         
            8 8888     `88  8 8888     `88 ,8 8888       `8. ,8 8888       `8.     :88888.               .`8888.   .`8888.        8 8888         
            8 8888     ,88  8 8888     ,88 88 8888           88 8888              . `88888.             ,8.`8888. ,8.`8888.       8 8888         
            8 8888.   ,88'  8 8888.   ,88' 88 8888           88 8888             .8. `88888.           ,8'8.`8888,8^8.`8888.      8 888888888888 
            8 888888888P'   8 888888888P'  88 8888           88 8888            .8`8. `88888.         ,8' `8.`8888' `8.`8888.     8 8888         
            8 8888`8b       8 8888         88 8888   8888888 88 8888   8888888 .8' `8. `88888.       ,8'   `8.`88'   `8.`8888.    8 8888         
            8 8888 `8b.     8 8888         `8 8888       .8' `8 8888       .8'.8'   `8. `88888.     ,8'     `8.`'     `8.`8888.   8 8888         
            8 8888   `8b.   8 8888            8888     ,88'     8888     ,88'.888888888. `88888.   ,8'       `8        `8.`8888.  8 8888         
            8 8888     `88. 8 8888             `8888888P'        `8888888P' .8'       `8. `88888. ,8'         `         `8.`8888. 8 888888888888 
        """);
        Console.WriteLine($"\nBienvenue dans ce Jeu RPG !");
        bool running = true;
        while (running)
        {
            Console.WriteLine($"\nVeuillez entrer une commande (help pour la liste): ");
            Console.Write("> ");
            string input = (Console.ReadLine() ?? string.Empty).ToLowerInvariant().Trim();

            // On utilise un switch pour les commandes exactes
            // et un traitement spécial dans 'default' pour les commandes préfixées (ex: "module god on")
            switch (input)
            {
            // ! Affichage de l'aide
            case "help":
                Console.WriteLine(
                    "Availible Command :\n" +
                    "help\n" +
                    "newgame\n" +
                    "configshow\n" +
                    "start\n" +
                    "fight\n" +
                    "module god on|off\n" +
                    "quit"
                );
                break;

            // ! Création d'une nouvelle partie
            case "newgame":
                Console.WriteLine("Création d’une nouvelle partie.");
                Console.WriteLine("Choisissez une classe: [1] Guerrier  [2] Voleur  [3] Mage");
                Console.Write("> ");
                // Lecture du choix de classe et validation
                var classInput = Console.ReadLine();
                if (!int.TryParse(classInput, out var classNum) || classNum < 1 || classNum > 3)
                {
                    Console.WriteLine("Choix de classe invalide.");
                    break;
                }

                // Conversion du choix en enum
                var classe = (ClasseJoueur)classNum;
                // Set classe du joueur pour affichage config
                _playerClass = classe;

                // ? Use factories to print class flavor text
                ICreationProviderFactory factory = classe switch
                {
                    ClasseJoueur.Guerrier => new GuerrierFactory(),
                    ClasseJoueur.Voleur => new VoleurFactory(),
                    ClasseJoueur.Mage => new MageFactory(),
                    _ => new GuerrierFactory()
                };
                // Creation du provider et affichage
                var provider = factory.CreatePersonProvider();
                var typeLabel = classe switch
                {
                    ClasseJoueur.Guerrier => "Guerrier",
                    ClasseJoueur.Voleur => "Voleur",
                    ClasseJoueur.Mage => "Mage",
                    _ => "Guerrier"
                };
                provider.CreationPerson(typeLabel);

                // ? Construction effective du joueur avec ses stats de base
                _player = new PlayerBuilder().WithClass(classe).Build();

                Console.WriteLine($"Joueur créé: Classe={typeLabel}, PV={_player.pv}, ATK={_player.attaque}");

                // 2) Choix de la difficulté (1=Facile, 2=Normal, 3=Difficile)
                Console.WriteLine("Choisissez une difficulté: [1] Facile  [2] Normal  [3] Difficile");
                Console.Write("> ");
                var diffInput = Console.ReadLine();
                if (!int.TryParse(diffInput, out var selectedDifficulty) || selectedDifficulty < 1 || selectedDifficulty > 3)
                {
                    Console.WriteLine("Difficulté invalide.");
                    break;
                }

                // 3) Choix du nombre d'étages du donjon
                Console.WriteLine("Nombre d’étages du donjon ? (3-20)");
                Console.Write("> ");
                var floorsInput = Console.ReadLine();
                if (!int.TryParse(floorsInput, out var selectedFloors) || selectedFloors < 3 || selectedFloors > 20)
                {
                    Console.WriteLine("Nombre d’étages invalide (attendu entre 3 et 20).");
                    break;
                }

                // Mise à jour de la configuration (en mémoire) pour affichage et gameplay
                _config["difficulty"] = selectedDifficulty;
                _config["nombreEtage"] = selectedFloors;

                Console.WriteLine("Partie configurée. Tapez 'configshow' pour afficher la configuration ou 'start' pour entrer dans le donjon.");
                break;

            // ! Affichage de la configuration
            case "configshow":
                // --- Affichage des paramètres de la partie ---
                Console.WriteLine("Configuration de la partie:");
                // Libellé lisible pour la difficulté
                var diffLabel = _config.GetValueOrDefault("difficulty", 2) switch
                {
                    1 => "Facile (+20% dégâts joueur, -20% PV ennemis)",
                    2 => "Normal",
                    3 => "Difficile (-20% dégâts joueur, +20% PV ennemis)",
                    _ => "(inconnu)"
                };
                Console.WriteLine($"- Difficulté: {diffLabel}");
                Console.WriteLine($"- Nombre d’étages: {_config.GetValueOrDefault("nombreEtage", 1)}");
                Console.WriteLine($"- Modules: GODMODE={(
                    _godMode ? "ON" : "OFF"
                )}");

                // Show player if exists
                if (_player is null)
                {
                    Console.WriteLine("- Joueur: non créé (utilisez 'newgame').");
                }
                else
                {
                    // Affichage des informations du joueur
                    var clsName = _playerClass switch
                    {
                        ClasseJoueur.Guerrier => "Guerrier",
                        ClasseJoueur.Voleur => "Voleur",
                        ClasseJoueur.Mage => "Mage",
                        _ => "(défini lors de la création)"
                    };
                    Console.WriteLine($"- Joueur: Classe={clsName}, PV={_player.pv}, ATK={_player.attaque}");
                }
                break;

            // ! Démarrage de la partie (entrée dans le donjon)
            case "start":
                // Vérifie que le joueur existe et que la config est prête
                if (_player is null)
                {
                    Console.WriteLine("Créez d'abord un joueur avec 'newgame'.");
                    break;
                }
                int totalFloors = _config.GetValueOrDefault("nombreEtage", 1);
                if (totalFloors < 1)
                {
                    totalFloors = 1;
                    _config["nombreEtage"] = 1;
                }

                _inDungeon = true;
                _currentFloor = 1;
                Console.WriteLine($"Vous entrez à l’étage {_currentFloor}/{totalFloors}.");
                Console.WriteLine("Utilisez 'fight' pour affronter un ennemi.");
                break;
            case "fight":
                // --- Lancement d'un combat simple contre un ennemi généré ---
                if (_player is null)
                {
                    Console.WriteLine("Créez d'abord un joueur avec 'newgame'.");
                    break;
                }
                if (!_inDungeon)
                {
                    Console.WriteLine("La partie n'a pas démarré. Tapez 'start' pour entrer dans le donjon.");
                    break;
                }
                // Génération d'un ennemi via la factory en fonction de l'étage courant
                var e = EnemyFactory.CreateForFloor(_currentFloor, _config.GetValueOrDefault("difficulty", 2));

                int difficulty = _config.GetValueOrDefault("difficulty", 2);
                // Utilise l'état du module GODMODE pour le combat
                var result = CombatEngine.Fight(_player, e, difficulty, _godMode);

                // Progression d'étage selon résultat
                int maxFloors = _config.GetValueOrDefault("nombreEtage", 1);
                if (result == CombatResult.PlayerVictory)
                {
                    _currentFloor++;
                    if (_currentFloor > maxFloors)
                    {
                        Console.WriteLine("Félicitations ! Vous avez nettoyé tous les étages du donjon.");
                        _inDungeon = false;
                    }
                    else
                    {
                        Console.WriteLine($"Vous montez à l’étage {_currentFloor}/{maxFloors}.");
                        Console.WriteLine("Tapez 'fight' pour le prochain combat.");
                    }
                }
                else if (result == CombatResult.PlayerDefeat || result == CombatResult.Draw)
                {
                    Console.WriteLine("La progression s'arrête ici.");
                    _inDungeon = false;
                }
                break;
            case "quit":
                running = false;
                break;
            default:
                // --- Commandes préfixées (ex: "module god on") ---
                if (input.StartsWith("module "))
                {
                    var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    if (parts.Length >= 3 && parts[1] == "god")
                    {
                        // On attend 'on' ou 'off' en 3ème paramètre
                        if (parts[2] == "on")
                        {
                            _godMode = true;
                            Console.WriteLine("GODMODE activé (vous ne subirez plus de dégâts).");
                        }
                        else if (parts[2] == "off")
                        {
                            _godMode = false;
                            Console.WriteLine("GODMODE désactivé.");
                        }
                        else
                        {
                            Console.WriteLine("Usage: module god on|off");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Commande module inconnue. Ex: module god on|off");
                    }
                }
                else
                {
                    // Commande non reconnue
                    Console.WriteLine("Commande inconnue. Tapez 'help' pour la liste.");
                }
                break;
            }
        }
    }
}