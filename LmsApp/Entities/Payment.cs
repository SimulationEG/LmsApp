namespace LmsApp.Entities;

// Inheritance classes only. Not in the model yet: no TPH, TPT, or TPC.
public abstract class Payment
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "USD";

    public abstract decimal GetFee();
}
