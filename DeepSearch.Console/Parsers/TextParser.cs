using System.Text.RegularExpressions;
using DeepSearch.Console.Interfaces;

namespace DeepSearch.Console.Parsers;

public class TextParser : IFileParser
{
    private readonly string[] _supportedExtensions = { ".txt", ".md", ".csv", ".rtf" };

    public bool CanParse(string extension) => _supportedExtensions.Contains(extension);

    public async Task<bool> ContainsWordAsync(string filePath, string word)
    {
        var isRtf = Path.GetExtension(filePath).Equals(".rtf", StringComparison.OrdinalIgnoreCase);

        // Legge riga per riga in modo asincrono per non saturare la RAM con file enormi
        await foreach (var line in File.ReadLinesAsync(filePath))
        {
            var textToSearch = line;
            
            if (isRtf)
            {
                // Pulizia basilare dei tag RTF
                textToSearch = Regex.Replace(line, @"\\[a-zA-Z]+\d* ?|[{}]", "");
            }

            if (textToSearch.Contains(word, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}