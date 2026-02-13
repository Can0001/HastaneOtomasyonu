using HastaneOtomasyonu.Core.Entities;

namespace HastaneOtomasyonu.Entities.Concrete
{
    public class Hasta : IEntity
    {
        public int HastaId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TcNo { get; set; }
        public string Telefon { get; set; }
        public string Cinsiyet { get; set; }

        public ICollection<Randevu> Randevular { get; set; }
    }
}