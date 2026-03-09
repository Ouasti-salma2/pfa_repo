namespace pfa__.net.DTO
{
    public class ConditionDto
    {
        public int Id { get; set; }
        public int IdEquipement { get; set; }        // ✅ ajouter
        public string NomEquipement { get; set; } = string.Empty; // ✅ ajouter
        public string TypeEquipement { get; set; } = string.Empty; // ✅ ajouter
        public int IdRegle { get; set; }
        public string HeureDebut { get; set; } = string.Empty;
        public string HeureFin { get; set; } = string.Empty;
        public string Valeur { get; set; } = string.Empty;
        public string DateHeure { get; set; } = string.Empty;
    }
}