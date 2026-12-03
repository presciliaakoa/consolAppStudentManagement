using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagment.cs;

public class ServiceEtudiant
{
    public string AfficherMenu()
    {
        Console.WriteLine("======================================================");
        Console.WriteLine("Bienvenue a TH Deggendorf a Wirtschaftsinformatik");
        Console.WriteLine("=====================================================");

        Console.WriteLine("1. Ajouter un étudiant");
        Console.WriteLine("2. Afficher la liste des étudiants");
        Console.WriteLine("3. Quitter");
        Console.Write("Choisissez une option (1-3) : ");
        string? choix = Console.ReadLine();

        return choix ?? string.Empty;
    }

    public Etusdiant AjouterEtudiant()
    {
        // Logique pour ajouter un étudiant à la base de données ou à une liste
        Etusdiant etudiant = new Etusdiant();
        Console.WriteLine("\n============================================");
        Console.WriteLine("Ajouter un étudiant");
        Console.WriteLine("=============================================");

        Console.Write(" \nSaisissez le nom : ");
        etudiant.Nom = Console.ReadLine();

        Console.Write(" \nSaisissez le prénom : ");
        etudiant.Prenom = Console.ReadLine();

        Console.Write(" \nSaisissez la date de naissance (format : yyyy.MM.dd) : ");
        DateTime dateNaissance;
        while (!DateTime.TryParse(Console.ReadLine(), out dateNaissance))
        {
            Console.Write("Format invalide. Saisissez la date (format : yyyy.MM.dd) : ");
        }
        etudiant.DateDeNaissance = dateNaissance;

        Console.Write(" \nSaisissez l'email : ");
        etudiant.Email = Console.ReadLine();

        Console.Write(" \nSaisissez le numéro de téléphone : ");
        etudiant.Telephone = Console.ReadLine();

        Console.Write(" \nSaisissez l'adresse : ");
        etudiant.Adresse = Console.ReadLine();

        Console.Write(" \nSaisissez la filière : ");
        etudiant.Filiere = Console.ReadLine();

        Console.Write(" \nSaisissez le niveau : ");
        etudiant.Niveau = Console.ReadLine();

        return etudiant;

    }


    public void sauvegarderEtudiant(Etusdiant etudiant, string filePath)
    {
        if (etudiant is null)
        {
            return;
        }

        List<Etusdiant> etudiants = listeDesEtudiants(filePath);
        etudiants.Add(etudiant);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<string> lignes = etudiants.ConvertAll(
            e => "  " + System.Text.Json.JsonSerializer.Serialize(e)
        );

        string json = "[\n" + string.Join(",\n", lignes) + "\n]";
        File.WriteAllText(filePath, json);
    }


    public List<Etusdiant> listeDesEtudiants(string filePath)
    {
        if (!File.Exists(filePath))
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, string.Empty);
        }

        string json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Etusdiant>();
        }

        return System.Text.Json.JsonSerializer.Deserialize<List<Etusdiant>>(json)
            ?? new List<Etusdiant>();
    }
}
