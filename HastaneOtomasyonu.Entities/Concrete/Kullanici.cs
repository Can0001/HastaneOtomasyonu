using System.ComponentModel.DataAnnotations;

namespace HastaneOtomasyonu.Entities.Concrete
{
    public class Kullanici
    {
        [Key]
        public int KullaniciId { get; set; }

        [Required]
        public string KullaniciAdi { get; set; }

        [Required]
        public string Sifre { get; set; }

        [Required]
        public string Rol { get; set; } 

        public int? DoktorId { get; set; }
        public virtual Doktor? Doktor { get; set; }

        public int? HastaId { get; set; }
        public virtual Hasta? Hasta { get; set; }
    }
}