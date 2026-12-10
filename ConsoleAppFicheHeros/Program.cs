namespace ConsoleAppFicheHeros
{
    internal class Program
    {
        static string TagJoueur(string pseudo, string classe, string serveur)


        {
            string tag = pseudo + "." + classe + "@" + serveur;
            return tag;
        }
      
        static int NiveauSuivant(int niveau)
        {
           return 20 * niveau * niveau + 30 * niveau + 50;
        }
    
        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine($"{TagJoueur(pseudo, classe, serveur)}");
            Console.WriteLine($" Niveau : {niveau}");
            Console.WriteLine($" XP pour le niveau suivant : {NiveauSuivant(niveau)}");
            Console.WriteLine("=====================================");

        }

        static void Main(string[] args)
        {
            
            Console.WriteLine("Entrez le pseudo du joueur :");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Entrez la classe du joueur :");
            string classe = Console.ReadLine();
            Console.WriteLine("Entrez le serveur du joueur :");
            string serveur = Console.ReadLine();
            Console.WriteLine("Entrez le niveau du joueur :");
            int niveau = int.Parse(Console.ReadLine());

            AfficherFiche(pseudo, classe, serveur, niveau); 

        }
    }

}
