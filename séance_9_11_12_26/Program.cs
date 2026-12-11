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