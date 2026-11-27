//========================================================
//========================================================
//====Programme réalisé le 27/11/26 par Titouan Genève ===
//========================================================
//========================================================

//Exemple 6 commenté

do
{
    int tentatives = 0;
    bool accesAccorde = false;
    string motDePasse;
    do
    {
        Console.Write("Mot de passe : ");
        motDePasse = Console.ReadLine();
        tentatives = tentatives + 1;
        if (motDePasse == "SIO2026") //Défini le mdp
            accesAccorde = true;
        else
            Console.WriteLine("Erreur. Tentative " + tentatives + " sur 3.");
    } while (!accesAccorde && tentatives < 3); //Tant que accesaccorde est faux et tentative est inférieur à 3
    if (accesAccorde)
        Console.WriteLine("Accès accordé !");
    else
        Console.WriteLine("Compte bloqué.");
    Console.Write("Recommencer ? (o/n) ");
    reponse = Console.ReadLine();
} while (reponse.ToLower() == "o"); //Met en minuscule
Console.WriteLine("Fin du programme.");

//========================================================

//Exercice 1

//Avec do...while
int x = 1;
do
{
    Console.WriteLine(x);
    x++;
}
while (x <= 5);

//Avec while
int x = 1;
while (x <= 5)
{
    Console.WriteLine(x);
    x++;
}

//========================================================

//Exercice 2

//Avec do...while
string choix;
do
{
    Console.WriteLine("Bonjour !");
    Console.WriteLine("Encore ?");
    choix = Console.ReadLine();
} while (choix == "o");

//Avec while
Console.WriteLine("Bonjour !");
Console.WriteLine("Encore ?");
char choix = char.Parse(Console.ReadLine());
while (choix == 'o')
{
    Console.WriteLine("Bonjour !");
    Console.WriteLine("Encore ?");
    choix = char.Parse(Console.ReadLine());
}

//========================================================

//Exercice 3

//Avec do...while
int nombre;
do
{
    Console.Write("Entrez un nombre : ");
    nombre = int.Parse(Console.ReadLine());

    if (nombre <= 0)
        Console.WriteLine("Valeur invalide");
}
while (nombre <= 0);

Console.WriteLine("Merci pour " + nombre);

//Avec while
int nombre = 0;

while (nombre <= 0)
{
    Console.Write("Entrez un nombre : ");
    nombre = int.Parse(Console.ReadLine());

    if (nombre <= 0)
        Console.WriteLine("Valeur invalide");
}

Console.WriteLine("Merci pour " + nombre);

//========================================================

//Exercice 4

//Avec do...while
Console.Write("Entrez un nombre : ");
int nombre = int.Parse(Console.ReadLine());

Console.WriteLine("Avec do...while :");
int compteur = nombre;
do
{
    Console.WriteLine(compteur);
    compteur--;
}
while (compteurDo >= 1);

//Avec while
Console.WriteLine("Avec while :");
int compteur = nombre;
while (compteur >= 1)
{
    Console.WriteLine(compteur);
    compteur--;
}

//========================================================

//Exercice 5

//Avec do...while
int secretDo = 12;
int essaisDo = 0;
int propositionDo;

do
{
    Console.Write("Proposition : ");
    propositionDo = int.Parse(Console.ReadLine());
    essaisDo++;
}
while (propositionDo != secretDo);

Console.WriteLine("Trouvé en " + essaisDo + " essais");

//Avec while
int secretWhile = 12;
int essaisWhile = 0;

Console.Write("Proposition : ");
int propositionWhile = int.Parse(Console.ReadLine());
essaisWhile++;

while (propositionWhile != secretWhile)
{
    Console.Write("Proposition : ");
    propositionWhile = int.Parse(Console.ReadLine());
    essaisWhile++;
}

Console.WriteLine("Trouvé en " + essaisWhile + " essais");

//========================================================

//Exercice 6

//Avec do...while
int nombre;
int somme = 0;

do
{
    Console.Write("Entrez un nombre (0 pour terminer) : ");
    nombre = int.Parse(Console.ReadLine());

    if (nombre != 0)
        somme += nombre;
}
while (nombre != 0);

Console.WriteLine("Somme : " + somme);

//Avec while
int somme = 0;

Console.Write("Entrez un nombre (0 pour terminer) : ");
int nombre = int.Parse(Console.ReadLine());

while (nombre != 0)
{
    somme += nombre;

    Console.Write("Entrez un nombre (0 pour terminer) : ");
    nombre = int.Parse(Console.ReadLine());
}

Console.WriteLine("Somme : " + somme);

//========================================================

//Exercice 7
int n;

do
{
    Console.Write("Entrez un nombre pair : ");
    n = int.Parse(Console.ReadLine());

    if (n % 2 != 0)
        Console.WriteLine("Il doit être pair !");
}
while (n % 2 != 0);

Console.WriteLine("Moitié : " + (n / 2));

//Avec while
Console.Write("Entrez un nombre pair : ");
int n = int.Parse(Console.ReadLine());

while (n % 2 != 0)
{
    Console.WriteLine("Il doit être pair !");
    Console.Write("Entrez un nombre pair : ");
    n = int.Parse(Console.ReadLine());
}

Console.WriteLine("Moitié : " + (n / 2));

//========================================================

//Exercice 8 

//Avec do..while
int secret = 12;
int essais = 0;
int proposition;

do
{
    Console.Write("Proposition : ");
    proposition = int.Parse(Console.ReadLine());
    essais++;

    if (proposition != secret)
    {
        if (proposition < secret)
            Console.WriteLine("Plus grand");
        else
            Console.WriteLine("Plus petit");
    }
}
while (proposition != secret);

Console.WriteLine("Trouvé en " + essais + " essais");

//Avec while
int secret = 12;
int essais = 0;

Console.Write("Proposition : ");
int proposition = int.Parse(Console.ReadLine());
essais++;

while (proposition != secret)
{
    if (proposition < secret)
        Console.WriteLine("Plus grand");
    else
        Console.WriteLine("Plus petit");

    Console.Write("Proposition : ");
    proposition = int.Parse(Console.ReadLine());
    essais++;
}

Console.WriteLine("Trouvé en " + essais + " essais");

//========================================================

//Exercice 9

//Avec do...while
int prix;
int nb_article = 0;
int prix_total = 0;
do
{
    Console.WriteLine("Entrez le prix de l'article");
    prix = int.Parse(Console.ReadLine());
    if (prix < 0)
        Console.WriteLine("Prix invalide");
    nb_article++;
    prix_total = prix_total + prix;
} while (prix != 0);
Console.WriteLine($"Le cout total est {prix_total} pour {nb_article} articles");

//Avec while
int prix = 1;
int nb_article = 0;
int prix_total = 0;

while (prix != 0)
{
    Console.WriteLine("Entrez le prix de l'article");
    prix = int.Parse(Console.ReadLine());

    if (prix < 0)
        Console.WriteLine("Prix invalide");

    nb_article++;
    prix_total += prix;
}

Console.WriteLine($"Le coût total est {prix_total} pour {nb_article} articles");

//========================================================

//Exercice 10

//Avec do...while
const double kmVersMiles = 0.621371;
const double milesVersKm = 1.60934;

string choix;

do
{
    Console.WriteLine("=== CONVERSION ===\r\n1 - Km vers miles\r\n2 - Miles vers km\r\nq - Quitter");
    choix = Console.ReadLine();

    if (choix == "q")
    {
        Console.WriteLine("Au revoir");
    }
    else if (choix == "1")
    {
        Console.Write("Entrez une distance en km : ");
        double distance = double.Parse(Console.ReadLine());
        Console.WriteLine($"{distance} km = {distance * kmVersMiles} miles");
    }
    else if (choix == "2")
    {
        Console.Write("Entrez une distance en miles : ");
        double distance = double.Parse(Console.ReadLine());
        Console.WriteLine($"{distance} miles = {distance * milesVersKm} km");
    }
    else
    {
        Console.WriteLine("Choix invalide.");
    }
}
while (choix != "q");

//Avec while
const double kmVersMiles = 0.621371;
const double milesVersKm = 1.60934;

string choix = "";

while (choix != "q")
{
    Console.WriteLine("=== CONVERSION ===\r\n1 - Km vers miles\r\n2 - Miles vers km\r\nq - Quitter");
    choix = Console.ReadLine();

    if (choix == "q")
    {
        Console.WriteLine("Au revoir");
    }
    else if (choix == "1")
    {
        Console.Write("Entrez une distance en km : ");
        double distance = double.Parse(Console.ReadLine());
        Console.WriteLine($"{distance} km = {distance * kmVersMiles} miles");
    }
    else if (choix == "2")
    {
        Console.Write("Entrez une distance en miles : ");
        double distance = double.Parse(Console.ReadLine());
        Console.WriteLine($"{distance} miles = {distance * milesVersKm} km");
    }
    else
    {
        Console.WriteLine("Choix invalide.");
    }
}