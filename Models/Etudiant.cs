namespace GestEtudiant.Models
{
    public class Etudiant
    {
        public int Id { get; set; }

        public string? Matricule { get; set; }
        public string? Nom { get; set; }
        public string? Prenom { get; set; }
        public DateTime DateNaissance { get; set; }
    }
}