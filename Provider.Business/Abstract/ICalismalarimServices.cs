using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface ICalismalarimServices
    {
        void Add(CalismaDTO yeniEgitim);
        void Delete(int CalismalarimId);
        List<CalismaDTO> GetAll();
        CalismaDTO GetById(int id);
        void Update(CalismaDTO guncelCalisma);
    }
}
