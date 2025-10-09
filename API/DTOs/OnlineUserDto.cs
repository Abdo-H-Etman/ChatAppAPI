using System;

namespace API.DTOs;

public class OnlineUserDto
{
    public string? Id { get; set; }
    public string? ConectionId { get; set; }
    public string? UserName { get; set; }
    public string? FullName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsOnline { get; set; }
    public int UnReadCount { get; set; }
}
