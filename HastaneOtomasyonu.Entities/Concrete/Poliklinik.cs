using HastaneOtomasyonu.Core.Entities;

namespace HastaneOtomasyonu.Entities.Concrete
{
    public class Poliklinik : IEntity
    {
        public int PoliklinikId { get; set; }
        public string PoliklinikAdi { get; set; } 

        public ICollection<Doktor> Doktorlar { get; set; }
    }
}