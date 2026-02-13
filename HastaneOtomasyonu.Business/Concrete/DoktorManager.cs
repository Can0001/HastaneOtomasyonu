using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Concrete
{
    public class DoktorManager : IDoktorService
    {
        private IDoktorDal _doktorDal;

        public DoktorManager(IDoktorDal doktorDal)
        {
            _doktorDal = doktorDal;
        }

        public void Add(Doktor doktor)
        {
            _doktorDal.Add(doktor);
        }

        public void Delete(Doktor doktor)
        {
            _doktorDal.Delete(doktor);
        }

        public List<Doktor> GetAll()
        {
            return _doktorDal.GetList();
        }

        public Doktor GetById(int doktorId)
        {
            return _doktorDal.Get(d => d.DoktorId == doktorId);
        }

        public void Update(Doktor doktor)
        {
            _doktorDal.Update(doktor);
        }
    }
}