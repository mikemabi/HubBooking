using HubBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;


namespace HubBooking.Infrastructure.Data
{
    public class MyDBContext : IdentityDbContext<User>
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var hasher = new PasswordHasher<User>();

            // Create Admin role
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = "2c5e174e-3b0e-446f-86af-483d56fd7210",
                Name = "Admin",
                NormalizedName = "ADMIN"
            });

            // Create an Admin user
            builder.Entity<User>().HasData(new User
            {
                Id = "8e445865-a24d-4543-a6c6-9443d048cdb9",
                UserName = "HubAdmin",
                NormalizedUserName = "HUBADMIN",
                Email = "admin@hubbooking.com",
                NormalizedEmail = "ADMIN@HUBBOOKING.COM",
                EmailConfirmed = true,
                PasswordHash = hasher.HashPassword(null, "Pa$$w0rd"),
                SecurityStamp = string.Empty,
                FirstName = "AdminFirstName",
                LastName = "AdminLastName"
            });

            // Assign the Admin role to the created user
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7210", // Admin Role
                UserId = "8e445865-a24d-4543-a6c6-9443d048cdb9" // Admin User
            });
        }
    }
}
