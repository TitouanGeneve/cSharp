//========================================================
//========================================================
//====Programme réalisé le 18/12/26 par Titouan Genève ===
//========================================================
//========================================================

//Exercice 1 :

static void AfficherSalutation(string prenom)
{
    Console.WriteLine($"Bonjour, {prenom}!");
}

static void Main(string[] args)
{
    Console.WriteLine("Entrez votre prénom :");
    string prenom = Console.ReadLine();
    AfficherSalutation(prenom);
}

//========================================================

//Exercice 2 :

static void CalculerPerimetre(double longueur, double largeur)
{
    double perimetre = 2 * (longueur + largeur);
    Console.WriteLine($"Périmètre : {perimetre}");
}

static void Main(string[] args)
{
    Console.WriteLine("Entrez la longueur du rectangle :");
    double longueur = double.Parse(Console.ReadLine());
    Console.WriteLine("Entrez la largeur du rectangle :");
    double largeur = double.Parse(Console.ReadLine());
    CalculerPerimetre(longueur, largeur);
}

//========================================================

//Exercice 3 :

static void EstPair(int nombre)
{
    if (nombre % 2 == 0)
    {
        Console.WriteLine("Le nombre est pair.");
    }
    else
    {
        Console.WriteLine("Le nombre est impair.");
    }
}

static void Main(string[] args)
{
    Console.WriteLine("Entrez un nombre :");
    int nombre = int.Parse(Console.ReadLine());
    EstPair(nombre);
}

//========================================================

//Exercice 4 :

static void CalculerMax(double a, double b)
{
    double max = a;
    if (b > max)
    {
        max = b;
    }
    Console.WriteLine($"Le maximum est : {max}");
}

static void Main(string[] args)
{
    Console.WriteLine("Entrez le premier nombre :");
    double a = double.Parse(Console.ReadLine());
    Console.WriteLine("Entrez le deuxième nombre :");
    double b = double.Parse(Console.ReadLine());
    CalculerMax(a, b);
}

//========================================================

//Exercice 5 :

static void DeterminerMention(double note)
{
    if (note >= 16)
    {
        Console.WriteLine("Très Bien");
    }
    else if (note >= 14)
    {
        Console.WriteLine("Bien");
    }
    else if (note >= 12)
    {
        Console.WriteLine("Assez Bien");
    }
    else if (note >= 10)
    {
        Console.WriteLine("Passable");
    }
    else
    {
        Console.WriteLine("Échec");
    }
}

static void Main(string[] args)
{
    Console.WriteLine("Entrez la note :");
    double note = double.Parse(Console.ReadLine());
    DeterminerMention(note);
}

//========================================================

//Exercice 6 :

static void Main()
{
    Console.Write("Entrez un mot de passe : ");
    string saisie = Console.ReadLine();

    if (EstMotDePasseValide(saisie))
    {
        Console.WriteLine("Accès autorisé");
    }
    else
    {
        Console.WriteLine("Accès refusé");
    }
}

static bool EstMotDePasseValide(string motDePasse)
{
    if (motDePasse.Length < 6)
    {
        return false;
    }

    if (motDePasse == "azerty")
    {
        return false;
    }

    bool contientChiffre = false;
    foreach (char c in motDePasse)
    {
        if (char.IsDigit(c))
        {
            contientChiffre = true;
            break;
        }
    }

    return contientChiffre;
}

//========================================================

//Exercice 7 :

static void Main()
{
    Console.Write("Entrez le montant : ");
    string saisie = Console.ReadLine();
    double montant = double.Parse(saisie);

    double remise = CalculerRemise(montant);
    Console.WriteLine($"La remise est de {remise} euros.");
}

static double CalculerRemise(double montant)
{
    if (montant >= 200)
    {
        return montant * 0.05;
    }
    else if (montant >= 500)
    {
        return montant * 0.10;
    }
    else
    {
        return 0;
    }
}

//========================================================

//Exercice 8 :

static void Main()
{
    const int SECRET = 42;

    Console.Write("Entrez votre proposition : ");
    int proposition = int.Parse(Console.ReadLine());

    string resultat = VerifierProposition(proposition, SECRET);
    Console.WriteLine(resultat);
}

static string VerifierProposition(int proposition, int secret)
{
    if (proposition < secret)
    {
        return "trop petit";
    }
    else if (proposition > secret)
    {
        return "trop grand";
    }
    else
    {
        return "gagné";
    }
}

//========================================================

//Exercice 9 :

static void Main()
{
    Console.Write("Entrez une année : ");
    int annee = int.Parse(Console.ReadLine());

    if (EstBissextile(annee))
    {
        Console.WriteLine($"L'année {annee} est bissextile.");
    }
    else
    {
        Console.WriteLine($"L'année {annee} n'est pas bissextile.");
    }

    if (EstSiecle(annee, 21))
    {
        Console.WriteLine($"L'année {annee} appartient au 21e siècle.");
    }
    else
    {
        Console.WriteLine($"L'année {annee} n'appartient pas au 21e siècle.");
    }
}

static bool EstBissextile(int annee)
{
    return (annee % 4 == 0 && annee % 100 != 0) || (annee % 400 == 0);
}

static bool EstSiecle(int annee, int siecle)
{
    return (annee - 1) / 100 + 1 == siecle;
}

//========================================================

//Exercice 10 :

static void Main()
{
    int score = 0;

    score += PoserQuestion("Quelle est la capitale de la France ?", "Paris");
    score += PoserQuestion("Combien font 6 x 7 ?", "42");
    score += PoserQuestion("Quel langage utilisons-nous ici ?", "csharp");

    Console.WriteLine($"Votre note finale est de : {score}/3");

    if (score == 3)
    {
        Console.WriteLine("Parfait !");
    }
}

static int PoserQuestion(string question, string bonneReponse)
{
    Console.WriteLine(question);

    string reponseUtilisateur = Console.ReadLine();

    if (reponseUtilisateur != null && reponseUtilisateur == bonneReponse)
    {
        Console.WriteLine("Correct !\n");
        return 1;
    }
    else
    {
        Console.WriteLine($"Faux, la bonne réponse était : {bonneReponse}\n");
        return 0;
    }
}