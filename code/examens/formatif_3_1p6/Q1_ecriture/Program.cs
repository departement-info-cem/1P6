namespace Q1_ecriture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                Question 1 - Écriture dans un fichier (5 pts) - Temps suggéré : 10 minutes

                Vous tenez le journal de vos entraînements de course à pied.

                Écrivez un programme qui :
                    - Demande le nombre de jours d'entraînement.
                    - Pour chaque jour, demande le nombre de kilomètres parcourus (un nombre entier) et écrit
                      une ligne dans le fichier entrainement.txt (voir le contenu attendu).
                    - Écrit le total des kilomètres sur la dernière ligne du fichier.
                    - Ferme le fichier, puis affiche un message de confirmation.

                Le chemin du fichier est fourni dans la constante CHEMIN. Si le fichier existe déjà, son contenu
                est remplacé.

                --- Affichage attendu ---
                Nombre de jours : 3
                Kilomètres du jour 1 : 5
                Kilomètres du jour 2 : 8
                Kilomètres du jour 3 : 4
                Le journal a été enregistré.

                --- Contenu attendu du fichier entrainement.txt ---
                Jour 1 : 5 km
                Jour 2 : 8 km
                Jour 3 : 4 km
                Total : 17 km
                =====================================================================================================================

                Grille de pointage :

                1. Ouverture et fermeture du fichier avec StreamWriter .................. /1

                2. Boucle et lecture des kilomètres ..................................... /2
                    → Une question par jour, total cumulé

                3. Contenu du fichier conforme à l'exemple .............................. /2
                =====================================================================================================================
            */

            const string CHEMIN = "../../../entrainement.txt";



        }
    }
}
