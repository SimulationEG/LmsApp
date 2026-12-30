namespace LmsApp.Entities;

public class BankTransferPayment : Payment
{
    public required string BankName { get; set; }

    public override decimal GetFee() => 10;
}
