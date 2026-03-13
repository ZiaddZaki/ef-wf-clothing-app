using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Model
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Extension { get; set; }
        public string Email { get; set; }
        public string JobTitle { get; set; }
        
        public virtual ICollection<Customer> Customers { get; set; }=
            new HashSet<Customer>();

        public Office Office { get; set; }
        public Guid OfficeId { get; set; }
        public Employee ReportsTo { get; set; }
        public Guid? ReportsToId { get; set; }
        public virtual ICollection<Employee> Employeies { get; set; } =
            new HashSet<Employee>();

    }
}

