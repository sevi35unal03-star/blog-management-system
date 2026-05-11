using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Data.Abstract
{
    //Irepositoryden kalıtım alırlar 
    public interface ICalismalarimRepository:IRepositoryy<CalismaDTO>
    {
        void Add(CalismaDTO yeniEgitim);
        CalismaDTO Get();
    }
}
