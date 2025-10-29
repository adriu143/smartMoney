using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartMoney.Models
{
    public class Presupuesto
    {
        public int Id { get; set; }
        public int Mes { get; set; }
        public int Año { get; set; }
        public decimal Monto { get; set; }
    }
}
