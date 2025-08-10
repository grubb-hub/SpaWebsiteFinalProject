using Microsoft.EntityFrameworkCore;
using WebSpa.Models;

namespace WebSpa.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new WebSpaContext(
            serviceProvider.GetRequiredService<
            DbContextOptions<WebSpaContext>>());
            if (context == null || context.Service == null)
            {
                throw new NullReferenceException(
                "Null WebSpaContext or Service DbSet");
            }

            if (context.Service.Any())
            {
                return;
            }

            context.Service.AddRange(
            new Service
            {
                Name = "Haircut",
                Description = "A stylish haircut to refresh your look.",
                Price = 25.00m
            },
            new Service
            {
                Name = "Manicure",
                Description = "A relaxing manicure to pamper your hands.",
                Price = 15.00m
            },
            new Service
            {
                Name = "Pedicure",
                Description = "A soothing pedicure to rejuvenate your feet.",
                Price = 20.00m
            },
            new Service
            {
                Name = "Facial",
                Description = "A rejuvenating facial treatment for glowing skin.",
                Price = 30.00m
            },
            new Service
            {
                Name = "Massage",
                Description = "A relaxing massage to relieve stress and tension.",
                Price = 50.00m
            });
            context.SaveChanges();
        }
    }
}
