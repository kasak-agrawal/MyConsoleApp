using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyConsoleApp.Models
{
    public class Medicines
    {
        public string ID { get; set; } = Guid.NewGuid().ToString();
        public string MedicineName { get; set; }
        public string Notes { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }

    }
}
