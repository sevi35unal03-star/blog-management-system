using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Business.Abstract
{
    public interface IYapilanİsService
    {
        void Add(YapilanİsDTO yeniİs);
        void Delete(int isId);
        List<YapilanİsDTO> GetAll();
        YapilanİsDTO GetById(int id);
        void Update(YapilanİsDTO guncelİs);
    }
}
