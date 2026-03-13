using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Clothing
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Size { get; set; }
        public string Brand { get; set; }
        public string Description { get; set; }
        public int QtyInStock { get; set; }
        public decimal BuyPrice { get; set; }
        public string SellingPrice { get; set; }


        public virtual ICollection<Order_Product> Order_Products { get; set; } =new HashSet<Order_Product>();

        public Category Category { get; set; }
        public Guid CategoryId { get; set; }

    }
}
