//========================================================
//========================================================
//====Programme réalisé le 16/12/26 par Titouan Genève ===
//========================================================
//========================================================

//Exemple 1 : 

static void AfficherBienvenue()
{
    Console.WriteLine("Bienvenue dans le programme !");
    Console.WriteLine("Suivez les instructions à l'écran.");
}
static void Main(string[] args)
{
    AfficherBienvenue();
}

//========================================================

//Exercice 1 :

static void AfficherMenu()
{
    Console.WriteLine("1. Consulter");
    Console.WriteLine("2. Ajouter");
    Console.WriteLine("3. Quitter");
}
static void Main(string[] args)
{
    AfficherMenu();
    AfficherMenu();
}

//========================================================

//Exemple 2 :

static void AfficherBonjour(string prenom)
{
    Console.WriteLine("Bonjour " + prenom + " !");
}
static void Main(string[] args)
{
    AfficherBonjour("Alice");
    AfficherBonjour("Karim");
    Console.WriteLine("Comment vous appelez-vous ?");
    string nom = Console.ReadLine();
    AfficherBonjour(nom);
}

//========================================================

//Exemple 3 :

static void AfficherSomme(int a, int b)
{
    Console.WriteLine(a + " + " + b + " = " + (a + b));
}
static void Main(string[] args)
{
    AfficherSomme(3, 7); // affiche : 3 + 7 = 10
    AfficherSomme(20, 22); // affiche : 20 + 22 = 42
}


//========================================================

//Exercice 2 :

// 1. Définition de la méthode
static void AfficherRectangle(int largeur, int hauteur)
{
    int surface = largeur * hauteur;
    Console.WriteLine($"Largeur : {largeur}, Hauteur : {hauteur}");
    Console.WriteLine($"Surface : {surface}");
}

static void Main(string[] args)
{
    // 2. Appels de la méthode
    AfficherRectangle(4, 9);
    Console.WriteLine();
    AfficherRectangle(12, 3);
}

//========================================================

//Exemple 4 :

static double CalculerTTC(double prixHT, double tauxTVA)
{
    double prixTTC = prixHT * (1 + tauxTVA);
    return prixTTC;
}
static void Main(string[] args)
{
    Console.WriteLine("Entrer le prix HT :");
    double prixHT = double.Parse(Console.ReadLine());
    Console.WriteLine("Entrer le taux de TVA =:");
    double tauxTVA = double.Parse(Console.ReadLine());

    double ttc = CalculerTTC(prixHT, tauxTVA);
    Console.WriteLine("Prix TTC : " + ttc + " euros");
}

//========================================================

//Exercice 3 :

// 1. Définition de la méthode CalculerMoyenne
static double CalculerMoyenne(double note1, double note2)
{
    return (note1 + note2) / 2;
}
static void Main()
{
    // 2. Appel de la méthode et affichage du résultat
    double resultat = CalculerMoyenne(12, 15);
    Console.WriteLine(resultat); // Affiche 13,5

    if (CalculerMoyenne(12, 15) >= 10)
    {
        Console.WriteLine("Admis(e)");
    }
    else
    {
        Console.WriteLine("Refusé(e)");
    }
}

//========================================================

//Exemple 5 :

static void CalculerDouble(int n)
{
    int resultat = n * 2; // resultat n'existe QUE dans CalculerDouble
}
static void Main(string[] args)
{
    int resultat = 99; // c'est une AUTRE variable, indépendante
    CalculerDouble(5);
    Console.WriteLine(resultat); // affiche 99, pas 10 !
}

//========================================================

//Exercice 4 :

// Le code va renvoyer 10 car la variable valeur est passée par valeur à la méthode Doubler. 
// La méthode Doubler modifie sa propre copie de la variable n, 
// mais cela n'affecte pas la variable valeur dans le Main.

static int Doubler(int n)
{
    return n * 2;
}

static void Main(string[] args)
{
    int valeur = 10;
    valeur = Doubler(valeur);
    Console.WriteLine(valeur); // Affiche désormais 20
}

//========================================================

//Exemple 6 :

static bool EstBissextile(int annee)
{
return (annee % 4 == 0 && annee % 100 != 0) || (annee % 400 == 0);
}
static void Main(string[] args)
{
    Console.WriteLine("Donnez une année :");
    int annee = int.Parse(Console.ReadLine());
    if (EstBissextile(annee))
    {
        Console.WriteLine(annee + " est bissextile.");
    }
    else
    {
        Console.WriteLine(annee + " n'est pas bissextile.");
    }
}

//========================================================

//Exercice 5 :

static void AfficherPositifOuNegatif(int nombre)
{
    if (nombre > 0)
    {
        Console.WriteLine("Positif");
    }
    else if (nombre < 0)
    {
        Console.WriteLine("Negatif");
    }
    else
    {
        Console.WriteLine("Nul");
    }
}

static void Main(string[] args)
{
    AfficherPositifOuNegatif(5);
}

//========================================================

//Exercice 6 :

static void Main()
{
    Console.Write("Entrez le montant : ");
    // Lecture et conversion de la saisie en nombre décimal (double)
    if (double.Parse(Console.ReadLine()) > 0)
    {
        // Appel de la méthode
        double remise = CalculerRemise(montant);

        // Affichage du résultat
        Console.WriteLine($"La remise obtenue est de : {remise}");
    }
    else
    {
        Console.WriteLine("Veuillez entrer un montant valide.");
    }
}

// Méthode qui calcule la remise
static double CalculerRemise(double montant)
{
    if (montant > 100)
    {
        return montant * 0.10; // 10 % du montant
    }
    else
    {
        return 0;
    }
}

//========================================================

//Exercice 7 :

static void Main(string[] args)
{
    double n1 = DemanderNote();
    double n2 = DemanderNote();
    double n3 = DemanderNote();

    Console.WriteLine("Moyenne : " + (n1 + n2 + n3) / 3);
}

static double DemanderNote()
{
    Console.WriteLine("Note :");
    return double.Parse(Console.ReadLine());
}