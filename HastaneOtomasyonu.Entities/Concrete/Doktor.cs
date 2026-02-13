using HastaneOtomasyonu.Core.Entities;

namespace HastaneOtomasyonu.Entities.Concrete
{
    public class Doktor : IEntity
    {
        public int DoktorId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Brans { get; set; }
        public string Unvan { get; set; }

        public int PoliklinikId { get; set; }
        public Poliklinik Poliklinik { get; set; }

        public ICollection<Randevu> Randevular { get; set; }
    }
}