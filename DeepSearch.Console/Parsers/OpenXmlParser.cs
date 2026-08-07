using DeepSearch.Console.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace DeepSearch.Console.Parsers;

public class OpenXmlParser : IFileParser
{
    public bool CanParse(string extension) => extension is ".docx" or ".xlsx";

    public Task<bool> ContainsWordAsync(string filePath, string word)
    {
        return Task.Run(() =>
        {
            var extension = Path.GetExtension(filePath).ToLower();

            switch (extension)
            {
                case ".docx":
                {
                    using var wordDoc = WordprocessingDocument.Open(filePath, false);
                    var text = wordDoc.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
                    return text.Contains(word, StringComparison.OrdinalIgnoreCase);
                }
                case ".xlsx":
                {
                    using var spreadsheetDoc = SpreadsheetDocument.Open(filePath, false);
                    var sharedStringTable = spreadsheetDoc.WorkbookPart?.SharedStringTablePart?.SharedStringTable;
                
                    if (sharedStringTable != null)
                    {
                        if (sharedStringTable.Elements<SharedStringItem>().Any(item => item.InnerText.Contains(word, StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }

                    break;
                }
            }
            return false;
        });
    }
}