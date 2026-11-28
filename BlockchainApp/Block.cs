using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public sealed class Block
{
    public int Index { get; }
    public DateTimeOffset Timestamp { get; }
    public string PreviousHash { get; }
    public IReadOnlyList<Transaction> Transactions { get; }
    public long Nonce { get; private set; }
    public string Hash { get; private set; }

    public Block(int index, DateTimeOffset ts, string prevHash, IEnumerable<Transaction> txs)
    {
        Index = index;
        Timestamp = ts;
        PreviousHash = prevHash;
        Transactions = txs.ToList().AsReadOnly();
        Nonce = 0;
        Hash = ComputeHash();
    }

    /// <summary>
    /// Computes the SHA-256 hash of the block’s contents.
    /// </summary>
    public string ComputeHash()
    {
        var payload = new
        {
            Index,
            Timestamp = Timestamp.ToUnixTimeSeconds(),
            PreviousHash,
            Nonce,
            Tx = Transactions.Select(t => new { t.From, t.To, t.Amount, t.Signature })
        };

        var json = JsonSerializer.Serialize(payload);
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(json));

        return Convert.ToHexString(bytes); // uppercase hex string
    }

    /// <summary>
    /// Sets the proof-of-work result.
    /// </summary>
    public void SetProof(long nonce, string hash)
    {
        Nonce = nonce;
        Hash = hash;
    }
}