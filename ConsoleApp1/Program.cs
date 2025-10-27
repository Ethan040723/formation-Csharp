using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using ConsoleApp1;



class Program
{
    static void Main()
    {
        #region RécuperationCSV
        

        var data = new StreamReader("D:\\C#\\testc#\\ConsoleApp1\\ConsoleApp1\\data.csv");
        data.ReadLine();
        

        Dictionary<int, Profil> profiles = new Dictionary<int, Profil>();

        string line;
        while ((line = data.ReadLine()) != null)
        {
            string[] values = line.Split(',');

            Profil person = new Profil();

            person.Nom = values[1];
            person.Prenom = values[2];
            person.Datenaissance = values[3];
            person.Taille=Int32.Parse(values[5]);
            var details = values[4].Split(';');
            person.Address = new Detail(details[0], int.Parse(details[1].Trim()), details[2]);

            profiles.Add(int.Parse(values[0]), person);
           
            
        }

        #endregion


        
        
        
        #region  Taille moyenne 

        
        
        double moyennetaille = profiles.Average(p => p.Value.Taille);// variable avec la moyenne de la taille 
        List<Profil> personneGrande = profiles.Where(kvp => kvp.Value.Taille > moyennetaille).Select(kvp => kvp.Value).ToList(); //
        
        /*Console.WriteLine();
        Console.WriteLine(personneGrande.Count());*/
        foreach (var grand in personneGrande)
        {
            /*Console.WriteLine(grand.Nom);*/
        }
        
        #endregion

        
        
        #region exos evaluer
        // On vas réutiliser le programme RécupérationCSV pour récupérer la listes des élèves 
        // On vas également utiliser le programme de taille moyenne pour récupérer la taille moyenne et de ceux au dessus de cet taille
        
        Classe classeB2 = new Classe("B2", profiles.Values.ToList(), "Sup De Vinci" , "Bachelor 2 ");
        int id = 0; // id devant la personne pour avoir un visuel de classsement 
        

        List<Profil> grandEleve = classeB2.Eleve 
            .Where(eleve => eleve.Taille > moyennetaille && eleve.Address.Ville == "Nantes").OrderByDescending(profil => profil.Taille).ToList(); // Création d'une liste avec les élèves avec la taille au dessus de la moyenne et habitant à Nantes, cette liste est trier par ordre décroissant 
        foreach (var personne in grandEleve) // une boucle for pour afficher les différentes personne 
        {
            id ++;// id augmente pour créer le classement 
            double taille = personne.Taille / 100.00; // permettant de mettre la taille en mètre 
            Console.WriteLine($"{id} - {personne.Prenom} - {taille:F2}");// affichage du classement de la personne, sont nom et sa taille avec F2 permettant de mettre la taille avec 2 nombre après la virgule
        }

        #endregion
    }
}


