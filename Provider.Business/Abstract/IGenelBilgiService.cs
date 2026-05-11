using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IGenelBilgiService
    {
        void Add(GenelBilgiDto guncelBilgi);
        List<GenelBilgiDto> GetAll();
        GenelBilgiDto GetById(int v);
        void Update(GenelBilgiDto guncelBilgi);
    }
}
