using NHunspell;
using System.Text.RegularExpressions;

namespace pharmacy.Services;

public class UkrainianTextNormalizer : IDisposable
{
    private static readonly Regex NonLetterRegex = new(@"[^\p{L}\p{Nd}\s]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex SpaceRegex = new(@"\s+", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private readonly Hunspell? _hunspell;

    public UkrainianTextNormalizer(IWebHostEnvironment environment)
    {
        var affPath = Path.Combine(environment.ContentRootPath, "Dictionaries", "uk_UA.aff");
        var dicPath = Path.Combine(environment.ContentRootPath, "Dictionaries", "uk_UA.dic");

        if (File.Exists(affPath) && File.Exists(dicPath))
        {
            try
            {
                _hunspell = new Hunspell(affPath, dicPath);
            }
            catch
            {
                _hunspell = null;
            }
        }
    }

    public IReadOnlyList<string> Tokenize(string? text)
    {
        var value = (text ?? string.Empty).ToLowerInvariant();
        value = NonLetterRegex.Replace(value, " ");
        value = SpaceRegex.Replace(value, " ").Trim();

        if (value.Length == 0)
        {
            return [];
        }

        return value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeToken)
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public string Normalize(string? text) => string.Join(' ', Tokenize(text));

    private string NormalizeToken(string token)
    {
        var normalized = token.Trim().ToLowerInvariant();
        if (normalized.Length == 0)
        {
            return string.Empty;
        }

        if (_hunspell is not null)
        {
            try
            {
                var stems = _hunspell.Stem(normalized);
                if (stems.Count > 0)
                {
                    return stems[0].Trim().ToLowerInvariant();
                }

                if (_hunspell.Spell(normalized))
                {
                    return normalized;
                }
            }
            catch
            {
                // Fallback below.
            }
        }

        return FallbackStem(normalized);
    }

    private static string FallbackStem(string token)
    {
        if (token.Length <= 3)
        {
            return token;
        }

        string[] endings =
        [
            "ами", "ями", "ими", "ого", "ому", "ього", "ій", "ий", "их", "ах", "ою", "ею", "ам", "ям", "ом", "ем", "ів", "їв", "ей", "і", "и", "а", "у", "ю", "о", "є"
        ];

        foreach (var ending in endings.OrderByDescending(x => x.Length))
        {
            if (token.Length > ending.Length + 2 && token.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
            {
                return token[..^ending.Length];
            }
        }

        return token;
    }

    public void Dispose()
    {
        _hunspell?.Dispose();
    }
}
