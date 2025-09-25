using Btt5.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Btt5.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
