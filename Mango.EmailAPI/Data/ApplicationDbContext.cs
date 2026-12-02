
using Mango.EmailAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Mango.EmailAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {}

        public DbSet<EmailLogger> EmailLoggers { get; set; }
    }
}
