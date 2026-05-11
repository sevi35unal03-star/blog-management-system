using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Data.Abstract;

namespace Provider.Business.Concrete
{
    public class EgitimManager : IEgitimService
    {

        // 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        private readonly IEgitimRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public EgitimManager(IEgitimRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }

        public void Add(EgitimDTO yeniEgitim)
        {
            _repository.Add(yeniEgitim);
        }

        public void Delete(int egitimId)
        {
            _repository.Delete(egitimId);
        }

        public List<EgitimDTO> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public EgitimDTO GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Update(EgitimDTO guncelEgitim)
        {
            _repository.Update(guncelEgitim);
        }
    }
}

