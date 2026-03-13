using EF_ClothingProject.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ClothingProject.Data.Configration
{
    public class EmployeeConfigrations: IEntityTypeConfiguration<Employee>
    {
        void IEntityTypeConfiguration<Employee>.Configure(EntityTypeBuilder<Employee> builder)
        {
            builder
              .HasOne(e=>e.ReportsTo)
              .WithMany(e=>e.Employeies)
              .HasForeignKey(e => e.ReportsToId )
              .OnDelete(DeleteBehavior.NoAction);
            builder.HasKey(e => e.Id );  
        }

    }
}
