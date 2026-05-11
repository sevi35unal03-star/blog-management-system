using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IİsDeneyimService
    {
        void Add(DeneyimDTO yeniDeneyim);
        void Delete(int deneyimId);
        List<DeneyimDTO> GetAll();
        DeneyimDTO GetById(int id);
        void Update(DeneyimDTO guncelDeneyim);
    }
}
