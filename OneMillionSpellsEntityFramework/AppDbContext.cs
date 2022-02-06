using Microsoft.EntityFrameworkCore;
using OneMillionSpellsEntityFramework.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneMillionSpellsEntityFramework
{
    public class AppDbContext : DbContext
    {
        public DbSet<Spell> Spells { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(
                    @"Server=msn-e15\mssqlserver01;Database=OneMillionSpells;Trusted_Connection=True;MultipleActiveResultSets=true;",
                    providerOptions => { providerOptions.EnableRetryOnFailure(); });
        }
    }
}
