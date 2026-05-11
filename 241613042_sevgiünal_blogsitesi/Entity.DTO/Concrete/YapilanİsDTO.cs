using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class YapilanİsDTO :IDTO
    {
        public int YapilanİsId { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public int SiraNo { get; set; }
      
    }
}
