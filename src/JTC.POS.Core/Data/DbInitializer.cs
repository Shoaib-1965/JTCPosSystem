using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Data;

public static class DbInitializer
{
    public static void Initialize(JtcPosDbContext context)
    {
        context.Database.EnsureCreated();

        // Seed Roles
        if (!context.Roles.Any())
        {
            var roles = new List<Role>
            {
                new Role { RoleName = "Admin", Description = "Full system access", Permissions = "All", CreatedAt = DateTime.Now },
                new Role { RoleName = "Manager", Description = "Manage sales and inventory", Permissions = "Manage", CreatedAt = DateTime.Now },
                new Role { RoleName = "Cashier", Description = "Process sales only", Permissions = "Sales", CreatedAt = DateTime.Now }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }

        // Seed Users
        if (!context.Users.Any())
        {
            var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "Admin");
            
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "System Administrator",
                Email = "admin@jtcpos.com",
                RoleId = adminRole?.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(adminUser);
            context.SaveChanges();
        }
    }
}
