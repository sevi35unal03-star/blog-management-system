using System.Collections.Generic;
using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Data.Abstract;

namespace Provider.Business.Concrete
{
    public class GelenMesajManager : IGelenMesajServices
    {
        // 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        private readonly IGelenMesajRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public GelenMesajManager(IGelenMesajRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }

        public void Add(GelenMesajDTO yeniMesaj)
        {
            _repository.Add(yeniMesaj);
        }

        public void Delete(int mesajId)
        {
            _repository.Delete(mesajId);
        }

        public List<GelenMesajDTO> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public GelenMesajDTO GetById(int id)
        {
            return _repository.GetById(id);
        }
    }
}
