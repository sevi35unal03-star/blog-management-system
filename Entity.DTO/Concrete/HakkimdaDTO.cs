using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    public class HakkimdaDTO:IDTO
    {
        public int HakkimdaId { get; set; }
        public string HakkimdaYazi { get; set; }
        public string HakkimdaAciklama { get; set; }
    }
}
