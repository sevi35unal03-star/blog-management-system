using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class YetenekDTO: IDTO
    {
        public int YetenekId { get; set; }
        public string YetenekAdi { get; set; }
        public int YetenekYüzdesi{ get; set; }
    }
}
