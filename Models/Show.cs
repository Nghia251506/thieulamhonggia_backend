namespace ThieuLamHongGiaApi.Models;


public class Show
{
public ulong Id { get; set; }
public string Title { get; set; } = string.Empty;
public string Slug { get; set; } = string.Empty;
public ulong ShowTypeId { get; set; }
public ulong? CategoryId { get; set; }
public string? Description { get; set; }
public string? CoverImageUrl { get; set; }
public string? VenueName { get; set; }
public string? AddressLine { get; set; }
public string? City { get; set; }
public uint? Capacity { get; set; }
public DateTime StartTime { get; set; }
public DateTime? EndTime { get; set; }
public decimal BasePrice { get; set; }
public string Currency { get; set; } = "VND";
public string Status { get; set; } = "draft"; // draft|published|cancelled|completed
public ulong? CreatedBy { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }


public ShowType? ShowType { get; set; }
public Category? Category { get; set; }
public User? CreatedByUser { get; set; }
}