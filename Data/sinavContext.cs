using Microsoft.EntityFrameworkCore;
using sinav_pazar.Models;
namespace sinav_pazar.Data
    
{
    public class sinavContext : DbContext
    {
        public sinavContext(DbContextOptions<sinavContext> options)
            : base(options)
        {
        }
        public DbSet<Kullanici> Kullanici { get; set; } = default!;
    }
}
