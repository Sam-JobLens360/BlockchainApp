var pow = new ProofOfWork(difficulty: 4);
var chain = new Blockchain(pow);

chain.AddTransaction(new Transaction("Alice", "Bob", 10m));
chain.AddTransaction(new Transaction("Bob", "Charlie", 5m));

Console.WriteLine("Mining block 1...");
var b1 = chain.MinePending("Miner-01");
Console.WriteLine($"Block #{b1.Index} Hash: {b1.Hash[..12]}... Prev: {b1.PreviousHash[..12]}...");

chain.AddTransaction(new Transaction("Charlie", "Alice", 2m));

Console.WriteLine("Mining block 2...");
var b2 = chain.MinePending("Miner-02");
Console.WriteLine($"Block #{b2.Index} Hash: {b2.Hash[..12]}... Valid: {chain.IsValidChain()}");

Console.WriteLine($"Chain length: {chain.Chain.Count}");
foreach (var b in chain.Chain)
    Console.WriteLine($"#{b.Index} [{b.Timestamp}] {b.Hash[..12]}... <= {b.PreviousHash[..7]}...");