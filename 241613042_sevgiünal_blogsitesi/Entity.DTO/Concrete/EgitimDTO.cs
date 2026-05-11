using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class EgitimDTO:IDTO
    {
        public int EgitimId { get; set; }
        public string EgitimAdi { get; set; }
        public string OkulAdi { get; set; }
        public DateTime BaslangicYili { get; set; }
        public DateTime BitisYili { get; set; }
        public string Aciklama { get; set; }
    }
}
