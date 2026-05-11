using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Provider.Data.Model;

namespace Provider.Data.Abstract
{
   public interface IİsDeneyimRepository:IRepositoryy<DeneyimDTO>
    {
        void Add(BiİsDeneyim yeniDeneyim);
        void Add(DeneyimDTO yeniDeneyim);
        BiİsDeneyim Get(int id);
        void Update(BiİsDeneyim entity);

    }
}
