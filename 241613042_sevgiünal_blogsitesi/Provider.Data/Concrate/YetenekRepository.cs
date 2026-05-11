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
    public class YetenekRepository : IYetenekRepository
    {
        public void Add(YetenekDTO yeniYetenek)
        {
            Insert(yeniYetenek);
        }

        public void Delete(int id)
        {
            using (var db = new blogDataContext())
            {
                var c = db.BiYetenek.FirstOrDefault(x => x.YetenekId == id);

                if (c != null)
                {
                    db.BiYetenek.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
        }

        public YetenekDTO Get()
        {
            throw new NotImplementedException();
        }

        public List<YetenekDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.BiYetenek
                    .Select(x => new YetenekDTO
                    {
                        YetenekId = x.YetenekId,
                        YetenekAdi = x.YetenekAdi,
                        YetenekYüzdesi = (int)x.YetenekYüzdesi // <--- 1. KRİTİK DÜZELTME
                    })
                    .ToList();
            }
        }

        public YetenekDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(YetenekDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var yetenekEntity = new BiYetenek
                {
                    YetenekAdi = entity.YetenekAdi,
                    YetenekYüzdesi = entity.YetenekYüzdesi
                };

                db.BiYetenek.InsertOnSubmit(yetenekEntity);
                db.SubmitChanges();
            }
        }

        public void Update(YetenekDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var y = db.BiYetenek.FirstOrDefault(x => x.YetenekId == entity.YetenekId);

                if (y != null) // <--- 2. KRİTİK DÜZELTME
                {
                    y.YetenekAdi = entity.YetenekAdi;
                    y.YetenekYüzdesi = entity.YetenekYüzdesi;

                    db.SubmitChanges();
                }
            }
        }

        // --- Diğer metotlar (Yetenek DTO'su ile ilgisi olmayan veya arayüz uygulayan) ---
        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<YetenekDTO>.Delete(int id)
        {
            try
            {
                Delete(id);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        bool IRepositoryy<YetenekDTO>.Insert(YetenekDTO entity)
        {
            try
            {
                Insert(entity);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        bool IRepositoryy<YetenekDTO>.Update(YetenekDTO entity)
        {
            try
            {
                Update(entity);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    public interface IYetenekRepository<T>
    {
    }
}