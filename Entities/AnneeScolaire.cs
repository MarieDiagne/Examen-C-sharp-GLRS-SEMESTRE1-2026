namespace ExamCsharp.Entities {
    public class AnneeScolaire {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public StatutAnnee Statut { get; set; }
    }
}