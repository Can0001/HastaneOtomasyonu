using HastaneOtomasyonu.Business.Abstract;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.Business.Concrete
{
    public class HastaManager : IHastaService
    {
        private IHastaDal _hastaDal;

        public HastaManager(IHastaDal hastaDal)
        {
            _hastaDal = hastaDal;
        }

        public void Add(Hasta hasta)
        {
            _hastaDal.Add(hasta);
        }

        public void Delete(Hasta hasta)
        {
            _hastaDal.Delete(hasta);
        }

        public List<Hasta> GetAll()
        {
            return _hastaDal.GetList();
        }

        public Hasta GetById(int hastaId)
        {
            return _hastaDal.Get(h => h.HastaId == hastaId);
        }

        public void Update(Hasta hasta)
        {
            _hastaDal.Update(hasta);
        }
    }
}