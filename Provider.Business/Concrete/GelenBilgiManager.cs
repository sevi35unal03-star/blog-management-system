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
    public class GelenBilgiManager : IGenelBilgiService
    {
        // 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
        private readonly IGenelBilgiRepository _repository;

        // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
        public GelenBilgiManager(IGenelBilgiRepository repository)
        {
            _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
        }

        public void Add(GenelBilgiDto guncelBilgi)
        {
            _repository.Add(guncelBilgi);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        public GenelBilgiDto Get()
        {
            throw new NotImplementedException();
        }

        public List<GenelBilgiDto> GetAll()
        {
            // 3. Artık _repository nesnesi üzerinden metodu çağırın.
            return _repository.GetAll();
        }

        public GenelBilgiDto GetById(int id)
        {
            return _repository.GetById(id);
        }

        public bool Insert(GenelBilgiDto entity)
        {
            throw new NotImplementedException();
        }

        public void Update(GenelBilgiDto entity)
        {
            _repository.Update(entity);
        }

        void IGenelBilgiService.Update(GenelBilgiDto guncelBilgi)
        {
            throw new NotImplementedException();
        }
    }
}
