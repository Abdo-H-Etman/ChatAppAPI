using System;
using System.Collections.Concurrent;
using API.Data;
using API.DTOs;
using API.Extensions;
using API.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace API.Hubs;

[Authorize]
public class ChatHub(UserManager<AppUser> userManager, AppDbContext context) : Hub
{
    public static readonly ConcurrentDictionary<string, OnlineUserDto> OnlineUsers = new();

    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var receiverId = httpContext?.Request.Query["receiverId"].ToString();
        var userName = Context.User?.Identity?.Name;
        var currentUser = await userManager.FindByNameAsync(userName!);
        var connectionId = Context.ConnectionId;

        if (OnlineUsers.ContainsKey(userName!))
        {
            OnlineUsers[userName!]!.ConectionId = connectionId;
        }
        else
        {
            var user = new OnlineUserDto
            {
                ConectionId = connectionId,
                UserName = userName,
                FullName = currentUser!.FullName,
                ProfileImageUrl = currentUser!.ProfileImageUrl,
            };

            OnlineUsers.TryAdd(userName!, user);

            await Clients.AllExcept(connectionId).SendAsync("Notify", currentUser);
        }

        if(!string.IsNullOrEmpty(receiverId))
        {
            await LoadMessages(receiverId);
        }
        await Clients.All.SendAsync("OnlineUsers", await GetAllUsers());
    }

    public async Task LoadMessages(string recipientId, int pageNumber = 1)
    {
        int pageSize = 10;
        var userName = Context.User!.Identity!.Name;
        var currentUser = await userManager.FindByNameAsync(userName!);

        if (currentUser is null) return;

        List<MessageResponseDto> messages = await context.Messages
            .Where(m => (m.ReceiverId == currentUser.Id && m.SenderId == recipientId) ||
                        (m.ReceiverId == recipientId && m.SenderId == currentUser.Id))
            .OrderByDescending(m => m.SentAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .OrderBy(m => m.SentAt)
            .Select(m => new MessageResponseDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                SentAt = m.SentAt
            }).ToListAsync();

        foreach (var msg in messages)
        {
            var message = await context.Messages.FindAsync(msg.Id);
            if (message != null && message.ReceiverId == currentUser.Id)
            {
                message.IsRead = true;
                await context.SaveChangesAsync();
            }
        }
        
        await Clients.User(currentUser.Id).SendAsync("ReceiveMessageList", messages);
    }

    public async Task SendMessage(MessageRequestDto message)
    {
        var senderId = Context.User!.Identity!.Name;
        var recipientId = message.ReceiverId;

        var newMsg = new Message
        {
            Sender = await userManager.FindByNameAsync(senderId!),
            Receiver = await userManager.FindByNameAsync(recipientId!),
            Content = message.Content,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        context.Messages.Add(newMsg);
        await context.SaveChangesAsync();

        await Clients.User(recipientId!).SendAsync("NewMessage", newMsg);
    }

    public async Task NotifyTyping(string recipientUserName)
    {
        var senderUserName = Context.User!.Identity!.Name;
        if (senderUserName is null) return;

        var connectionId = OnlineUsers.Values.FirstOrDefault(u => u.UserName == recipientUserName)?.ConectionId;
        if (connectionId is not null)
        {
            await Clients.Client(connectionId).SendAsync("UserTyping", senderUserName);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userName = Context.User!.Identity!.Name;
        OnlineUsers.TryRemove(userName!, out _);
        await Clients.All.SendAsync("OnlineUsers",await GetAllUsers());
    }
    private async Task<IEnumerable<OnlineUserDto>> GetAllUsers()
    {
        var userName = Context.User!.GetUserName();

        var onlineUsersSet = new HashSet<string>(OnlineUsers.Keys);
        var users = await userManager.Users.Select(u => new OnlineUserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            FullName = u.FullName,
            ProfileImageUrl = u.ProfileImageUrl,
            IsOnline = onlineUsersSet.Contains(u.UserName!),
            UnReadCount = context.Messages.Count(m => m.SenderId == u.Id && m.ReceiverId == userName && !m.IsRead)
        }).OrderByDescending(u => u.IsOnline).ToListAsync();

        return users;
    }
}
