using Microsoft.EntityFrameworkCore;
using ShibeevaBlazor.Models;

namespace ShibeevaBlazor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
    }
}
