using System.ComponentModel.DataAnnotations;

namespace PokazanieApp.Data
{
    public class Pokazanie
    {
        [Key]
        public int KodPokazaniya { get; set; }
        public int KodSchetchika { get; set; }
        public DateOnly DataPokazaniya { get; set; }
        public int ZnacheniePokazaniya { get; set; }
        public virtual Schetchik Schetchik { get; set; }
    }
}
