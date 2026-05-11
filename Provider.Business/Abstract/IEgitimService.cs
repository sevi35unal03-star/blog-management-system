using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IEgitimService
    {
        void Add(EgitimDTO yeniEgitim);
        void Delete(int egitimId);
        List<EgitimDTO> GetAll();
        void Update(EgitimDTO guncelEgitim);
    }
}
