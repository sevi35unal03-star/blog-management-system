using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Concrete;
using Microsoft.SqlServer.Server;

namespace Provider.Data.Abstract
{
    public interface IYapilanİsRepository : IRepositoryy<YapilanİsDTO>
    {
        void Add(YapilanİsDTO yeniİs);
        YapilanİsDTO Get();

        }
    }
