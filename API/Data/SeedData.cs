using API.Models;
using Microsoft.AspNetCore.Identity;

namespace API.Data;

public class SeedData
{
    public static async Task SeedUsers(UserManager<AppUser> userManager)
    {
        if (userManager.Users.Any()) return;

        var users = new List<AppUser>
        {
            new() {
                Id = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d",
                UserName = "john_doe",
                Email = "john@example.com",
                FullName = "John Doe",
                ProfileImageUrl = "https://randomuser.me/api/portraits/men/60.jpg",
                EmailConfirmed = true
            },
            new()
            {
                Id = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e",
                UserName = "jane_smith",
                Email = "jane@example.com",
                FullName = "Jane Smith",
                ProfileImageUrl = "https://randomuser.me/api/portraits/women/55.jpg",
                EmailConfirmed = true
            },
            new()
            {
                Id = "43df7042-d394-48e8-84e5-86028d84fe9c",
                UserName = "ahmed_mohamed",
                Email = "Ahmed@example.com",
                FullName = "Ahmed Mohamed",
                ProfileImageUrl = "https://randomuser.me/api/portraits/men/57.jpg",
                EmailConfirmed = true
            },
            new()
            {
                Id = "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f",
                UserName = "bob_wilson",
                Email = "bob@example.com",
                FullName = "Bob Wilson",
                ProfileImageUrl = "https://randomuser.me/api/portraits/men/50.jpg",
                EmailConfirmed = true
            }
        };

        foreach (var user in users)
        {
            await userManager.CreateAsync(user, "Pass123$");
        }
    }

    public static async Task SeedMessages(AppDbContext context)
    {
        if (context.Messages.Any()) return;

        var messages = new List<Message>
        {
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                ReceiverId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-48),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                ReceiverId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                Content = "Are you free this weekend?",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                Content = "Hi John! I'm doing great, thanks for asking!",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                Content = "Yes, I should be available!",
                SentAt = DateTime.UtcNow.AddHours(-46),
                IsRead = true
            },
            new()
            {
                SenderId = "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", // Bob
                ReceiverId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                Content = "John, do you have time for a quick chat?",
                SentAt = DateTime.UtcNow.AddHours(-24),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d", // John
                ReceiverId = "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", // Bob
                Content = "Sure Bob, what's up?",
                SentAt = DateTime.UtcNow.AddHours(-23),
                IsRead = false
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                ReceiverId = "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", // Bob
                Content = "Hello Bob! Are we still on for the meeting tomorrow?",
                SentAt = DateTime.UtcNow.AddHours(-12),
                IsRead = false
            },
            new()
            {
                SenderId = "3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f", // Bob
                ReceiverId = "2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e", // Jane
                Content = "Absolutely! See you at 2 PM.",
                SentAt = DateTime.UtcNow.AddHours(-11),
                IsRead = false
            }
        };

        await context.Messages.AddRangeAsync(messages);
        await context.SaveChangesAsync();
    }
}