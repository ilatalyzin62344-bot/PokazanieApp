using System.ComponentModel.DataAnnotations;

namespace PokazanieApp.Data
{
    public class Abonent
    {
        [Key]
        public int KodAbonenta { get; set; }

        [Display(Name = "Фамилия")]
        public string Familiya { get; set; }

        [Display(Name = "Имя")]
        public string Imya { get; set; }

        [Display(Name = "Отчество")]
        public string Otchestvo { get; set; }

        [Display(Name = "Адрес")]
        public string Adres { get; set; }

        [Display(Name = "Телефон")]
        public string Telefon { get; set; }
        public virtual ICollection<Schetchik> Schetchiks { get; set; }
    }
}
