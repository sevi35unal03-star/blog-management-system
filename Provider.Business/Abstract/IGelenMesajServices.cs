using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using System.Collections.Generic;

namespace Provider.Business.Abstract
{
    public interface IGelenMesajServices
    {
        void Add(GelenMesajDTO yeniMesaj);
        void Delete(int mesajId);
        List<GelenMesajDTO> GetAll();
        GelenMesajDTO GetById(int id);
    }
}
