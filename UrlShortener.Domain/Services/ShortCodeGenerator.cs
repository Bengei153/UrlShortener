namespace UrlShortener.Domain.Services;

public static class ShortCodeGenerator
{
    // Avoids visually ambiguous characters: 0/O, 1/l/I
    private const string Alphabet = "23456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
    private static readonly Random Random = new();

    public static string Generate(int length = 6)
    {
        var chars = new char[length];
        for (var i = 0; i < length; i++)
        {
            chars[i] = Alphabet[Random.Next(Alphabet.Length)];
        }
        return new string(chars);
    }
}