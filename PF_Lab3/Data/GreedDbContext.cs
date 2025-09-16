using Microsoft.EntityFrameworkCore;
using PF_Lab3.Models;

namespace PF_Lab3.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options) : base(options) { }

        public DbSet<Card> Cards { get; set; }
    }
}