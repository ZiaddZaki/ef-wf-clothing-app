using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int? PostalCode { get; set; }
        public string Country { get; set; }
        public decimal? CreditLimit { get; set; }


        public Employee Employee { get; set; }
        public Guid? EmployeeId { get; set; }

        public virtual ICollection< Order> Orders { get; set; } =new HashSet<Order>();

        public virtual ICollection<Payment >Payments { get; set; } = new HashSet<Payment>();
    }
}
