using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Concrete
{
    public class PoliklinikManager : IPoliklinikService
    {
        private IPoliklinikDal _poliklinikDal;

        public PoliklinikManager(IPoliklinikDal poliklinikDal)
        {
            _poliklinikDal = poliklinikDal;
        }

        public void Add(Poliklinik poliklinik)
        {
            _poliklinikDal.Add(poliklinik);
        }

        public void Delete(Poliklinik poliklinik)
        {
            _poliklinikDal.Delete(poliklinik);
        }

        public List<Poliklinik> GetAll()
        {
            return _poliklinikDal.GetList();
        }

        public Poliklinik GetById(int poliklinikId)
        {
            return _poliklinikDal.Get(p => p.PoliklinikId == poliklinikId);
        }

        public void Update(Poliklinik poliklinik)
        {
            _poliklinikDal.Update(poliklinik);
        }
    }
}