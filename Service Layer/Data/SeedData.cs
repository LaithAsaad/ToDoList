using Domain_Entities_Layer.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Task = Domain_Entities_Layer.Models.Task;

namespace ServiceLayer.Data
{
    public static class SeedData
    {
        public static void Initialize(ToDoListContext context)
        {
            context.Database.Migrate();

         
            if (!context.Users.Any())
            {
                var owner = new User
                {
                    FirstName = "OwnerFirst",
                    LastName = "OwnerLast",
                    Email = "owner@gmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("owner123."),
                    Role = "Owner",
                    CreatedAt = DateTime.UtcNow
                };

                var guest = new User
                {
                    FirstName = "GuestFirst",
                    LastName = "GuestLast",
                    Email = "guest@gmail.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("guest123."),
                    Role = "Guest",
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.AddRange(owner, guest);
                context.SaveChanges();
            }

          
            if (!context.Categories.Any())
            {
                var work = new Category { Name = "Work", Description = "Work-related tasks" };
                var personal = new Category { Name = "Personal", Description = "Personal tasks" };
                var misc = new Category { Name = "Misc", Description = "Other tasks" };

                context.Categories.AddRange(work, personal, misc);
                context.SaveChanges();
            }

           
            if (!context.Tasks.Any())
            {
                var owner = context.Users.First(u => u.Role == "Owner");
                var guest = context.Users.First(u => u.Role == "Guest");

                var work = context.Categories.First(c => c.Name == "Work");
                var personal = context.Categories.First(c => c.Name == "Personal");

                var task1 = new Task
                {
                    Title = "First Task - Done",
                    Description = "This task is completed",
                    Status = true,
                    Priority = "High",
                    CategoryId = work.CategoryId,
                    CreatedByUser = owner.UserId,
                    CompletedByUser = owner.UserId,
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow
                };

                var task2 = new Task
                {
                    Title = "Second Task - Not Done",
                    Description = "This task is pending",
                    Status = false,
                    Priority = "Low",
                    CategoryId = personal.CategoryId,
                    CreatedByUser = guest.UserId,
                    CompletedByUser = null,
                    CreatedAt = DateTime.UtcNow
                };

                context.Tasks.AddRange(task1, task2);
                context.SaveChanges();
            }
        }
    }
}
