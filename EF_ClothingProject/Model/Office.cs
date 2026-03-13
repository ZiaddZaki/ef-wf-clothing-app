using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Office
    {
        public Guid Id { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public int PostalCode { get; set; }
        public string Territory { get; set; }


        public virtual ICollection<Employee> Employeies { get; set; } =
         new HashSet<Employee>();
    }
}
