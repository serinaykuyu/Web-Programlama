using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebProjesi.Models;

namespace WebProjesi.Data
{
    public class DBContext : IdentityDbContext<Kullanici>
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }
        public DbSet<Klinik> Klinikler { get; set; }
    }
}
