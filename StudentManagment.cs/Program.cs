using StudentManagment.cs;
ServiceEtudiant service = new ServiceEtudiant();
string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Tuto", "C-SCHAP", "student.json");

string choix = service.AfficherMenu();


switch(choix)
{
    case "1":
        Etusdiant etudiant = service.AjouterEtudiant();
        service.sauvegarderEtudiant(etudiant, filePath);

        break;
    case "2":

        Console.WriteLine("\n====================");
        Console.WriteLine("Afficher la liste des étudiants");
        Console.WriteLine("====================");

        ServiceEtudiant service2 = new ServiceEtudiant();

        List<Etusdiant> etudiants = service2.listeDesEtudiants(filePath);

        foreach (Etusdiant e in etudiants)
        {
            Console.WriteLine("Nom : " + e.Nom);
            Console.WriteLine("Prénom : " + e.Prenom);
            Console.WriteLine("Student ID : " + e.StudentId);
            Console.WriteLine("--------------------");
        }

        break;
    case "3":
       Console.WriteLine("\n============================================");
        Console.WriteLine("Quitter");
        Console.WriteLine("=============================================");
        return;
    default:
        Console.WriteLine("\n============================================");  
        Console.WriteLine("Option invalide");
        Console.WriteLine("=============================================");
        break;
}


