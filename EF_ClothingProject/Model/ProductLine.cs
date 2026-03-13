using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Category
    {
        public Guid Id { get; set; }
        public string DescInText { get; set; }
        public string DescInHTML { get; set; }
        public string Image { get; set; }

        public virtual ICollection<Clothing> Clothings { get; set; } =
         new HashSet<Clothing>();
    }
}
