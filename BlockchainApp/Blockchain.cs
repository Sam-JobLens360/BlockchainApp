public sealed class Blockchain
{
    private readonly ProofOfWork _pow;
    private readonly List<Block> _chain = new();
    private readonly List<Transaction> _mempool = new();

    public IReadOnlyList<Block> Chain => _chain.AsReadOnly();

    public Blockchain(ProofOfWork pow)
    {
        _pow = pow;
        _chain.Add(CreateGenesis());
    }

    private Block CreateGenesis()
    {
        var genesis = new Block(0, DateTimeOffset.UtcNow, "GENESIS", Array.Empty<Transaction>());
        var (nonce, hash) = _pow.Mine(genesis);
        genesis.SetProof(nonce, hash);
        return genesis;
    }

    public void AddTransaction(Transaction tx)
    {
        // Minimal checks; in real life verify signatures, balances, replay, etc.
        if (tx.Amount <= 0) throw new ArgumentException("Amount must be positive.");
        _mempool.Add(tx);
    }

    public Block MinePending(string minerAddress)
    {
        // coinbase transaction (reward) — static for demo
        var reward = new Transaction("NETWORK", minerAddress, 1m);
        var bundle = _mempool.Prepend(reward).ToList();

        var prev = _chain[^1];
        var candidate = new Block(prev.Index + 1, DateTimeOffset.UtcNow, prev.Hash, bundle);
        var (nonce, hash) = _pow.Mine(candidate);
        candidate.SetProof(nonce, hash);

        if (!IsValidNext(candidate, prev))
            throw new InvalidOperationException("Invalid block.");

        _chain.Add(candidate);
        _mempool.Clear();
        return candidate;
    }

    public bool IsValidChain()
    {
        for (int i = 1; i < _chain.Count; i++)
        {
            if (!IsValidNext(_chain[i], _chain[i - 1])) return false;
        }
        return true;
    }

    private bool IsValidNext(Block current, Block previous)
    {
        if (current.Index != previous.Index + 1) return false;
        if (current.PreviousHash != previous.Hash) return false;
        if (!_pow.Validate(current)) return false;
        return true;
    }
}