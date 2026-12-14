using Microsoft.EntityFrameworkCore;
using wkd_adventure.Data;

namespace wkd_adventure.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new wkd_adventureContext(
            serviceProvider.GetRequiredService<DbContextOptions<wkd_adventureContext>>());

        SeedAdventureTypes(context);
        SeedAdmins(context);
    }

    private static void SeedAdventureTypes(wkd_adventureContext context)
    {
        var defaultTypes = new[]
        {
        new AdventureType
        {
            Name = "Risky Rollercoaster",
            Description = "Our Most popular attraction, this has a special Halloween theme. Guaranteed to scare you !!",
            Price = 45.00m
        },
        new AdventureType
        {
            Name = "Zipline",
            Description = "Fly high above the haunted forest on a breathtaking zipline adventure.",
            Price = 30.00m
        },
        new AdventureType
        {
            Name = "Kayaking",
            Description = "Navigate spooky water routes and avoid the Ghost ship.",
            Price = 25.00m
        },
        new AdventureType
        {
            Name = "Orienteering",
            Description = "Test your navigation skills as you explore trails and checkpoints throughout the park.",
            Price = 15.00m
        },
        new AdventureType
        {
            Name = "Haunted Hill Walking",
            Description = "Haunted Hillwalking in a spooky forest to Dracula's castle.",
            Price = 20.00m
        },
        new AdventureType
        {
            Name = "Rock Climbing",
            Description = "Challenge yourself on climbing walls suitable for beginners and experienced climbers.",
            Price = 35.00m
        },
        new AdventureType
        {
            Name = "Sea Swimming",
            Description = "Enjoy supervised open-water swimming in a safe and exciting environment.",
            Price = 18.00m
        },
        new AdventureType
        {
            Name = "Archery",
            Description = "You get to shoot at Ghosts!!.",
            Price = 22.00m
        },
        new AdventureType
        {
            Name = "Mountain Biking",
            Description = "Ride challenging trails and experience the excitement of off-road cycling.",
            Price = 40.00m
        }
    };

        var existingNames = context.AdventureType
            .Select(a => a.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missing = defaultTypes
            .Where(a => !existingNames.Contains(a.Name))
            .ToList();

        if (!missing.Any())
        {
            return;
        }

        context.AdventureType.AddRange(missing);
        context.SaveChanges();
    }

    private static void SeedAdmins(wkd_adventureContext context)
    {
        Admins[] defaultAdmins =
        [
            new() { Name = "Wednesday", AccountName = "michaelmgriffin82@gmail.com" },
            new() { Name = "Pugsley", AccountName = "l00213529@atu.ie" }
        ];

        var existingAccounts = context.Admins
            .Select(a => a.AccountName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missing = defaultAdmins
            .Where(a => !existingAccounts.Contains(a.AccountName))
            .Select(a => new Admins
            {
                Name = a.Name.Trim(),
                AccountName = a.AccountName.Trim().ToLowerInvariant()
            })
            .ToList();

        if (missing.Count == 0)
        {
            return;
        }

        context.Admins.AddRange(missing);
        context.SaveChanges();
    }
}
