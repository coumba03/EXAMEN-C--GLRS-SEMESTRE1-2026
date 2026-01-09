using GestEtudiant.Models.Enum;
namespace GestEtudiant.Models
{
    public class AnneeScolaire
    {
        public static int Compteur = 0;
        public int Id { get; set; }
        
        public string? Libelle { get; set; }
        
        public Statut Statut {get;set;}

    };
    

}