using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.DataBase
{
    public class MyCarsDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Vehicule> Vehicules { get; set; }
        public DbSet<Intervention> Interventions { get; set; }

        public MyCarsDbContext(DbContextOptions<MyCarsDbContext> options): base(options)
        { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyCarsDbContext).Assembly);
        }
    }
}
