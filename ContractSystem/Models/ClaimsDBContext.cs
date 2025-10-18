using Microsoft.EntityFrameworkCore;

namespace ContractSystem.Models
{
    public class ClaimsDBContext  : DbContext
    {
        public DbSet<Claims> Claims { get; set; }

        public ClaimsDBContext(DbContextOptions<ClaimsDBContext> options)
            :base(options)
        {
            
        }
    }
}
