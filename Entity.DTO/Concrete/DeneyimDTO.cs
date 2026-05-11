using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class DeneyimDTO:IDTO
    {
        public int İsDeneyimId { get; set; }
        public string Pozisyon { get; set; }
        public string SirketAdi { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public string Aciklama { get; set; }
    }
}
