using HastaneOtomasyonu.Core.DataAccess;
using HastaneOtomasyonu.Entities.Concrete;

namespace HastaneOtomasyonu.DataAccess.Abstract
{
    public interface IDoktorDal : IEntityRepository<Doktor>
    {
        // İleride "DoktoruBranşaGöreGetir" gibi özel metotlar gerekirse buraya yazarız.
        // Şimdilik boş kalsın, standart işlemler yeterli.
    }
}