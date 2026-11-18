using Microsoft.AspNetCore.Identity;

namespace TabCanvas.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public int TrustScore { get; set; } = 100;
        public int RepaymentStreak { get; set; } = 0;
    }

}
