namespace Q2_lecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                Question 2 - Lecture d'un fichier texte (5 pts) - Temps suggéré : 10 minutes

                La fondation du cégep a reçu des dons. Le fichier dons.txt contient le montant de chaque don,
                en dollars, un don par ligne.

                Écrivez un programme qui :
                    - Vérifie que le fichier existe. Sinon, affiche « Fichier introuvable. » et arrête le programme.
                    - Lit le fichier ligne par ligne avec une boucle et affiche chaque don.
                    - Affiche le nombre de dons et le montant total.

                --- Affichage attendu ---
                Don 1 : 20 $
                Don 2 : 50 $
                Don 3 : 15 $
                Don 4 : 100 $
                Don 5 : 35 $
                Don 6 : 10 $
                Nombre de dons : 6
                Total : 230 $
                =====================================================================================================================

                Grille de pointage :

                1. Vérification de l'existence du fichier ............................... /1

                2. Lecture complète du fichier .......................................... /2
                    → StreamReader, boucle jusqu'à la fin du fichier, fermeture du fichier

                3. Nombre de dons et montant total ...................................... /2
                    → Conversion en entier, compteur et cumul
                =====================================================================================================================
            */

            const string CHEMIN = "../../../dons.txt";



        }
    }
}
