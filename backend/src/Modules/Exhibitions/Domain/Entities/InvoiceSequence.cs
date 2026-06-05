namespace ExhibitionPlatform.Modules.Exhibitions.Domain.Entities;

public class InvoiceSequence
{
    public string FinancialYear { get; set; } = null!;  // "2026-27"
    public string SequenceName { get; set; } = null!;   // "invoice_seq_2026_27"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
