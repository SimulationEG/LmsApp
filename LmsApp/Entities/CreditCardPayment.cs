namespace LmsApp.Entities;

public class CreditCardPayment : Payment
{
    public required string CardLast4 { get; set; }

    public override decimal GetFee() => Amount * 0.02m;
}
