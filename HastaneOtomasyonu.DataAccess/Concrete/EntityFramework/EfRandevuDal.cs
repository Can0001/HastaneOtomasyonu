using HastaneOtomasyonu.Core.DataAccess.EntityFramework;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace HastaneOtomasyonu.DataAccess.Concrete.EntityFramework
{
    public class EfRandevuDal : EfEntityRepositoryBase<Randevu, HastaneContext>, IRandevuDal
    {
        public override List<Randevu> GetList(System.Linq.Expressions.Expression<Func<Randevu, bool>> filter = null)
        {
            using (var context = new HastaneContext())
            {
                return filter == null
                    ? context.Set<Randevu>().Include(x => x.Doktor).Include(x => x.Hasta).ToList()
                    : context.Set<Randevu>().Include(x => x.Doktor).Include(x => x.Hasta).Where(filter).ToList();
            }
        }
    }
}