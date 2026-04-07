namespace CardService.Domain.Entities;

public class CardIssuer
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = default!;
    public int CardLength { get; private set; }
    public string BinPrefixes { get; private set; } = default!;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private CardIssuer() { }

    public static CardIssuer Create(string name, int cardLength, string binPrefixes)
    {
        return new CardIssuer
        {
            Name = name,
            CardLength = cardLength,
            BinPrefixes = binPrefixes
        };
    }

    public bool MatchesBin(string cardNumber)
    {
        var prefixes = BinPrefixes.Split(',');
        return prefixes.Any(p => cardNumber.StartsWith(p.Trim()));
    }
}