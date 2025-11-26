using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Carbon.API.Domain.Common.Constants;
using Carbon.API.Domain.Entities;

namespace Carbon.API.Infrastructure.Data
{
    public class CarbonAuthDbContext : IdentityDbContext<AppUser>
    {
        public CarbonAuthDbContext(DbContextOptions<CarbonAuthDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            SeedRoles(builder);
        }

        private static void SeedRoles(ModelBuilder builder)
        {
            var roles = new List<IdentityRole>
            {
                CreateRole(RoleConstants.AdminRoleId, RoleConstants.AdminRoleName),
                CreateRole(RoleConstants.UserRoleId, RoleConstants.UserRoleName)
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }

        private static IdentityRole CreateRole(string id, string name)
        {
            return new IdentityRole
            {
                Id = id,
                ConcurrencyStamp = id,
                Name = name,
                NormalizedName = name.ToUpper()
            };
        }
    }
}
