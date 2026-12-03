using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace StudentManagment.cs;

public class Etusdiant
{
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public DateTime DateDeNaissance { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public string Adresse { get; set; }
    public string Filiere { get; set; }
    public string Niveau { get; set; }
    public string StudentId { get; set; } = Guid.NewGuid().ToString(); // Génère un identifiant unique pour chaque étudiant

}
