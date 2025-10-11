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
                Id = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p",
                UserName = "john_doe",
                Email = "john@example.com",
                FullName = "John Doe",
                ProfileImageUrl = "https://randomuser.me/api/portraits/men/60.jpg",
                EmailConfirmed = true
            },
            new()
            {
                Id = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q",
                UserName = "jane_smith",
                Email = "jane@example.com",
                FullName = "Jane Smith",
                ProfileImageUrl = "https://randomuser.me/api/portraits/men/55.jpg",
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
                Id = "3c4d5e6f-7g8h-9i0j-1k2l-3m4n5o6p7q8r",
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
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-48),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-48),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-48),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-48),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                Content = "Hi John! I'm doing great, thanks for asking!",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                Content = "Hi John! I'm doing great, thanks for asking!",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                Content = "Hi John! I'm doing great, thanks for asking!",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                ReceiverId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                Content = "Hi John! I'm doing great, thanks for asking!",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                Content = "Hey Jane! How are you?",
                SentAt = DateTime.UtcNow.AddHours(-47),
                IsRead = true
            },
            new()
            {
                SenderId = "3c4d5e6f-7g8h-9i0j-1k2l-3m4n5o6p7q8r", // Bob
                ReceiverId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                Content = "John, do you have time for a quick chat?",
                SentAt = DateTime.UtcNow.AddHours(-24),
                IsRead = true
            },
            new()
            {
                SenderId = "1a2b3c4d-5e6f-7g8h-9i0j-1k2l3m4n5o6p", // John
                ReceiverId = "3c4d5e6f-7g8h-9i0j-1k2l-3m4n5o6p7q8r", // Bob
                Content = "Sure Bob, what's up?",
                SentAt = DateTime.UtcNow.AddHours(-23),
                IsRead = false
            },
            new()
            {
                SenderId = "2b3c4d5e-6f7g-8h9i-0j1k-2l3m4n5o6p7q", // Jane
                ReceiverId = "3c4d5e6f-7g8h-9i0j-1k2l-3m4n5o6p7q8r", // Bob
                Content = "Hello Bob! Are we still on for the meeting tomorrow?",
                SentAt = DateTime.UtcNow.AddHours(-12),
                IsRead = false
            }
        };

        await context.Messages.AddRangeAsync(messages);
        await context.SaveChangesAsync();
    }
}