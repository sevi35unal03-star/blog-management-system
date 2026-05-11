using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Entity.DTO.Abstract;

namespace Entity.DTO.Concrete
{
    //base yerine ıdto (dtolar kalıtım alır)
    public class CalismaDTO :IDTO
    {
        public int CalismalarimId { get; set; }
        public string CalismaBaslik { get; set; }
        public string CalismaAciklama { get; set; }
        public string CalismaGörsel { get; set; } 
    }
}
