using Microsoft.EntityFrameworkCore;
using FinanceAPI.Domain.Model;

namespace FinanceAPI.Infra.DataContext
{
    public class ConnectionContext : DbContext
    {
        public ConnectionContext(DbContextOptions<ConnectionContext> Options) : base(Options)
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
    }
}
