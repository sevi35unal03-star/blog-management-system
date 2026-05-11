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
    public class isDeneyimRepository : IİsDeneyimRepository
    {
        public int İsDeneyimId { get; private set; }

        //<> genel liste, aynı türden verileri bir arda tut, boyutu din
        public List<DeneyimDTO> GetALL()
        {
            using (var db = new blogDataContext())
            {
                return db.BiİsDeneyim
                    .Select(x => new DeneyimDTO
                    {
                        İsDeneyimId = x.İsDeneyimId,
                        Pozisyon = x.Pozisyon,
                        SirketAdi = x.SirketAdi,
                        BaslangicTarihi = x.BalangicTarihi,
                        Aciklama = x.Aciklama
                    })
                    .ToList();
            }
        }
        public void Delete(int id)
        {

            using (var db = new blogDataContext())
            {
                var c = db.BiİsDeneyim.FirstOrDefault(x => x.İsDeneyimId == id);

                if (c != null)
                {
                    db.BiİsDeneyim.DeleteOnSubmit(c);
                    db.SubmitChanges();
                }
            }
           
        }

        public DeneyimDTO Get()
        {

            using (var db = new blogDataContext())
            {
                var x = db.BiİsDeneyim.FirstOrDefault(c => c.İsDeneyimId == İsDeneyimId);
                if (x == null) return null;

                return new DeneyimDTO
                {
                    İsDeneyimId = x.İsDeneyimId,
                    Pozisyon = x.Pozisyon,
                    Aciklama=x.Aciklama,
                    SirketAdi=x.SirketAdi
                };
            }
           
        }

        public List<DeneyimDTO> GetAll()
        {
            using (var db = new blogDataContext())
            {
                return db.BiİsDeneyim
                    .Select(x => new DeneyimDTO
                    {
                        İsDeneyimId = x.İsDeneyimId,
                        Pozisyon = x.Pozisyon,
                        SirketAdi = x.SirketAdi,
                        Aciklama=x.Aciklama,
                        BaslangicTarihi = x.BalangicTarihi
                     
                    })
                    .ToList();
            }
        }

        public DeneyimDTO GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Insert(DeneyimDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new BiİsDeneyim
                {
                   
                    Pozisyon= entity.Pozisyon,
                    SirketAdi=entity.SirketAdi,
                    Aciklama=entity.Aciklama,
                    BalangicTarihi=entity.BaslangicTarihi
                    //   BalangicYili = entity.BaslangicYili,
                    //  BitisYili = entity.BitisYili

                };

                db.BiİsDeneyim.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        }

        public void Update(DeneyimDTO entity)
        {
            using (var db = new blogDataContext())
            {
                Console.WriteLine("Gelen ID: " + entity.İsDeneyimId);

                var c = db.BiİsDeneyim
                          .FirstOrDefault(x => x.İsDeneyimId == entity.İsDeneyimId);

                if (c == null)
                {
                    Console.WriteLine("Kayıt bulunamadı!");
                    return;
                }

                c.SirketAdi = entity.SirketAdi;
                c.Pozisyon = entity.Pozisyon;
                c.Aciklama = entity.Aciklama;
                c.BalangicTarihi = entity.BaslangicTarihi;

                db.SubmitChanges();

                Console.WriteLine("Güncelleme tamamlandı.");
            }
        }

        
        public void Add(DeneyimDTO entity)
        {
            using (var db = new blogDataContext())
            {
                var c = new BiİsDeneyim
                {
                    Aciklama = entity.Aciklama,
                    Pozisyon = entity.Pozisyon,
                    SirketAdi= entity.SirketAdi,
                    BalangicTarihi= entity.BaslangicTarihi
                  

                };

                db.BiİsDeneyim.InsertOnSubmit(c);
                db.SubmitChanges();
            }
        }


        bool IRepositoryy<DeneyimDTO>.Update(DeneyimDTO entity)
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

        bool IRepositoryy<DeneyimDTO>.Delete(int id)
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

        public void Update(EgitimDTO entity)
        {
            throw new NotImplementedException();
        }

        bool IRepositoryy<DeneyimDTO>.Insert(DeneyimDTO entity)
        {
            throw new NotImplementedException();
        }

        public void Add(BiİsDeneyim yeniEgitim)
        {
            throw new NotImplementedException();
        }

        public BiİsDeneyim Get(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(BiİsDeneyim entity)
        {
            throw new NotImplementedException();
        }
    }
}
