namespace ThieuLamHongGiaApi.Models;


public class Payment
{
public ulong Id { get; set; }
public ulong BookingId { get; set; }
public string Provider { get; set; } = "momo"; // momo|vnpay|stripe|tingee|cash
public string? Method { get; set; }
public decimal Amount { get; set; }
public string Currency { get; set; } = "VND";
public string Status { get; set; } = "initiated"; // initiated|success|failed|refunded
public string? TxnRef { get; set; }
public string? ProviderTxnId { get; set; }
public string? ProviderPayload { get; set; } // JSON string
public DateTime? PaidAt { get; set; }
public DateTime CreatedAt { get; set; }
public DateTime UpdatedAt { get; set; }


public Booking? Booking { get; set; }
}