using System.ComponentModel.DataAnnotations;

namespace PokazanieApp.Data
{
    public class Schetchik
    {
        [Key]
        public int KodSchetchika { get; set; }
        public string NomerSchetchika { get; set; }
        public string TipSchetchika { get; set; }
        public DateOnly DataUstanovki { get; set; }
        public int KodAbonenta { get; set; }
        public virtual ICollection<Pokazanie> Pokazanies { get; set; }
        public virtual Abonent Abonent { get; set; }
    }
}
