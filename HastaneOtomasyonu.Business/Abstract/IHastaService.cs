using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Abstract
{
    public interface IHastaService
    {
        List<Hasta> GetAll();
        Hasta GetById(int hastaId);
        void Add(Hasta hasta);
        void Update(Hasta hasta);
        void Delete(Hasta hasta);
    }
}