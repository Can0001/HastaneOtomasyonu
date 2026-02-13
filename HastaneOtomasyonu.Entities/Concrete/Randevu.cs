using HastaneOtomasyonu.Core.Entities;

namespace HastaneOtomasyonu.Entities.Concrete
{
    public class Randevu : IEntity
    {
        public int RandevuId { get; set; }
        public DateTime Tarih { get; set; } 

        public int DoktorId { get; set; }
        public virtual Doktor Doktor { get; set; }

        public int HastaId { get; set; }
        public virtual Hasta Hasta { get; set; }
    }
}