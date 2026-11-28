public sealed class ProofOfWork
{
    private readonly int _difficulty; // number of leading zeros in hex

    public ProofOfWork(int difficulty) => _difficulty = difficulty;

    public (long nonce, string hash) Mine(Block block)
    {
        var target = new string('0', _difficulty);
        long nonce = 0;
        while (true)
        {
            // mutate nonce temporarily
            var temp = new Block(block.Index, block.Timestamp, block.PreviousHash, block.Transactions);
            typeof(Block).GetProperty(nameof(Block.Nonce))!
                .SetValue(temp, nonce);
            var hash = temp.ComputeHash();
            if (hash.StartsWith(target, StringComparison.Ordinal))
                return (nonce, hash);
            nonce++;
        }
    }

    public bool Validate(Block block)
    {
        var target = new string('0', _difficulty);
        return block.Hash.StartsWith(target, StringComparison.Ordinal)
               && block.ComputeHash() == block.Hash;
    }
}