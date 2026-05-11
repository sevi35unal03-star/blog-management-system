using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class GenelBilgiDto:IDTO
    {
        public int GenelBilgiId { get; set; }
        public string AdSoyad { get; set; }
        public string Meslek { get; set; }
        public string EkBilgi { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }
     
    }
}
