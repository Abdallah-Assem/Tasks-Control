using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityProject.Models
{
    public class EntityContext : DbContext
    {
        public DbSet<TaskItem> TaskItems {  get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-TJHCBO6\\SQLEXPRESS;Database=EntityProject;Trusted_Connection=True;Encrypt=False");
        }
    }
}
