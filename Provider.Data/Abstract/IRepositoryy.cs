using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;

namespace Provider.Data.Abstract
{
    //Repository Design Pattern (Depo Tasarım Deseni) için bir Interface (Arayüz) tanımlandı. T generic genel
    public interface IRepositoryy <T>
    {
        List<T> GetAll();
        T GetById(int id);
        bool Insert(T entity);
        bool Update(T entity);
        bool Delete(int id);
        void Update(EgitimDTO entity);
    }
}
