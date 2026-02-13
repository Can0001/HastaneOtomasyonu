using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Abstract
{
    public interface IDoktorService
    {
        List<Doktor> GetAll();

        Doktor GetById(int doktorId);

        void Add(Doktor doktor);
        void Update(Doktor doktor);
        void Delete(Doktor doktor);
    }
}