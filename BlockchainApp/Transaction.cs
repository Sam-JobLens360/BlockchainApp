public sealed class Transaction
{
    public string From { get; }
    public string To { get; }
    public decimal Amount { get; }
    public string? Signature { get; } // Keep simple for now

    public Transaction(string from, string to, decimal amount, string? signature = null)
    {
        From = from;
        To = to;
        Amount = amount;
        Signature = signature;
    }
}