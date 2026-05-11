using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Data.Abstract
{
  public interface IEgitimRepository:IRepositoryy<EgitimDTO>
    {
        void Add(EgitimDTO yeniEgitim);
        EgitimDTO Get(int id);
        void Update(EgitimDTO entity);
    }
}
