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
    public class HakkimdaManager : IHakkimdaService
    {
        // 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        private readonly IHakkimdaRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public HakkimdaManager(IHakkimdaRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }

        public List<HakkimdaDTO> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public HakkimdaDTO GetById(int id)
        {
            return _repository.GetById(id);
        }
    }
}
