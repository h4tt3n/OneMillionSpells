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

        private readonly string _connectionString;

        private static AppDbContext s_instance;

        //public AppDbContext(string connectionString)
        //{
        //    _connectionString = connectionString;
        //}

        //public AppDbContext(DbContextOptions<AppDbContext> options)
        //    : base(options)
        //{
        //}

        public static AppDbContext Instance
        {
            get
            {
                return s_instance ??= new AppDbContext();
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(_connectionString,
            //    providerOptions => { providerOptions.EnableRetryOnFailure(); });

            optionsBuilder.UseSqlServer(@"Server=msn-e15\mssqlserver01;Database=OneMillionSpells;Trusted_Connection=True;MultipleActiveResultSets=true;",
        providerOptions => { providerOptions.EnableRetryOnFailure(); });

            // @"Server=msn-e15\mssqlserver01;Database=OneMillionSpells;Trusted_Connection=True;MultipleActiveResultSets=true;",
        }
    }
}
