using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Concrete
{
    public class RandevuManager : IRandevuService
    {
        private IRandevuDal _randevuDal;

        public RandevuManager(IRandevuDal randevuDal)
        {
            _randevuDal = randevuDal;
        }

        public void Add(Randevu randevu)
        {
            _randevuDal.Add(randevu);
        }

        public void Delete(Randevu randevu)
        {
            _randevuDal.Delete(randevu);
        }

        public List<Randevu> GetAll()
        {
            return _randevuDal.GetList();
        }

        public Randevu GetById(int id)
        {
            return _randevuDal.Get(x => x.RandevuId == id);
        }

        public void Update(Randevu randevu)
        {
            _randevuDal.Update(randevu);
        }
    }
}