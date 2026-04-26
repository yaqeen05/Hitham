using System.Globalization;
using System.Security.Claims;
using Hitham.Models;
using Microsoft.AspNetCore.Identity;

namespace Hitham.Data
{
    public static class SeedData
    {

        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<long>>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<UserModel>>();
            var context = serviceProvider.GetRequiredService<ApplicationDBContext>();

            string[] roleNames = ["Admin", "Student", "Teacher"];

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole<long>(roleName));
                }
            }

            string EmailAdmin = "admin@hitham.co";
            string adminPassword = "Admin123";
            var admin = await userManager.FindByEmailAsync(EmailAdmin);

            string TeacherEmail = "teacher@hitham.co";
            string TeacherPass = "Teacher123";
            var Teacher = await userManager.FindByEmailAsync(TeacherEmail);

            string UserEmail = "student@hitham.co";
            string UserPass = "Student123";
            var usre = await userManager.FindByEmailAsync(UserEmail);

            if (Teacher is null)
            {

                var TeacherAccount = new UserModel
                {
                    UserName = TeacherEmail,
                    Email = TeacherEmail,
                    EmailConfirmed = true,
                  
                    UserGroupId = 2,
                    Fullname = "Teacher Teacher",
                    Dob = DateTime.ParseExact("8/9/2004", "M/d/yyyy", CultureInfo.InvariantCulture),
                    Gender = "Male",
                    CertficateId = 1
                };


                var results = await userManager.CreateAsync(TeacherAccount, TeacherPass);
                if (results.Succeeded)
                {
                    await userManager.AddClaimAsync(TeacherAccount, new Claim("UserType", "Teacher"));

                    await userManager.AddToRoleAsync(TeacherAccount, "Teacher");
                    context.Add(new TeacherModel { TeacherId = TeacherAccount.Id, UserModel = TeacherAccount });
                    await context.SaveChangesAsync();
                }
            }

            if (usre is null)
            {
                var UserAccount = new UserModel
                {
                    UserName = UserEmail,
                    Email = UserEmail,
                    EmailConfirmed = true,

                    UserGroupId = 3,
                    Fullname = "Student 1",
                    PhoneNumber = "+972592139293",
                    Dob = DateTime.ParseExact("8/9/2004", "M/d/yyyy", CultureInfo.InvariantCulture),
                    Gender = "Male",
                    RegionId = 1,
                };
                var results = await userManager.CreateAsync(UserAccount, UserPass);
                if (results.Succeeded)
                {
                    await userManager.AddClaimAsync(UserAccount, new Claim("UserType", "Student"));

                    await userManager.AddToRoleAsync(UserAccount, "Student");
                    context.Add(new StudentModel { StudentId = UserAccount.Id, UserModel = UserAccount });
                    await context.SaveChangesAsync();
                }

            }


            if (admin is null)
            {
                var adminUser = new UserModel
                {
                    UserName = EmailAdmin,
                    Email = EmailAdmin,
                    EmailConfirmed = true,

                    UserGroupId = 1,
                    Fullname = "Admin Admin",
                    Dob = DateTime.ParseExact("8/9/2004", "M/d/yyyy", CultureInfo.InvariantCulture),
                    Gender = "Male",
                };

                var createUser = await userManager.CreateAsync(adminUser, adminPassword);

                if (createUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

        }

    }
}
