using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YatirimBankasi.Domain.Entities
{
    public class IslemTuru
    {
        public int Id { get; set; }
        public string Kod { get; set; }//yatırma çekme havale faiz işlemleri için
        public string Ad {  get; set; }
        public int Yon { get; set; }//hesaba girişmi yoksa çıkışmı olduğunu saptamak için +1veya -1 olucak şekilde
    }
}
