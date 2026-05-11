using Entity.DTO.Concrete;
using Provider.Business.Abstract;
using Provider.Data.Abstract;
using Provider.Data.Concrate;
using System.Collections.Generic;

namespace Provider.Business.Concrete
{
    public class YapilanİsManager : IYapilanİsService
    {// 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        private readonly IYapilanİsRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public YapilanİsManager(IYapilanİsRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }

        public void Add(YapilanİsDTO yeniİs)
        {
            _repository.Add(yeniİs);

        }

        public void Delete(int isId)
        {
            _repository.Delete(isId);
        }

        public List<YapilanİsDTO> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public YapilanİsDTO GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Update(YapilanİsDTO guncelİs)
        {
            _repository.Update(guncelİs);
        }
    }
}
