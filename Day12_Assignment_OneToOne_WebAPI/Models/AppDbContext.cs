using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Day12_Assignment_OneToOne_WebAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; }
        public DbSet<Passport> Passports { get; set; }
    }
}
