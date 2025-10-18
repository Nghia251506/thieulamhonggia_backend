namespace ThieuLamHongGiaApi.Models;


public class Category
{
public ulong Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Slug { get; set; } = string.Empty;
public string? Description { get; set; }
public ulong? ParentId { get; set; }
public string Scope { get; set; } = "general"; // general|show|product
public bool IsActive { get; set; } = true;
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }


public Category? Parent { get; set; }
public List<Category> Children { get; set; } = [];
}