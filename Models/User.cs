namespace ThieuLamHongGiaApi.Models;


public class User
{
public ulong Id { get; set; }
public string FullName { get; set; } = string.Empty;
public string Email { get; set; } = string.Empty;
public string? Phone { get; set; }
public string PasswordHash { get; set; } = string.Empty;
public string PasswordAlgo { get; set; } = "bcrypt";
public string Role { get; set; } = "member"; // member|admin
public string Status { get; set; } = "active"; // active|disabled
public DateTime? LastLoginAt { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }
}