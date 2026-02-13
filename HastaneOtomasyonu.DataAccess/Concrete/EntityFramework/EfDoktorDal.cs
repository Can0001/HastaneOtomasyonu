using HastaneOtomasyonu.Core.DataAccess.EntityFramework;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using Microsoft.EntityFrameworkCore; // Include için şart!

namespace HastaneOtomasyonu.DataAccess.Concrete.EntityFramework
{
    public class EfDoktorDal : EfEntityRepositoryBase<Doktor, HastaneContext>, IDoktorDal
    {
        // Standart listeleme metodunu değiştiriyoruz (Override)
        public override List<Doktor> GetList(System.Linq.Expressions.Expression<Func<Doktor, bool>> filter = null)
        {
            using (var context = new HastaneContext())
            {
                // Veritabanına "Doktorları getirirken Poliklinik bilgisini de (Include) getir" diyoruz.
                return filter == null
                    ? context.Set<Doktor>().Include(x => x.Poliklinik).ToList()
                    : context.Set<Doktor>().Include(x => x.Poliklinik).Where(filter).ToList();
            }
        }
    }
}