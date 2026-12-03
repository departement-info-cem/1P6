### Question 1 (4 pts) : Trace d'exécution

Le fichier `scores.txt` contient les trois lignes suivantes :

```
12
7
15
```

Complétez la trace d'exécution du code suivant, une ligne du tableau par instruction exécutée. Les cinq premières lignes sont déjà remplies. Dans la colonne `!sr.EndOfStream`, écrivez la valeur seulement quand la condition est évaluée (ligne 3). Écrivez le texte affiché dans la dernière colonne.

```csharp showLineNumbers
StreamReader sr = new StreamReader("scores.txt");
int total = 0;
while (!sr.EndOfStream)
{
    int score = int.Parse(sr.ReadLine());
    total = total + score;
}
sr.Close();
Console.WriteLine($"Total : {total}");
```

| Instruction exécutée | score | total | `!sr.EndOfStream` | Affichage |
| :---: | :---: | :---: | :---: | :---: |
| 2 | — | 0 | — | — |
| 3 | — | 0 | TRUE | — |
| 5 | 12 | 0 | — | — |
| 6 | 12 | 12 | — | — |
| 3 | — | 12 | TRUE | — |
| 5 | | | | |
|  | | | | |
|  | | | | |
|  | | | | |
|  | | | | |
|  | | | | |
|  | | | | |
|  | | | | |

### Question 2 (4 pts) : Écriture dans un fichier

Avant l'exécution, le fichier `epicerie.txt` contient deux lignes : `pain` et `lait`. On exécute ensuite ce code :

```csharp
string[] articles = { "oeufs", "beurre", "pommes" };
StreamWriter sw = new StreamWriter("epicerie.txt");
for (int i = 0; i < articles.Length; i++)
{
    sw.WriteLine(articles[i]);
}
sw.Close();
```

Écrivez le contenu du fichier `epicerie.txt` après l'exécution :

On remplace la 2e ligne par `StreamWriter sw = new StreamWriter("epicerie.txt", true);`. Écrivez le contenu du fichier après l'exécution, en partant du même fichier de départ :

### Question 3 (2 pts) : Découper une ligne

Soit le code suivant. Indiquez la valeur de chaque expression.

```csharp
string ligne = "Tremblay;Léa;19";
string[] champs = ligne.Split(';');
```

| Expression | Valeur |
| --- | :---: |
| `champs.Length` | |
| `int.Parse(champs[2]) + 1` | |
