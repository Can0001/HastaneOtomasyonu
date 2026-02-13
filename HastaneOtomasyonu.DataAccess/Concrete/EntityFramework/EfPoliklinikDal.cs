using HastaneOtomasyonu.Core.DataAccess.EntityFramework;
using HastaneOtomasyonu.DataAccess.Abstract;
using HastaneOtomasyonu.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace HastaneOtomasyonu.DataAccess.Concrete.EntityFramework
{
    public class EfPoliklinikDal : EfEntityRepositoryBase<Poliklinik, HastaneContext>, IPoliklinikDal
    {
    }
}
