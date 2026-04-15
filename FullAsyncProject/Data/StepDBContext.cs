using FullAsyncProject.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullAsyncProject.Data
{
    public class StepDBContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
               .UseSqlServer("Data Source=(localdb)\\ProjectModels;Initial Catalog=StepDB7;Integrated Security=True;Trust Server Certificate=False;");
        }
    }
}
 