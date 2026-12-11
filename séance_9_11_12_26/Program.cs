//========================================================
//========================================================
//====Programme réalisé le 11/12/26 par Titouan Genève ===
//========================================================
//========================================================

//Exemple 1:

//demander à l'utilisateur combien de notes il veut entrer
Console.Write("Combien de notes ? ");
//lire le nombre de notes
int n = int.Parse(Console.ReadLine());
//créer un tableau de notes de taille n
double[] notes = new double[n];
//demander à l'utilisateur de saisir les notes
for (int i = 0; i < notes.Length; i++)
{
    //demander à l'utilisateur de saisir la note i
    Console.Write("Note " + (i + 1) + " : ");
    //lire la note i et la stocker dans le tableau
    notes[i] = double.Parse(Console.ReadLine());
}
//calculer la moyenne des notes
double total = 0;
//faire une boucle pour parcourir le tableau de notes et additionner les notes
for (int i = 0; i < notes.Length; i++)
{
    //additionner la note i au total
    total = total + notes[i];
}
//afficher la moyenne des notes
Console.WriteLine("Moyenne : " + (total / n));

//========================================================

//Exemple 2:

// Déclaration des variables dans le tableau
string[] jours = { "lundi", "mardi", "mercredi", "jeudi", "vendredi" };
// Déclaration du tableau pour les ventes
double[] ventes = new double[jours.Length];
for (int i = 0; i < ventes.Length; i++)
{
    Console.Write("Ventes du " + jours[i] + " : ");
    ventes[i] = double.Parse(Console.ReadLine());
}
double total = 0;
// Calcul de la moyenne avec for each
foreach (double vente in ventes)
{
    total = total + vente;
}
double moyenne = total / ventes.Length;
Console.WriteLine("Moyenne hebdomadaire : " + moyenne);
Console.WriteLine("Jours au-dessus de la moyenne :");
// Affichage des jours au-dessus de la moyenne avec for
for (int i = 0; i < ventes.Length; i++)
{
    if (ventes[i] > moyenne)
    {
        Console.WriteLine(jours[i] + " : " + ventes[i]);
    }
    else if (ventes[i] == 0)
    {
        Console.WriteLine(jours[i] + " : aucune vente");
    }
}

//========================================================

//Exercice 1 : Température

int[] temperature = new int[7];
string[] jours = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
for (int i = 0; i < temperature.Length; i++)
{
    Console.WriteLine("Entrez la température du jour " + (i + 1) + " :");
    temperature[i] = int.Parse(Console.ReadLine());
}
for (int i = 0; i < temperature.Length; i++)
{
    Console.WriteLine("La température de " + jours[i] + " est : " + temperature[i]);
}

//========================================================

//Exercice 2 : Moyenne et total

int[] temperature = new int[7];
string[] jours = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi", "Dimanche" };
double moyenne = 0;
double temp_max = 0;
for (int i = 0; i < temperature.Length; i++)
{
    Console.WriteLine("Entrez la température du jour " + (i + 1) + " :");
    temperature[i] = int.Parse(Console.ReadLine());
}
for (int i = 0; i < temperature.Length; i++)
{
    Console.WriteLine("La température de " + jours[i] + " est : " + temperature[i]);
}
foreach (double temp in temperature)
{
    moyenne += temp;
    if (temp > temp_max)
    {
        temp_max = temp;
    }
}
moyenne /= temperature.Length;
Console.WriteLine("La température moyenne est : " + moyenne);
Console.WriteLine("La température maximale est : " + temp_max);

//========================================================

//Exercice 3 : Entier minimum

int[] entiers = new int[10];
int min = int.MaxValue;
int index = 0;

for (int i = 0; i < entiers.Length; i++)
{
    Console.WriteLine("Entrez un entier :");
    entiers[i] = int.Parse(Console.ReadLine());

    // Au premier tour (i == 0) ou si on trouve plus petit
    if (i == 0 || entiers[i] < min)
    {
        min = entiers[i];
        index = i;
    }
}

Console.WriteLine($"Le plus petit entier est : {min} d'index {index}");

//========================================================

//Exercice 4 : Compteur d'égalités

double[] notes = new double[5];
for (int i = 0; i < notes.Length; i++)
{
    Console.WriteLine("Entrez la note " + (i + 1) + " :");
    notes[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("Entrez la note cible");
foreach (double note in notes)
{
    if (note == int.Parse(Console.ReadLine()))
    {
        int fois = 0;
        foreach (double n in notes)
        {
            if (n == note)
            {
                fois++;
            }
        }
        Console.WriteLine($"La note est présente {fois} fois");
    }
}

//========================================================

//Exercice 5 : Renversements

Console.WriteLine("Combien de valeurs");
int n = int.Parse(Console.ReadLine());
double[] notes = new double[n];
for (int i = 0; i < n; i++)
{
    Console.WriteLine("Entrez la valeur " + (i + 1) + " :");
    notes[i] = double.Parse(Console.ReadLine());
}
for (int i = notes.Length - 1; i >= 0; i--)
{
    Console.Write($"{notes[i]}, ");
}

//========================================================
//========================================================
//========================================================

//Exercice 1 : Courses

string[] courses = {"pain","beurre","café","sucre"};
for (int i = 0; i < courses.Length; i++)
{
    Console.WriteLine($"Acheté : {courses[i]}");
}

//========================================================

//Exercice 2 : Total des dons

double[] dons = {15.50, 20, 8.25,  40.00};
double total = 0;
foreach (double don in dons)
{
    total += don;
}
Console.WriteLine("Total collecté: " + total);

//========================================================

//Exercice 3 :  Au-dessus du seuil

double[] temp = { 21, 25, 19, 28, 24 };
double tempsup = 0;
Console.WriteLine("Entrez le seuil de température :");
double seuil = double.Parse(Console.ReadLine());
foreach (double t in temp)
{
    if (t > seuil)
    {
        tempsup++;
    }
}

Console.WriteLine("Le nombre de températures supérieures au seuil est : " + tempsup);

//========================================================

//Exercice 4 : Le meilleur lancer

int[] lance = {42, 87, 15, 63, 55};
int max = 0;
foreach (int i in lance)
{
    if (i > max)
    {
        max = i;
    }
}
Console.WriteLine($"Meilleur lancer : {max}");

//========================================================

//Exercice 5 : Le stand de sandwiches

string[] sandwich = {"jambon","fromage","végétarien"};
Console.WriteLine("Choisissez une formule : jambon, fromage ou végétarien");
string choix = Console.ReadLine();
bool trouve = false;
for (int i = 0; i < sandwich.Length; i++)
{
    if (choix == sandwich[i])
    {
        trouve = true;
        break;
    }
    else
    {
        trouve = false;
    }
}
if (trouve)
{
    Console.WriteLine("Formule disponible.");
}
else
{
    Console.WriteLine("Formule non disponible.");
}

//========================================================

//Exercice 6 : Le compteur de multiples


int[] mult = { 7, 12, 9, 30, 4, 18 };
int count = 0;
int max = 0;
for (int i = 0; i < mult.Length; i++)
{
    if (mult[i] % 3 == 0)
    {
        count++;
    }
    if (mult[i] > max)
    {
        max = mult[i];
    }
}
Console.WriteLine("Nombre de multiples de 3 : " + count);
Console.WriteLine("Le plus grand nombre : " + max);

//========================================================

//Exercice 7 : Le vote à main levée

int[] votes = { 1, 2, 1, 3, 1, 2, 2, 1 };
int cdt1 = 0;
int cdt2 = 0;
int cdt3 = 0;
int vainqueur = 0;

foreach (int vote in votes)
{
    if (vote == 1)
    {
        cdt1++;
    }
    else if (vote == 2)
    {
        cdt2++;
    }
    else if (vote == 3)
    {
        cdt3++;
    }
}

if (cdt1 > cdt2 && cdt1 > cdt3)
{
    vainqueur = 1;
}
else if (cdt2 > cdt1 && cdt2 > cdt3)
{
    vainqueur = 2;
}
else if (cdt3 > cdt1 && cdt3 > cdt2)
{
    vainqueur = 3;
}
else
{
    vainqueur = 0;
}

Console.WriteLine("Candidat 1 : " + cdt1 + " votes");
Console.WriteLine("Candidat 2 : " + cdt2 + " votes");
Console.WriteLine("Candidat 3 : " + cdt3 + " votes");
Console.WriteLine("Le vainqueur est le candidat " + vainqueur);

//========================================================

//Exercice 8 : Les statistiques de la classe

Console.WriteLine("Entrez le nombre d'étudiants :");
int n = int.Parse(Console.ReadLine());

if (n <= 0)
{
    Console.WriteLine("Le nombre d'étudiants doit être supérieur à 0.");
    return;
}

double[] notes = new double[n];
int admis = 0;
double total = 0;

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Entrez la note de l'étudiant {i + 1} :");
    notes[i] = double.Parse(Console.ReadLine());
}

double max = notes[0];
double min = notes[0];

foreach (double note in notes)
{
    if (note >= 10)
    {
        admis++;
    }
    if (note > max)
    {
        max = note;
    }
    if (note < min)
    {
        min = note;
    }
    total += note;
}

Console.WriteLine($"Admis : {admis}");
Console.WriteLine($"Meilleure note : {max}, plus basse : {min}");
Console.WriteLine($"Moyenne : {total / n}");

//========================================================

//Exercice 9 : Les écarts entre deux villes

int[] paris = { 12, 14, 15, 11, 13 };
int[] marseille = { 16, 18, 19, 17, 18 };

int[] ecarts = new int[paris.Length];
double sommeEcarts = 0;

for (int i = 0; i < paris.Length; i++)
{
    ecarts[i] = marseille[i] - paris[i];
    sommeEcarts += ecarts[i];
    // Afficher l'écart pour chaque jour
    string signe = "";
    // Déterminer le signe de l'écart
    if (ecarts[i] >= 0)
    {
        signe = "+";
    }

    Console.WriteLine($"Jour {i + 1} : {signe}{ecarts[i]} degrés");
}

double ecartMoyen = sommeEcarts / ecarts.Length;
Console.WriteLine($"Écart moyen : {ecartMoyen} degrés");

//========================================================

//Exercice 10 : La relance des solde

int[] prix = { 120, 80, 200, 60 };
int[] nvx_ = new int[prix.Length];
Console.WriteLine("Entrez le pourcentage de réduction (0-100) :");
int pourcentage = int.Parse(Console.ReadLine());
for (int i = 0; i < prix.Length; i++)
{
    nvx_[i] = prix[i] - (prix[i] * pourcentage / 100);
}
for (int i = 0; i < prix.Length; i++)
{
    Console.WriteLine($"Prix original : {prix[i]}, Prix après réduction : {nvx_[i]}");
    if (prix[i] < 100)
    {
        Console.WriteLine("(moins de 100 euros)");
    }
}

//========================================================

//Exercice 1 :

int[] valeurs = { 1, 2, 3, 4, 5 };

Console.Write("Avant : ");
for (int k = 0; k < valeurs.Length; k++)
{
    Console.Write($"{valeurs[k]}");
}
Console.WriteLine();

int temp_1 = 0;
int temp_2 = valeurs.Length - 1;

while (temp_1 < temp_2)
{
    int temp = valeurs[temp_1];
    valeurs[temp_1] = valeurs[temp_2];
    valeurs[temp_2] = temp;

    temp_1++;
    temp_2--;
}
Console.Write("Après : ");
for (int k = 0; k < valeurs.Length; k++)
{
    Console.Write($"{valeurs[k]}");
}
Console.WriteLine();

//========================================================

//Exercice 2 :

int[] notes = { 12, 8, 17, 4, 9, 14 };

int tranche0a5 = 0;
int tranche6a10 = 0;
int tranche11a15 = 0;
int tranche16a20 = 0;

foreach (int note in notes)
{
    if (note <= 5)
    {
        tranche0a5++;
    }
    else if (note <= 10)
    {
        tranche6a10++;
    }
    else if (note <= 15)
    {
        tranche11a15++;
    }
    else
    {
        tranche16a20++;
    }
}


Console.Write("0 à 5 : ");
for (int i = 0; i < tranche0a5; i++)
{
    Console.Write("*");
}
Console.WriteLine();

Console.Write("6 à 10 : ");
for (int i = 0; i < tranche6a10; i++)
{
    Console.Write("*");
}
Console.WriteLine();

Console.Write("11 à 15 : ");
for (int i = 0; i < tranche11a15; i++)
{
    Console.Write("*");
}
Console.WriteLine();

Console.Write("16 à 20 : ");
for (int i = 0; i < tranche16a20; i++)
{
    Console.Write("*");
}
Console.WriteLine();

//========================================================

//Exercice 3 :