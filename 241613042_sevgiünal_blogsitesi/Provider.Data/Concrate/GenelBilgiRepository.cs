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
    public class GenelBilgiRepository : IGenelBilgiRepository
    {
        public void Add(GenelBilgiDto guncelBilgi)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {

            using (var db = new blogDataContext())
            {
                var c = db.GenelBilgi.FirstOrDefault(x => x.GenelBilgiId == id);

                if (c != null)
                {
                    db.GenelBilgi.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
          
        }

        public GenelBilgiDto Get( int id)
        {
            using (var db = new blogDataContext())
            {
                var x = db.GenelBilgi.FirstOrDefault(c => c.GenelBilgiId == id);
                if (x == null) return null;

                return new GenelBilgiDto
                {
                    GenelBilgiId = x.GenelBilgiId,
                    AdSoyad = x.AdSoyad,
                    Meslek = x.Meslek,
                    EkBilgi = x.EkBilgi,
                    Eposta = x.Eposta,
                    Telefon = x.Telefon

                };
            }
        }

        public GenelBilgiDto Get()
        {
            throw new NotImplementedException();
        }

        public List<GenelBilgiDto> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.GenelBilgi
                    .Select(x => new GenelBilgiDto
                    {
                        GenelBilgiId = x.GenelBilgiId,
                        EkBilgi = x.EkBilgi,
                        Meslek = x.Meslek,
                        AdSoyad = x.AdSoyad,
                        Eposta = x.Eposta,
                        Telefon = x.Telefon


                    }).ToList();
            }
        }

        public GelenMesajDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(GenelBilgiDto entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new GenelBilgi
                {
                    EkBilgi = entity.EkBilgi
                };

                db.GenelBilgi.InsertOnSubmit(c);
                db.SubmitChanges();
            }
      
        }

        public void Update(GenelBilgiDto entity)
        {
            using (var db = new blogDataContext())
            {
                var c = db.GenelBilgi.FirstOrDefault(x => x.GenelBilgiId == entity.GenelBilgiId);

                if (c != null)
                {
                    c.EkBilgi = entity.EkBilgi;
                    db.SubmitChanges();
                }
            }
    
        }

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<GenelBilgiDto>.Delete(int id)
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

        GenelBilgiDto IRepositoryy<GenelBilgiDto>.GetById(int id)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<GenelBilgiDto>.Insert(GenelBilgiDto entity)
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

        bool IRepositoryy<GenelBilgiDto>.Update(GenelBilgiDto entity)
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
