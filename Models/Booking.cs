namespace ThieuLamHongGiaApi.Models;


public class Booking
{
public ulong Id { get; set; }
public ulong UserId { get; set; }
public ulong ShowId { get; set; }
public uint Quantity { get; set; }
public decimal UnitPrice { get; set; }
public decimal TotalAmount { get; set; } // computed (stored)
public string Currency { get; set; } = "VND";
public string Status { get; set; } = "pending"; // pending|paid|cancelled|refunded
public string? SeatNumbers { get; set; }
public string? Notes { get; set; }
public string? QrUrl { get; set; }
public string? BookingCode { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }


public User? User { get; set; }
public Show? Show { get; set; }
}