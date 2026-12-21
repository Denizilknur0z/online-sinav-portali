using System.Security.Claims;
using ExamPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExamPortal.Data
{
    // Adds the user's full name to the cookie as a claim at sign-in (shown in the menu)
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        public AppClaimsPrincipalFactory(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> options) : base(userManager, roleManager, options) { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? user.UserName));
            return identity;
        }
    }
}
