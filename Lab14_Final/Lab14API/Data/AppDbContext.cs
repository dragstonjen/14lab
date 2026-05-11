using Microsoft.EntityFrameworkCore;
using Lab14API.Models;

namespace Lab14API.Data {
    public class AppDbContext : DbContext {
        public DbSet<Server> Servers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder opt) =>
            opt.UseSqlServer("Server=.\\SQLEXPRESS;Database=Lab14DB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}