using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Microsoft.SqlServer.Server;
using Provider.Data.Abstract;
using Provider.Data.Model;

namespace Provider.Data.Concrate
{
    public class HakkimdaRepository : IHakkimdaRepository
    {
        public void Delete(int id)
        {
            using (var db = new blogDataContext())
            {
                var c = db.Hakkimda.FirstOrDefault(x => x.HakkimdaId == id);

                if (c != null)
                {
                    db.Hakkimda.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
         
        }

        public HakkimdaDTO Get(int id)
        {
            using (var db = new blogDataContext())
            {
                var x = db.Hakkimda.FirstOrDefault(c => c.HakkimdaId == id);
                if (x == null) return null;

                return new HakkimdaDTO
                {
                    HakkimdaId = x.HakkimdaId,
                    HakkimdaAciklama = x.HakkimdaAciklama,
                    HakkimdaYazi = x.HakkimdaYazi
                  
                };
            }
        }

        public HakkimdaDTO Get()
        {
            throw new NotImplementedException();
        }

        public List<HakkimdaDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.Hakkimda
                    .Select(x => new HakkimdaDTO
                    {
                        HakkimdaId = x.HakkimdaId,
                        HakkimdaAciklama = x.HakkimdaAciklama,
                        HakkimdaYazi = x.HakkimdaYazi

                    }).ToList();
            }
        }

        public HakkimdaDTO GetById(int id)
        {
            using (var db = new blogDataContext()) // DataContext adınızı kontrol edin
            {
                // 1. Veritabanından, verilen ID'ye sahip Hakkımda kaydını çekin.
                var entity = db.Hakkimda.FirstOrDefault(h => h.HakkimdaId == id);

                if (entity != null)
                {
                    // 2. Entity nesnesini HakkimdaDTO'ya dönüştürün (Mapping).
                    // NOT: Alan isimleri (HakkimdaBaslik, HakkimdaAciklama)
                    // veritabanınızdaki tablonun kolon isimleriyle eşleşmelidir.
                    return new HakkimdaDTO
                    {
                        HakkimdaId = entity.HakkimdaId,
                        HakkimdaYazi = entity.HakkimdaYazi,
                        HakkimdaAciklama = entity.HakkimdaAciklama
                    };
                }

                // Kayıt bulunamazsa boş değer döndür.
                return null;
            }
        }

        public void Insert(HakkimdaDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new Hakkimda
                {
                    HakkimdaYazi = entity.HakkimdaYazi
                };

                db.Hakkimda.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        
        }

        public void Update(HakkimdaDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = db.Hakkimda.FirstOrDefault(x => x.HakkimdaId == entity.HakkimdaId);

                if (c != null)
                {
                    c.HakkimdaYazi = entity.HakkimdaYazi;
                    db.SubmitChanges();
                }
            }
        
        }

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<HakkimdaDTO>.Delete(int id)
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

        bool IRepositoryy<HakkimdaDTO>.Insert(HakkimdaDTO entity)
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

        bool IRepositoryy<HakkimdaDTO>.Update(HakkimdaDTO entity)
        {
            try
            {
                // Yukarıdaki void Insert(EgitimDTO entity) metodunu çağırıyoruz
                Update(entity);
                return true; // Başarılı olursa true dön
            }
            catch (Exception)
            {
                return false; // Hata olursa false dön
            }
        }
    }
}
