using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IHakkimdaService
    {
        List<HakkimdaDTO> GetAll();
        HakkimdaDTO GetById(int id);
    }
}
