using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Provider.Data.Abstract;
using Provider.Data.Model;

namespace Provider.Data.Repository
{
    public class GelenMesajRepository : IGelenMesajRepository
    {
        public void Add(GelenMesajDTO yeniMesaj)
        {
           using (var db = new blogDataContext())
            {
                var c = new GelenMesajlar
                {
                    İsim = yeniMesaj.Isim,
                    Soyisim=yeniMesaj.Soyisim,
                    Eposta=yeniMesaj.Eposta,
                    Telefon = yeniMesaj.Telefon,
                    Mesajİcerik = yeniMesaj.MesajIcerik,
                    GönderimTarihi=yeniMesaj.GonderimTarihi

                };

                db.GelenMesajlar.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        }

        public void Delete(int id)
        {
            using (var db = new blogDataContext())
            {
                var c = db.GelenMesajlar.FirstOrDefault(x => x.MesajId == id);

                if (c != null)
                {
                    db.GelenMesajlar.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
          
        }

        public GelenMesajDTO Get(int id)
        {
            using (var db = new blogDataContext())
            {
                var x = db.GelenMesajlar.FirstOrDefault(c => c.MesajId == id);
                if (x == null) return null;

                return new GelenMesajDTO
                {
                    MesajId = x.MesajId,
                    MesajIcerik = x.Mesajİcerik,
                    GonderimTarihi = x.GönderimTarihi,
                    Isim = x.İsim,
                    Soyisim = x.Soyisim,
                    Eposta = x.Eposta,
                    Telefon = x.Telefon

                };
            }
        }

        public GelenMesajDTO Get()
        {
            throw new NotImplementedException();
        }

        public List<GelenMesajDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.GelenMesajlar
                    .Select(x => new GelenMesajDTO
                    {
                        MesajId = x.MesajId,
                        MesajIcerik = x.Mesajİcerik,
                        Isim = x.İsim,
                        Soyisim = x.Soyisim,
                        Eposta = x.Eposta,
                        Telefon = x.Telefon


                    }).ToList();
            }
        }

        public GelenMesajDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(GelenMesajDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new GelenMesajlar
                {
                    Mesajİcerik = entity.MesajIcerik
                };

                db.GelenMesajlar.InsertOnSubmit(c);
                db.SubmitChanges();
            }

        }

        public void Update(GelenMesajDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = db.GelenMesajlar.FirstOrDefault(x => x.MesajId == entity.MesajId);

                if (c != null)
                {
                    c.Mesajİcerik = entity.MesajIcerik;
                    db.SubmitChanges();
                }
            }
          
        }

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<GelenMesajDTO>.Delete(int id)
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

        bool IRepositoryy<GelenMesajDTO>.Insert(GelenMesajDTO entity)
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

        bool IRepositoryy<GelenMesajDTO>.Update(GelenMesajDTO entity)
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
