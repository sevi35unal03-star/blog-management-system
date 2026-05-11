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
    public class İsDeneyimManager : IİsDeneyimService
        {// 1. Repository Arayüzü için özel bir alan (private field) tanımlayın.
            private readonly IİsDeneyimRepository _repository;

            // 2. Constructor (Kurucu Metot) ile Repository nesnesini dışarıdan alın.
            public İsDeneyimManager(IİsDeneyimRepository repository)
            {
                _repository = repository; // Dışarıdan gelen nesneyi alana atayın.
            }

        public void Add(DeneyimDTO yeniDeneyim)
        {
            _repository.Add(yeniDeneyim);
        }

        public void Delete(int deneyimId)
        {
            _repository.Delete(deneyimId);
        }

        public List<DeneyimDTO> GetAll()
            {
                // 3. Artık _repository nesnesi üzerinden metodu çağırın.
                return _repository.GetAll();
            }

            public DeneyimDTO GetById(int id)
            {
                return _repository.GetById(id);
            }

        public void Update(DeneyimDTO guncelDeneyim)
        {
            _repository.Update(guncelDeneyim);
        }
    }
    }

