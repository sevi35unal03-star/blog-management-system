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
    public class YapilanİsRepository : IYapilanİsRepository
    {
        public void Add(YapilanİsDTO yeniİs)
        {

              using (var db = new blogDataContext())
            {
                var c = new Yapilanİs
                {
                    Aciklama = yeniİs.Aciklama,
                    Baslik = yeniİs.Baslik,
                    SiraNo= yeniİs.SiraNo

                };

                db.Yapilanİs.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        }
    


        public void Delete(int id)
        {
            using (var db = new blogDataContext())
            {
                var c = db.Yapilanİs.FirstOrDefault(x => x.YapilanİsId == id);

                if (c != null)
                {
                    db.Yapilanİs.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
  
        }

        public YapilanİsDTO Get(int id)
        {
            using (var db = new blogDataContext())
            {
                var x = db.Yapilanİs.FirstOrDefault(c => c.YapilanİsId == id);
                if (x == null) return null;

                return new YapilanİsDTO
                {
                    YapilanİsId = x.YapilanİsId,
                    Baslik = x.Baslik,
                    Aciklama = x.Aciklama,
                    SiraNo = x.SiraNo
                };
            }
        }

        public YapilanİsDTO Get()
        {
            throw new NotImplementedException();
        }

        public List<YapilanİsDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.Yapilanİs
                    .Select(x => new YapilanİsDTO
                    {
                        YapilanİsId = x.YapilanİsId,
                        Baslik = x.Baslik,
                        Aciklama = x.Aciklama
                    })
                    .ToList();
            }
        }

        public YapilanİsDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(YapilanİsDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new Yapilanİs
                {
                    YapilanİsId = entity.YapilanİsId
                };

                db.Yapilanİs.InsertOnSubmit(c);
                db.SubmitChanges();
            }
          
        }

        public void Update(YapilanİsDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var m = db.Yapilanİs.FirstOrDefault(x => x.YapilanİsId == entity.YapilanİsId);

                m.Baslik = entity.Baslik;
                m.Aciklama = entity.Aciklama;
                m.SiraNo = entity.SiraNo;

                db.SubmitChanges();
            }
        }

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<YapilanİsDTO>.Delete(int id)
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

        bool IRepositoryy<YapilanİsDTO>.Insert(YapilanİsDTO entity)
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

        bool IRepositoryy<YapilanİsDTO>.Update(YapilanİsDTO entity)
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

    public interface IYapilanİsRepository<T>
    {
    }
}
