using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Provider.Data.Abstract;
using Provider.Data.Model;

namespace Provider.Data.Concrate
{
    public class EgitimRepository : IEgitimRepository
    {
        public DateTime BalangicYili { get; private set; }
        public DateTime BitisYili { get; private set; }

        public EgitimDTO Get(int id)
        {

            using (var db = new blogDataContext())
            {
                var x = db.BiEgitim.FirstOrDefault(c => c.EgitimId == id);// entity //EgitimId
                if (x == null) return null;
                return new EgitimDTO
                {
                    EgitimId = x.EgitimId,
                    EgitimAdi = x.EgitimAdi,
                    OkulAdi = x.OkulAdi,
                    Aciklama = x.Aciklama
                };
            }

        }

        public List<EgitimDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.BiEgitim
                    .Select(x => new EgitimDTO
                    {
                        EgitimId = x.EgitimId,
                        EgitimAdi = x.EgitimAdi,
                        OkulAdi = x.OkulAdi,
                        Aciklama = x.Aciklama,
                       // BaslangicYili = x.BalangicYili,
                        //BitisYili = x.BitisYili,
                        
                    }).ToList();
            }
        }

        public EgitimDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(EgitimDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new BiEgitim
                {
                    EgitimAdi = entity.EgitimAdi,
                    OkulAdi=entity.OkulAdi,
                    Aciklama=entity.Aciklama,
                 //   BalangicYili = entity.BaslangicYili,
                  //  BitisYili = entity.BitisYili

                };

                db.BiEgitim.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        }

        public void Update(EgitimDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = db.BiEgitim.FirstOrDefault(x => x.EgitimId == entity.EgitimId);

                if (c != null)
                {
                    c.EgitimAdi = entity.EgitimAdi;
                    c.Aciklama = entity.Aciklama;
                    c.OkulAdi = entity.OkulAdi;
                    BalangicYili = entity.BaslangicYili;
                    BitisYili = entity.BitisYili;
                    db.SubmitChanges();
                }
            }

        }
        public void Delete(int id)
        {

            using (var db = new blogDataContext())
            {
                var c = db.BiEgitim.FirstOrDefault(x => x.EgitimId == id);

                if (c != null)
                {
                    db.BiEgitim.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
        }

        bool IRepositoryy<EgitimDTO>.Insert(EgitimDTO entity)
        {
            try
            {
                // Yukarıdaki void Insert(EgitimDTO entity) metodunu çağırıyoruz
                Insert(entity);
                return true; // Başarılı olursa true dön
            }
            catch (Exception)
            {
                return false; // Hata olursa false dön
            }
        }

        bool IRepositoryy<EgitimDTO>.Update(EgitimDTO entity)
        {
            try
            {
                // Yukarıdaki void update(EgitimDTO entity) metodunu çağırıyoruz
                Update(entity);
                return true; // Başarılı olursa true dön
            }
            catch (Exception)
            {
                return false; // Hata olursa false dön
            }
        }

        bool IRepositoryy<EgitimDTO>.Delete(int id)
        {
            try
            {
                // Yukarıdaki void Insert(EgitimDTO entity) metodunu çağırıyoruz
                Delete(id);
                return true; // Başarılı olursa true dön
            }
            catch (Exception)
            {
                return false; // Hata olursa false dön
            }
        }

        public void Add(EgitimDTO yeniEgitim)
        {
            Insert(yeniEgitim);
        }
    }
}

