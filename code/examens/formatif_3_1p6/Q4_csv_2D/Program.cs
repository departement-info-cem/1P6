namespace Q4_csv_2D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
                Question 4 - Fichier CSV, tableau 2D et fonction (10 pts) - Temps suggéré : 25 minutes

                Un parc national a mesuré l'altitude, en mètres, d'un territoire découpé en carrés. Dans le
                fichier altitudes.csv, les valeurs sont séparées par des virgules :
                    - La première ligne donne le nombre de rangées, puis le nombre de colonnes de la carte.
                    - Chaque ligne suivante est une rangée du territoire.

                    4,5
                    320,410,505,470,390
                    ...

                La taille de la carte peut changer d'un fichier à l'autre : votre programme doit utiliser les
                dimensions lues dans le fichier.

                Complétez la fonction ChargerCarte (plus bas) pour qu'elle :
                    - Lise la première ligne et crée un tableau 2D d'entiers aux bonnes dimensions.
                    - Lise chaque rangée du fichier et remplisse le tableau.
                    - Ferme le fichier et retourne le tableau.

                Dans Main, après l'appel de ChargerCarte (déjà fourni) :
                    - Affichez les dimensions, puis la carte, une ligne de la console par rangée.
                    - Trouvez le sommet (l'altitude la plus haute) et affichez sa valeur et sa position.
                      Les rangées et les colonnes sont numérotées à partir de 0.

                --- Affichage attendu ---
                Carte des altitudes (4 x 5) :
                320 410 505 470 390
                350 620 880 740 410
                300 590 760 1015 450
                280 400 610 530 380

                Le sommet est à 1015 m, à la rangée 2 et à la colonne 3.
                =====================================================================================================================

                Grille de pointage :

                1. Lecture des dimensions et création du tableau 2D ..................... /2
                    → Première ligne, Split et int.Parse

                2. Remplissage du tableau ............................................... /3
                    → Une ligne lue par rangée, boucles imbriquées, Split et int.Parse

                3. Fermeture du fichier et retour du tableau ............................ /1

                4. Affichage de la carte ................................................ /2
                    → Boucles imbriquées avec GetLength, une ligne de la console par rangée

                5. Sommet et sa position ................................................ /2
                =====================================================================================================================
            */

            const string CHEMIN = "../../../altitudes.csv";

            if (!File.Exists(CHEMIN))
            {
                Console.WriteLine("Fichier introuvable.");
                return;
            }

            int[,] carte = ChargerCarte(CHEMIN);



        }

        static int[,] ChargerCarte(string chemin)
        {
            // À compléter


            // 👇 Doit être remplacé par le tableau rempli avec les valeurs du fichier 👇
            return new int[0, 0];
        }
    }
}
