using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Abstract
{
    public interface IPoliklinikService
    {
        List<Poliklinik> GetAll();
        Poliklinik GetById(int poliklinikId);
        void Add(Poliklinik poliklinik);
        void Update(Poliklinik poliklinik);
        void Delete(Poliklinik poliklinik);
    }
}