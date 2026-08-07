using DeepSearch.Console.Interfaces;
using UglyToad.PdfPig;

namespace DeepSearch.Console.Parsers;

public class PdfParser : IFileParser
{
    public bool CanParse(string extension) => extension == ".pdf";

    public Task<bool> ContainsWordAsync(string filePath, string word)
    {
        return Task.Run(() =>
        {
            using var document = PdfDocument.Open(filePath);
            foreach (var page in document.GetPages())
            {
                if (page.Text.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        });
    }
}