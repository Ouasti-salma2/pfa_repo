using pfa__.net.Models;
using pfa__.net.DTO;

namespace pfa__.net.Mapper
{
    public static class ConditionMapper
    {
        public static ConditionDto ToDto(ConditionHistorique condition)
        {
            return new ConditionDto
            {
                Id             = condition.Id,
                IdRegle        = condition.IdRegle,
                IdEquipement   = condition.Regle?.IdEquipement ?? 0,
                NomEquipement  = condition.Regle?.Equipement?.Nom ?? string.Empty,
                TypeEquipement = condition.Regle?.Equipement?.Etat ?? string.Empty,
                HeureDebut     = condition.Regle?.HeureDebut.ToString(@"hh\:mm\:ss") ?? string.Empty,
                HeureFin       = condition.Regle?.HeureFin.ToString(@"hh\:mm\:ss")   ?? string.Empty,
                Valeur         = condition.Valeur,
                DateHeure      = condition.DateHeure.ToString("yyyy-MM-ddTHH:mm:ss")
            };
        }

        public static List<ConditionDto> ToDtoList(IEnumerable<ConditionHistorique> conditions)
        {
            return conditions.Select(ToDto).ToList();
        }
    }
}