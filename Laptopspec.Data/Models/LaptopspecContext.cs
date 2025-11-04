using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Laptopspec.Data.Models
{
    public class LaptopspecContext:DbContext
    {
        public LaptopspecContext(DbContextOptions<LaptopspecContext> options):base(options)
        {

        }
        public DbSet<LaptopDetail> LaptopDetail { get; set; }
    }
}
