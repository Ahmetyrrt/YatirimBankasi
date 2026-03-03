using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class Rol
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public ICollection<KullaniciRol> KullaniciRoller { get; set; }

        public Rol()
        {
            KullaniciRoller = new List<KullaniciRol>();
        }
    }
}
