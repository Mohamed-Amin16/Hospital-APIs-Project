using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public static class ContextSeed
    {
        public static async Task SeedAdminUserAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
        {
            string adminRole = "Admin";
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            var adminUsers = await userManager.GetUsersInRoleAsync(adminRole);

            if (!adminUsers.Any())
            {
                var defaultAdminUser = new User
                {
                    UserName = "admin@hospital.com",
                    Email = "admin@hospital.com",
                    FullName = "System Administrator",
                    PhoneNumber = "01007248916", 
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    
                };
                var result = await userManager.CreateAsync(defaultAdminUser, "Admin@123321");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(defaultAdminUser, adminRole);

                    var employeeExists = await context.Employees.AnyAsync(e => e.UserId == defaultAdminUser.Id);
                    if (!employeeExists)
                    {
                        var adminEmployee = new Employee
                        {
                            UserId = defaultAdminUser.Id,
                            IsActive = true
                        };
                        await context.Employees.AddAsync(adminEmployee);
                        await context.SaveChangesAsync();
                    }
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception($"Admin Seeding Failed! Identity Errors: {errors}");
                }

            }
        }
    }
}