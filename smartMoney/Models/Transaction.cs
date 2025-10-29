using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartMoney.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string? Categoria { get; set; }
        public string? Nota { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsGasto { get; set; }

    }
}
