using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace UserApp
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users { get; set; } = null!;


        // Без DI: настраиваем провайдер прямо здесь
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // БД в файле проекта (SQLite)
            optionsBuilder.UseSqlite("Data Source=itproger.db");
        }
    }
}

