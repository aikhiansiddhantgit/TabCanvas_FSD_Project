using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TabCanvas.Model;

namespace TabCanvas.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Bill> Bills { get; set; }
        public DbSet<LineItem> lineItems { get; set; }
    }
}
