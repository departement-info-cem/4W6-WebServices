using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DixCordesServeur.Models;

namespace DixCordesServeur.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<DixCordesServeurContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        await context.Database.MigrateAsync();

        User? adminUser = await userManager.FindByIdAsync("11111111-1111-1111-1111-111111111111");
        if (adminUser is null)
        {
            adminUser = new User
            {
                Id = "11111111-1111-1111-1111-111111111111",
                UserName = "admin",
                Email = "a@a.a",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "salut");
            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Impossible de créer l'utilisateur 'admin' : {errors}");
            }
        }

        User? susUser = await userManager.FindByIdAsync("11111111-1111-1111-1111-111111111112");
        if (susUser is null)
        {
            susUser = new User
            {
                Id = "11111111-1111-1111-1111-111111111112",
                UserName = "sussyfella",
                Email = "s@s.s",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(susUser, "salut");
            if (!result.Succeeded)
            {
                string errors = string.Join(", ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Impossible de créer l'utilisateur 'sussyfella' : {errors}");
            }
        }

        Channel generalChannel = await context.Channels.FirstOrDefaultAsync(channel => channel.Id == 1) ?? new Channel
        {
            Id = 1,
            Name = "général | 📢"
        };

        Channel ecoleChannel = await context.Channels.FirstOrDefaultAsync(channel => channel.Id == 2) ?? new Channel
        {
            Id = 2,
            Name = "école | 😴"
        };

        Channel nsfwChannel = await context.Channels.FirstOrDefaultAsync(channel => channel.Id == 3) ?? new Channel
        {
            Id = 3,
            Name = "nsfw | 🍑"
        };

        context.Channels.AddRange(new[] { generalChannel, ecoleChannel, nsfwChannel });


        Message m1 = await context.Messages.FirstOrDefaultAsync(message => message.Id == 1) ?? new Message
        {
            Id = 1,
            Text = "eske qqun peut me donner les réponses de l'exam svp ?",
            SentAt = new DateTime(2023, 5, 10, 20, 15, 27),
            Channel = generalChannel,
            User = susUser
        };

        Message m2 = await context.Messages.FirstOrDefaultAsync(message => message.Id == 2) ?? new Message
        {
            Id = 2,
            Text = "Tu n'auras droit qu'à un seul avertissement @sussyfella : tu n'as pas utilisé le bon salon.",
            SentAt = new DateTime(2023, 5, 10, 20, 15, 31),
            Channel = generalChannel,
            User = adminUser
        };

        Message m3 = await context.Messages.FirstOrDefaultAsync(message => message.Id == 3) ?? new Message
        {
            Id = 3,
            Text = "Comment on fait déjà pour juste permettre au proprio d'un objet de le supprimer ? (Dans l'exam)",
            SentAt = new DateTime(2023, 5, 10, 21, 41, 17),
            Channel = ecoleChannel,
            User = adminUser
        };

        Message m4 = await context.Messages.FirstOrDefaultAsync(message => message.Id == 4) ?? new Message
        {
            Id = 4,
            Text = "g pas été capable de faire ce num la non plu xd pg g eu une bonne note à l'intra",
            SentAt = new DateTime(2023, 5, 10, 21, 42, 31),
            Channel = ecoleChannel,
            User = susUser
        };

        Message m5 = await context.Messages.FirstOrDefaultAsync(message => message.Id == 5) ?? new Message
        {
            Id = 5,
            Text = "huh 👉👈",
            SentAt = new DateTime(2023, 5, 11, 18, 51, 2),
            Channel = nsfwChannel,
            User = susUser
        };
        context.Messages.AddRange(new[] { m1, m2, m3, m4, m5 });

        Reaction r1 = await context.Reactions.FirstOrDefaultAsync(reaction => reaction.Id == 1) ?? new Reaction
        {
            Id = 1,
            FileName = "11111111-1111-1111-1111-111111111111.png",
            MimeType = "image/png",
            Message = m2
        };
        r1.Users.Add(susUser);

        Reaction r2 = await context.Reactions.FirstOrDefaultAsync(reaction => reaction.Id == 2) ?? new Reaction
        {
            Id = 2,
            FileName = "11111111-1111-1111-1111-111111111112.png",
            MimeType = "image/png",
            Message = m5
        };
        r2.Users.AddRange(new[] { susUser, adminUser });

        context.Reactions.AddRange(new[] { r1, r2 });

        await context.SaveChangesAsync();
    }


    private static async Task<User> CreateUserIfMissingAsync(
        UserManager<User> userManager,
        string userId,
        string userName,
        string email,
        string password)
    {
        User? user = await userManager.FindByIdAsync(userId);
        if (user is not null) return user;

        user = new User
        {
            Id = userId,
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        IdentityResult result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            string errors = string.Join(", ", result.Errors.Select(error => error.Description));

            throw new InvalidOperationException($"Impossible de créer l'utilisateur '{userName}' : {errors}");
        }

        return user;
    }
}