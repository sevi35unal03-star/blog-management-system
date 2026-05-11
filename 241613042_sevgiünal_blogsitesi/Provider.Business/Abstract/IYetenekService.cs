using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IYetenekService
    {
        void Add(YetenekDTO yeniYetenek);
        void Delete(int yetenekId);
        List<YetenekDTO> GetAll();
        void Update(YetenekDTO guncelYetenek);
    }
}
