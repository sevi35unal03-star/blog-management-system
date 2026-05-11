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
    public class CalismalarimRepository : ICalismalarimRepository
    {
        public int CalismalarimId { get; private set; }

        public void Add(CalismaDTO yeniEgitim)
        {
            using (var db = new blogDataContext())
            {
                var c = new Calisma
                {
                    CalismaBaslik = yeniEgitim.CalismaBaslik,
                    CalismaAciklama = yeniEgitim.CalismaAciklama,
                    CalismaGörsel = "görsel1"
                };
            
                db.Calisma.InsertOnSubmit(c);
                db.SubmitChanges();
            }

        }

        public void Delete(int id)
        {
            //Her bir öğeyi x olarak kabul et ve bu x'in içindeki CalismalarimId değeri,
            //benim gönderdiğim id'ye eşit mi diye bak.
            //LAMBDA fonksiyonu kullanımı
            //firstondefault  ilk kaydı getirir.
            //submitchanged tüm değişiklikleri veritabanına kalıcı olarak işleyen metottur.

            using (var db = new blogDataContext())
            {
                var c = db.Calisma.FirstOrDefault(x => x.CalismalarimId == id);

                if (c != null)
                {
                    db.Calisma.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
           
        }

        public CalismaDTO Get()
        {

            using (var db = new blogDataContext())
            {
                var x = db.Calisma.FirstOrDefault(c => c.CalismalarimId == CalismalarimId);
                if (x == null) return null;

                return new CalismaDTO
                {
                    CalismalarimId = x.CalismalarimId,
                    CalismaBaslik = x.CalismaBaslik,
                    CalismaGörsel= x.CalismaGörsel,
                    CalismaAciklama = x.CalismaAciklama,
                };
            }
       
        }

        public List<CalismaDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.Calisma
                    .Select(x => new CalismaDTO
                    {
                        CalismalarimId = x.CalismalarimId,
                        CalismaAciklama = x.CalismaAciklama,
                        CalismaBaslik = x.CalismaBaslik,
                        CalismaGörsel = x.CalismaGörsel
                    }).ToList();
            }
        }

        public CalismaDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(CalismaDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new Calisma
                {
                    CalismaBaslik = entity.CalismaBaslik,
                    CalismaAciklama=entity.CalismaAciklama,
                    CalismaGörsel= entity.CalismaGörsel
                };

                db.Calisma.InsertOnSubmit(c);
                db.SubmitChanges();
            }
            
        }

        public void Update(CalismaDTO entity)
        {
            using (var db = new blogDataContext())
            {
                // 1. Güncellenecek nesneyi çek 
                var c = db.Calisma.FirstOrDefault(x => x.CalismalarimId == entity.CalismalarimId);

                if (c != null)
                {
                    // 2. Sadece kullanıcıdan gelen güncel alanları değiştir
                    c.CalismaBaslik = entity.CalismaBaslik;
                    c.CalismaAciklama = entity.CalismaAciklama;

                  

                    db.SubmitChanges(); // Değişiklikleri veritabanına kaydet
                }
            }

        }

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<CalismaDTO>.Delete(int id)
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

        bool IRepositoryy<CalismaDTO>.Insert(CalismaDTO entity)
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

        bool IRepositoryy<CalismaDTO>.Update(CalismaDTO entity)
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
