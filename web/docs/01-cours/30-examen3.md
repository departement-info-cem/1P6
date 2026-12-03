---
description: Pondération 20%
---

# Examen 3


<Row>

<Column>

:::danger Avant la séance (2h)

L'examen porte surtout sur les fichiers, vus depuis l'examen 2 : l'écriture, la lecture et les fichiers CSV. Il demande aussi d'utiliser les notions précédentes du cours (boucles, tableaux 1D et 2D, fonctions). Le [formatif 3](/cours/formatif3) a le même format que l'examen. Afin de vous aider dans vos révisions, il est bon de:

- Revoir les exercices vus jusqu'ici et identifier ceux que vous ne savez pas faire sans votre solution ou le prof
- Reprendre les éléments de contenu qui y correspondent (vidéos et présentations)

**Temps suppl.**

Si vous avez droit à du temps supplémentaire, vous devez aviser votre professeur de votre intention de l'utiliser.

:::

</Column>

<Column>

:::info Séance d'examen

L'examen dure 2h (plus si vous avez droit à du temps supplémentaire). Il a deux parties :

1. **Partie papier (20 minutes, sans documentation)** : une trace d'exécution et de courtes questions de compréhension. Vous la remettez avant de commencer la partie sur ordinateur.
2. **Partie sur ordinateur** : quatre exercices pratiques. On vous donne des fichiers de départ et une description du résultat attendu. Vous rendrez les fichiers complétés.

Pour la partie sur ordinateur, vous avez le droit à :

- [Notions C#](https://info.cegepmontpetit.ca/notions-csharp/)
- Le site principal du cours ([1P6](https://info.cegepmontpetit.ca/1P6/)) incluant les solutionnaires des laboratoires
- Une feuille de note **manuscrite** recto/verso portant votre **nom**.

**Il est strictement interdit** d'utiliser des appareils éléctroniques, internet et les outils de l'intelligence artificielle ou de communiquer avec d'autres personnes.

:::

</Column>

</Row>

<Row>

<Column>

:::caution QUESTIONS DE L'EXAMEN: CRITÈRES D'ÉVALUATION ET PONDÉRATION

**Questions et pondérations** 

L’examen comporte une partie papier et quatre (4) questions pratiques. 

- Partie papier : trace d'exécution et compréhension, sans documentation (10 pts)
- Q1 : Écriture dans un fichier texte (5 pts)
- Q2 : Lecture d'un fichier texte (5 pts)
- Q3 : Lecture et écriture d'un fichier CSV (10 pts)
- Q4 : Fichier CSV, tableau 2D et fonction (10 pts)


**Critères d’évaluation** 


- Respect du fonctionnement attendu dans chaque question
- Trace d'exécution exacte et lecture correcte du code (partie papier)
- Utilisation correcte de l'écriture dans un fichier
    - Ouverture avec StreamWriter, en mode remplacement ou en mode ajout
    - Contenu du fichier conforme à l'exemple
    - Fermeture du fichier (Close ou using)
- Utilisation correcte de la lecture d'un fichier
    - Vérification de l'existence du fichier (File.Exists)
    - Lecture ligne par ligne avec StreamReader et EndOfStream
    - Traitement de la ligne d'en-tête
    - Fermeture du fichier (Close ou using)
- Utilisation correcte des fichiers CSV
    - Découpage d'une ligne (Split)
    - Conversion des valeurs (int.Parse)
- Utilisation correcte des tableaux 2D
    - Création d'un tableau 2D aux dimensions lues dans le fichier
    - Parcours avec des boucles imbriquées et GetLength
- Utilisation correcte d'une fonction
    - Paramètres et valeur de retour
- Affichage du résultat final
    - Affichage clair et conforme à l’exemple



:::

</Column>



</Row>
<Row>

<Column>

:::tip ÉLÉMENTS DU CONTENU À RÉVISER POUR L'EXAMEN

La matière vue depuis l'examen 2, soit :

- L'écriture dans un fichier texte (11.2)
    - StreamWriter, Write et WriteLine
    - Fermer le fichier avec Close()
    - Ajouter à la fin d'un fichier existant (deuxième argument `true`)
- La lecture d'un fichier texte (12.1)
    - Vérifier si le fichier existe avec File.Exists()
    - StreamReader, ReadLine() et ReadToEnd()
    - Lire jusqu'à la fin du fichier avec EndOfStream
    - Fermer le fichier avec Close() ou la syntaxe using
- Les fichiers CSV (12.2)
    - Ligne d'en-tête et séparateur
    - Découper une ligne avec Split()
    - Lire une grille dans un tableau 2D (les listes ne sont pas évaluées)

Les notions des examens 1 et 2 (conditions, boucles, fonctions, tableaux 1D et 2D) restent nécessaires pour écrire vos programmes.

:::

</Column>



</Row>
