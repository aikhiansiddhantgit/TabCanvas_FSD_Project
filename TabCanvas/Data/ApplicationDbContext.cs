using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TabCanvas.Model;

namespace TabCanvas.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Bill> Bills { get; set; }
        public DbSet<LineItem> lineItems { get; set; }

        public DbSet<ParticipantAllocation> ParticipantAllocations { get; set; }
        public DbSet<NudgeLog> NudgeLogs { get; set; }

        public DbSet<Friend> Friends { get; set; } = null!;
    }
}
