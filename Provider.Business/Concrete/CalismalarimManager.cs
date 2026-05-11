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
    //sınıfın içine yapıcı constructor metod
    //CalismalarimManager : ICalismalarimServices kalıtım örneği
    public class CalismalarimManager : ICalismalarimServices
    {
        // 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        // Repository Pattern (Repository Deseni) public
        //readonly bu değişken sadece constructor içinde doldurulabilir onu diyor.
        private readonly ICalismalarimRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public CalismalarimManager(ICalismalarimRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }
        //metot
        public void Add(CalismaDTO yeniEgitim)
        {
            _repository.Add(yeniEgitim);
        }

        public void Delete(int CalismalarimId)
        {
            _repository.Delete(CalismalarimId);
        }

        public List<CalismaDTO> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public CalismaDTO GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Update(CalismaDTO guncelEgitim)
        {
            _repository.Update(guncelEgitim);
        }
    }
}

