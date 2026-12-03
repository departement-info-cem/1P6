namespace Q3_csv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                Question 3 - Lecture et écriture d'un fichier CSV (10 pts) - Temps suggéré : 25 minutes

                La bibliothèque du cégep garde la liste des emprunts dans le fichier emprunts.csv. La première
                ligne est l'en-tête, et les valeurs sont séparées par des points-virgules :

                    Titre;Membre;JoursRetard
                    Le Petit Prince;Léa;0
                    Dune;Malik;3
                    ...

                Un emprunt en retard coûte 2 $ par jour de retard (constante AMENDE_PAR_JOUR).

                Écrivez un programme qui :
                    - Vérifie que le fichier emprunts.csv existe. Sinon, affiche « Fichier introuvable. » et arrête.
                    - Lit chaque emprunt du fichier, sans traiter la ligne d'en-tête.
                    - Pour chaque emprunt en retard, calcule l'amende, l'affiche et l'écrit dans un nouveau fichier
                      amendes.csv (voir le contenu attendu). Les emprunts sans retard ne sont ni affichés ni écrits.
                    - Affiche le total des amendes à la fin.

                --- Affichage attendu ---
                Malik doit 6 $ (3 jour(s) de retard).
                Sofia doit 24 $ (12 jour(s) de retard).
                Nadia doit 10 $ (5 jour(s) de retard).
                Thomas doit 2 $ (1 jour(s) de retard).
                Total des amendes : 42 $

                --- Contenu attendu du fichier amendes.csv ---
                Membre;Titre;Amende
                Malik;Dune;6
                Sofia;Kamouraska;24
                Nadia;Bonheur d'occasion;10
                Thomas;Maria Chapdelaine;2
                =====================================================================================================================

                Grille de pointage :

                1. Vérification de l'existence du fichier emprunts.csv .................. /1

                2. Lecture du fichier, sans traiter l'en-tête ........................... /2

                3. Découpage de chaque ligne avec Split et conversion du nombre de jours . /2

                4. Amende calculée seulement pour les emprunts en retard, total .......... /2

                5. Écriture du fichier amendes.csv, avec son en-tête .................... /2

                6. Affichage conforme à l'exemple ....................................... /1
                =====================================================================================================================
            */

            const string CHEMIN_EMPRUNTS = "../../../emprunts.csv";
            const string CHEMIN_AMENDES = "../../../amendes.csv";
            const int AMENDE_PAR_JOUR = 2;



        }
    }
}
