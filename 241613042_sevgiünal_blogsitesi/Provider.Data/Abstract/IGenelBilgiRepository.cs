using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Data.Abstract
{
    public interface IGenelBilgiRepository : IRepositoryy<GenelBilgiDto>
    {
        void Add(GenelBilgiDto guncelBilgi);
        GenelBilgiDto Get();
    }
}
