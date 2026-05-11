using System;
using System.Collections.Generic;
using System.Linq;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Data.Abstract; // IYetenekRepository'nin bulunduğu namespace
using Provider.Data.Concrate;
using Provider.Data.Model;

namespace Provider.Business.Concrete
{
    public class YetenekManager : IYetenekService
    {
        // Yalnızca Arayüz (_repository) alanını tutun ve kullanın.
        private readonly IYetenekRepository _repository;

        // Constructor: Yalnızca Arayüz (IYetenekRepository) nesnesini dışarıdan alın.
        public YetenekManager(IYetenekRepository repository)
        {
            // _repository alanını başlatın.
            _repository = repository;
        }

        //data da yapilan işler çekildi
        public void Add(YetenekDTO yeniYetenek)
        {
            _repository.Add(yeniYetenek);
        }

        public void Delete(int YetenekId)
        {
            _repository.Delete(YetenekId);
        }

        public List<YetenekDTO> GetAll()
        {
            // GetAll metodunu Manager yerine Repository'ye taşımanız önerilir. Ama hata aklıyom orda
            
            using (blogDataContext db = new blogDataContext())
            {
                return db.BiYetenek
                    .Select(x => new YetenekDTO
                    {
                        YetenekAdi = x.YetenekAdi,
                        YetenekId = x.YetenekId,
                    })
                    .ToList();
            }
        }

        public YetenekDTO GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Update(YetenekDTO guncelYetenek)
        {
            _repository.Update(guncelYetenek);
        }
    }
}