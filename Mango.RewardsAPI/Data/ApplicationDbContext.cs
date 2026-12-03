
using Mango.RewardsAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Mango.RewardsAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {}

        public DbSet<Rewards> Rewards { get; set; }

    }
}
