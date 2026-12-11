# Découverte des tableaux et des foreach

## Tableau :

```csharp
// 1. Créer un tableau vide, puis remplir case par case
int[] scores = new int[3];
scores[0] = 12;
scores[1] = 8;
scores[2] = 15;
// 2. Créer en donnant tout de suite les valeurs
int[] scores = { 12, 8, 15 };
// 3. Avec une taille calculée, par exemple demandée à l'utilisateur
Console.Write("Combien de notes ? ");
int n = int.Parse(Console.ReadLine());
double[] notes = new double[n];
```

## Foreach

```csharp
foreach (double note in notes)
{
Console.WriteLine("Note : " + note);
}
```