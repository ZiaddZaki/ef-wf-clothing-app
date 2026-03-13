using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Order_Product
    {
        public Guid Id { get; set; }
       
        public int Qty { get; set; }
        public decimal PriceEach { get; set; }

        public Order Order { get; set; }
        public Guid OrderId { get; set; }

        public Clothing Clothing { get; set; }
        public Guid ClothingId { get; set; }

    }
}
