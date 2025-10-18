namespace ThieuLamHongGiaApi.Models;


public class Product
{
public ulong Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Slug { get; set; } = string.Empty;
public ulong ProductTypeId { get; set; }
public ulong? CategoryId { get; set; }
public ulong? ForShowId { get; set; }
public string? Description { get; set; }
public string? ImageUrl { get; set; }
public decimal Price { get; set; }
public string Currency { get; set; } = "VND";
public uint StockQty { get; set; }
public string Status { get; set; } = "active"; // draft|active|inactive
public string? ProductCode { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }


public ProductType? ProductType { get; set; }
public Category? Category { get; set; }
public Show? ForShow { get; set; }
}