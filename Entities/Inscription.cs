namespace ExamCsharp.Entities {
    public class Inscription {
        public int Id { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.Now;
        public decimal Montant { get; set; }

        public int EtudiantId { get; set; }
        public virtual Etudiant? Etudiant { get; set; } 
        public int ClasseId { get; set; }
        public virtual Classe? Classe { get; set; }

        public int AnneeScolaireId { get; set; }
        public virtual AnneeScolaire? AnneeScolaire { get; set; }
    }
}