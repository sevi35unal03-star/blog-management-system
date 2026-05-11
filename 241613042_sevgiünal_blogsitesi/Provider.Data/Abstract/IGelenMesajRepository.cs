using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Provider.Data.Repository;

namespace Provider.Data.Abstract
{
  public  interface IGelenMesajRepository : IRepositoryy<GelenMesajDTO>
    {
        void Add(GelenMesajDTO yeniMesaj);
        GelenMesajDTO Get(int id);
    }
}
