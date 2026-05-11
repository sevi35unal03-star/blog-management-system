using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class GelenMesajDTO:IDTO
    {
        public int MesajId { get; set; }
        public string Isim { get; set; }
        public string Soyisim { get; set; }
        public string Eposta { get; set; }
        public string Telefon { get; set; }
        public string MesajIcerik { get; set; }
        public DateTime GonderimTarihi { get; set; }
    }
}
