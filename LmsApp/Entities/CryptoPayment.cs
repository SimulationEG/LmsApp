namespace LmsApp.Entities;

public class CryptoPayment : Payment
{
    public required string WalletAddress { get; set; }

    public override decimal GetFee() => Amount * 0.01m;
}
