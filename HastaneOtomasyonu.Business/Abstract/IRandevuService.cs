using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Abstract
{
    public interface IRandevuService
    {
        List<Randevu> GetAll();
        Randevu GetById(int id);
        void Add(Randevu randevu);
        void Update(Randevu randevu);
        void Delete(Randevu randevu);
    }
}